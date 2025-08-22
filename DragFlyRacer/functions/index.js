const functions = require('firebase-functions');
const admin = require('firebase-admin');
admin.initializeApp();

// Simple lower bound validator: t >= sqrt(2s/a) with a = thrust/weight
exports.validateLeaderboardWrite = functions.firestore
  .document('leaderboards/{trackId}/daily-{date}/{entryId}')
  .onCreate(async (snap, context) => {
    const data = snap.data();
    const finishTimeMs = data.finishTimeMs || 0;
    const trackId = context.params.trackId;

    // Minimal metadata store (would be a collection in real use)
    const trackLengthMeters = 1000; // TODO: fetch from tracks metadata
    const thrust = 55; // TODO: fetch from plane/definition
    const weight = 10.5;

    const accel = Math.max(0.0001, thrust / weight);
    const lowerBoundMs = Math.ceil(Math.sqrt((2 * trackLengthMeters) / accel) * 1000);

    if (finishTimeMs < lowerBoundMs) {
      console.warn('Rejecting impossible time', finishTimeMs, '<', lowerBoundMs);
      await snap.ref.delete();
      return null;
    }
    return null;
  });
