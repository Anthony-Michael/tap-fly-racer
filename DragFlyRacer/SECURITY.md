## Security Overview

This document outlines the primary threat actors for DragFlyRacer and the layered defenses used to protect gameplay integrity, leaderboards, and player data.

### Threat model
- Casual cheaters: attempt to modify client-side values or faster-than-possible times.
- Rooted/jailbroken devices: bypass OS protections, install frameworks to hook API calls.
- Memory editors: change in-memory values (e.g., timers, physics parameters).
- Traffic interceptors/MITM: proxy network calls, replay/forge leaderboard submissions.

### Defensive measures
- Server-side validation:
  - Cloud Function validates writes to `leaderboards/{trackId}/daily-YYYYMMDD/*` using a physical lower bound (`t >= sqrt(2s/a)`).
  - Deterministic re-simulation server-side (planned) using provided `seed` and `PlayerActions` to confirm `finishTimeMs`.
- Runtime integrity (client):
  - Deterministic `RaceSimulator` minimizes client-side hidden state; results can be reproduced 1:1 server-side.
  - Ghost payload (seed + actions) can be re-simulated to verify claims.
- Submission hardening:
  - App Check (Firebase) to restrict to verified app instances.
  - Signed submissions (HMAC) calculated on-device using a per-install key or ephemeral attestation, verified server-side. The server HMAC secret is never shipped to clients.
  - Anti-replay: server stores recent `seedHash` and rejects duplicates within a time window.
  - Per-user rate limits: throttle leaderboard writes (e.g., N per minute) and ban obvious offenders.
  - Clock skew allowances: tolerate ±120s on client-provided times; prefer server timestamps for ordering.
- Transport security:
  - HTTPS-only; reject plaintext. Avoid query-string secrets.
- CI checks:
  - Lint/format on PR.
  - Unit/PlayMode tests on PRs.
  - Security grep in CI to block accidental commits of API keys, service accounts, or HMAC secrets.

### Operational guidance
- Secrets management:
  - Keep HMAC and other secrets in environment variables/secret manager in Cloud Functions.
  - Never embed secrets in Unity client. Use feature flags/config assets without secrets.
- Monitoring:
  - Track write rates per user/IP; alert on anomalies.
  - Periodically sample top scores for deterministic re-sim.
- Abuse response:
  - Quarantine suspicious entries pending verification.
  - IP/user cooldowns and bans where appropriate.

### Roadmap (recommended)
- Server re-simulation: validate submissions by running the same seed + actions server-side.
- Device attestation: SafetyNet/Play Integrity / App Attest on mobile.
- Heuristic anomaly detection: feature outliers, unusually low times, impossible trigger sequences.
