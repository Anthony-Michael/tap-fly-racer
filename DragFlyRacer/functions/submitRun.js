const functions = require('firebase-functions');
const admin = require('firebase-admin');
const crypto = require('crypto');
const { requireAuthAndAppCheck } = require('./app_check');
const { simulate, lowerBoundMs } = require('./lib/simulator');
const { CLOCK_SKEW_SECONDS, SUBMISSIONS_PER_HOUR, NONCE_TTL_SECONDS } = require('./security_constants');

const db = admin.firestore();

// In-memory token bucket per instance (best-effort), refilled every hour
const buckets = new Map();
function takeToken(uid) {
  const now = Date.now();
  let b = buckets.get(uid);
  if (!b || now - b.resetAt > 3600_000) {
    b = { tokens: SUBMISSIONS_PER_HOUR, resetAt: now };
  }
  if (b.tokens <= 0) return false;
  b.tokens -= 1; buckets.set(uid, b); return true;
}

async function isBanned(uid) {
  const p1 = db.collection('moderation').doc('bans').collection('users').doc(uid).get();
  const p2 = db.collection('bans').doc(uid).get();
  const [a,b] = await Promise.all([p1,p2]);
  return (a.exists || b.exists);
}

function canonicalPayload(p) {
  const actions = p.playerActions || {};
  const ab = (actions.afterburners||[]).map(x=>({ timeMs: x.timeMs|0 })).sort((a,b)=>a.timeMs-b.timeMs);
  const lc = (actions.laneChanges||[]).map(x=>({ timeMs: x.timeMs|0, deltaLane: Math.max(-1, Math.min(1, x.deltaLane|0)) })).sort((a,b)=>a.timeMs-b.timeMs);
  const launch = { launchTimingMs: (actions.launch && (actions.launch.launchTimingMs|0)) || 0 };
  return JSON.stringify({
    trackId: String(p.trackId||''),
    seed: p.seed|0,
    actions: { launch, afterburners: ab, laneChanges: lc },
    clientTimeMs: p.clientTimeMs|0,
    finishTimeMs: p.finishTimeMs|0,
    nonce: String(p.nonce||''),
    issuedAtMs: p.issuedAtMs|0
  });
}

function hmacValid(payload, signature) {
  if (!HMAC_SECRET) return false;
  const mac = crypto.createHmac('sha256', HMAC_SECRET).update(payload).digest('hex');
  return crypto.timingSafeEqual(Buffer.from(mac, 'hex'), Buffer.from(String(signature||''), 'hex'));
}

exports.submitRun = functions.https.onCall(async (data, context) => {
  requireAuthAndAppCheck(context);
  const uid = context.auth.uid;

  if (await isBanned(uid)) {
    throw new functions.https.HttpsError('permission-denied', 'User banned');
  }

  if (!takeToken(uid)) {
    // Fallback to Firestore counter window
    const cutoff = admin.firestore.Timestamp.fromMillis(Date.now() - 3600_000);
    const qs = await db.collection('rate').doc(uid).collection('submits').where('ts','>=',cutoff).get();
    if (qs.size >= SUBMISSIONS_PER_HOUR) {
      throw new functions.https.HttpsError('resource-exhausted', 'Rate limit');
    }
  }

  const required = ['trackId','seed','playerActions','clientTimeMs','finishTimeMs','nonce','issuedAtMs'];
  for (const k of required) if (!(k in data)) throw new functions.https.HttpsError('invalid-argument', `Missing ${k}`);

  const nowMs = Date.now();
  if (Math.abs(nowMs - (data.issuedAtMs|0)) > CLOCK_SKEW_SECONDS*1000) {
    throw new functions.https.HttpsError('failed-precondition', 'Clock skew');
  }

  // Require reserved nonce exists and not used (with TTL)
  const nonceRef = db.collection('nonces').doc(uid).collection('nonces').doc(String(data.nonce));
  const nonceSnap = await nonceRef.get();
  if (!nonceSnap.exists) {
    throw new functions.https.HttpsError('failed-precondition', 'Nonce not reserved');
  }
  const reservedAt = (nonceSnap.get('reservedAt')||admin.firestore.Timestamp.now()).toMillis();
  if (Date.now() - reservedAt > NONCE_TTL_SECONDS*1000) {
    throw new functions.https.HttpsError('failed-precondition', 'Nonce expired');
  }
  if (nonceSnap.get('usedAt')) {
    throw new functions.https.HttpsError('already-exists', 'Nonce used');
  }

  const trackDoc = await db.collection('tracks').doc(String(data.trackId)).get();
  if (!trackDoc.exists) throw new functions.https.HttpsError('not-found', 'Unknown track');
  const track = trackDoc.data();

  const plane = { thrust:55, drag:0.018, weight:10.5, grip:0.7, lanes:3, afterburnerBoost:0.25, overheatPenalty:0.3 };

  const actions = data.playerActions||{};
  if ((actions.afterburners||[]).length > 8 || (actions.laneChanges||[]).length > 20) {
    throw new functions.https.HttpsError('invalid-argument', 'Too many inputs');
  }

  const lb = lowerBoundMs(plane, track.trackLengthMeters);
  if ((data.finishTimeMs|0) < lb) {
    throw new functions.https.HttpsError('failed-precondition', 'Unrealistic');
  }

  const serverRes = simulate(plane, track, actions, undefined, data.seed|0);
  const toleranceMs = 50;
  const diff = Math.abs(serverRes.finishTimeMs - (data.finishTimeMs|0));

  // Heuristic suspicious if extremely close to physical lower bound or zero diff
  const suspicious = ((data.finishTimeMs|0) - lb) <= 10 || diff === 0;
  if (diff > toleranceMs) {
    throw new functions.https.HttpsError('failed-precondition', 'Mismatch');
  }

  // Consume nonce (mark used with TTL metadata)
  await nonceRef.set({ reservedAt: admin.firestore.Timestamp.fromMillis(reservedAt), usedAt: admin.firestore.FieldValue.serverTimestamp(), ttlSeconds: NONCE_TTL_SECONDS }, { merge: true });

  // Log submit for Firestore fallback rate limiting
  await db.collection('rate').doc(uid).collection('submits').add({ ts: admin.firestore.FieldValue.serverTimestamp() });

  const dateStr = new Date().toISOString().slice(0,10).replace(/-/g,'');
  const col = db.collection('leaderboards').doc(String(data.trackId)).collection(`daily-${dateStr}`);
  const entry = {
    userId: uid,
    displayName: '',
    planeId: 'server-default',
    finishTimeMs: serverRes.finishTimeMs,
    seedHash: crypto.createHash('sha1').update(String(data.trackId)+':'+String(data.seed)+':'+String(serverRes.finishTimeMs)).digest('hex'),
    createdAt: admin.firestore.FieldValue.serverTimestamp()
  };
  const docRef = await col.add(entry);

  if (suspicious) {
    const qcol = db.collection('quarantineRuns').doc(String(data.trackId)).collection(`daily-${dateStr}`);
    const qdoc = await qcol.add({ ...entry, reason: 'suspicious' });
    return { id: qdoc.id, finishTimeMs: serverRes.finishTimeMs, quarantined: true };
  } else {
    return { id: docRef.id, finishTimeMs: serverRes.finishTimeMs };
  }
});
