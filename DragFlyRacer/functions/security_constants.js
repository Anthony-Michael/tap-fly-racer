module.exports = {
  HMAC_SECRET: process.env.HMAC_SECRET || null,
  CLOCK_SKEW_SECONDS: parseInt(process.env.CLOCK_SKEW_SECONDS || '120', 10),
  SUBMISSIONS_PER_MINUTE: parseInt(process.env.SUBMISSIONS_PER_MINUTE || '6', 10),
  SUBMISSIONS_PER_HOUR: parseInt(process.env.SUBMISSIONS_PER_HOUR || '30', 10),
  NONCE_TTL_SECONDS: parseInt(process.env.NONCE_TTL_SECONDS || '86400', 10)
};
