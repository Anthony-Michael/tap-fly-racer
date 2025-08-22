const functions = require('firebase-functions');
const admin = require('firebase-admin');
const { requireAuthAndAppCheck } = require('./app_check');

const db = admin.firestore();

exports.reserveNonce = functions.https.onCall(async (data, context) => {
  requireAuthAndAppCheck(context);
  const uid = context.auth.uid;
  const nonce = String(data && data.nonce || '');
  if (!nonce) throw new functions.https.HttpsError('invalid-argument', 'Missing nonce');
  const ref = db.collection('nonces').doc(uid).collection('nonces').doc(nonce);
  const snap = await ref.get();
  if (snap.exists) throw new functions.https.HttpsError('already-exists', 'Nonce exists');
  await ref.set({ reservedAt: admin.firestore.FieldValue.serverTimestamp() });
  return { ok: true };
});
