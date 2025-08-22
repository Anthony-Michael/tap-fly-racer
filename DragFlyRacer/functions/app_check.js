const functions = require('firebase-functions');

function requireAuthAndAppCheck(context) {
  if (!context.auth) {
    throw new functions.https.HttpsError('unauthenticated', 'Auth required');
  }
  if (!context.app || !context.app.token) {
    throw new functions.https.HttpsError('failed-precondition', 'App Check required');
  }
}

module.exports = { requireAuthAndAppCheck };
