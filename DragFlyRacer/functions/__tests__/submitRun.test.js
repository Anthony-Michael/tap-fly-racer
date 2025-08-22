const crypto = require('crypto');
const { simulate, lowerBoundMs } = require('../sim');

function canonicalPayload(p){
  const actions = p.playerActions || {};
  const ab = (actions.afterburners||[]).map(x=>({ timeMs: x.timeMs|0 })).sort((a,b)=>a.timeMs-b.timeMs);
  const lc = (actions.laneChanges||[]).map(x=>({ timeMs: x.timeMs|0, deltaLane: Math.max(-1, Math.min(1, x.deltaLane|0)) })).sort((a,b)=>a.timeMs-b.timeMs);
  const launch = { launchTimingMs: (actions.launch && (actions.launch.launchTimingMs|0)) || 0 };
  return JSON.stringify({ trackId: String(p.trackId||''), seed: p.seed|0, actions: { launch, afterburners: ab, laneChanges: lc }, clientTimeMs: p.clientTimeMs|0, finishTimeMs: p.finishTimeMs|0, nonce: String(p.nonce||''), issuedAtMs: p.issuedAtMs|0 });
}

function hmacHex(secret, payload){ return crypto.createHmac('sha256', secret).update(payload).digest('hex'); }

describe('Server simulator', () => {
  test('deterministic', () => {
    const plane = { thrust:55, drag:0.018, weight:10.5, grip:0.7, lanes:3, afterburnerBoost:0.25, overheatPenalty:0.3 };
    const track = { trackLengthMeters: 800, triggers: [{ type:'BoostRing', distanceMeters:200, laneIndex:0, magnitude:1 }] };
    const actions = { launch:{ launchTimingMs: 10 }, afterburners:[{ timeMs:1200 }], laneChanges:[] };
    const r1 = simulate(plane, track, actions, undefined, 123);
    const r2 = simulate(plane, track, actions, undefined, 123);
    expect(r1.finishTimeMs).toBe(r2.finishTimeMs);
  });

  test('lowerBoundMs', () => {
    const plane = { thrust:55, weight:10.5 };
    const lb = lowerBoundMs(plane, 1000);
    expect(lb).toBeGreaterThan(0);
  });
});

describe('Canonical payload + HMAC', () => {
  test('stable canonicalization + hmac', () => {
    const req = { trackId:'HarborRun', seed: 123, playerActions:{ launch:{ launchTimingMs: 8 }, afterburners:[{ timeMs:1200 }], laneChanges:[{ timeMs:900, deltaLane: 1 }] }, clientTimeMs: 1111, finishTimeMs: 3333, nonce:'n1', issuedAtMs: 2222 };
    const payload = canonicalPayload(req);
    const sig = hmacHex('secret', payload);
    expect(sig).toHaveLength(64);
  });
});
