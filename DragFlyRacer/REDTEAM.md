## RED TEAM Playbook

This document outlines likely cheat attempts and how the game/server should respond. Use it for table-top drills and quick verifications before shipping.

### Attack vectors and expected defenses

- Memory editor (Cheat Engine, GameGuardian)
  - Goal: inflate speed/accel, write shorter finish times, force perfect launches.
  - Defense: Client times are not authoritative; Cloud Function `submitRun` re-simulates deterministically from seed + actions and rejects mismatches. Physical lower bound check blocks impossible times.

- Dynamic hook frameworks (Frida, Xposed, Substrate)
  - Goal: hook physics/submit path, bypass validation, auto-perfect inputs.
  - Defense: App Check + Firebase Auth required; server trusts only a re-sim result. Auto-perfect still must pass re-sim with sane caps and rate limits; suspicious "too-perfect" sequences can be quarantined.

- HTTPS proxy / MITM (Charles, mitmproxy)
  - Goal: rewrite payloads, replay successful runs, brute-force nonces.
  - Defense: HTTPS; App Check tokens required; nonce must be pre-reserved and single-use with TTL; replay blocked (already-used nonce). Server-side validation ignores client-provided createdAt and recomputes seed hash.

- Save-file edits (`Application.persistentDataPath/player.json`)
  - Goal: change coins/parts/plane stats; unlock content.
  - Defense: Leaderboard integrity is independent of save data. Deterministic server re-sim and physical bounds unaffected by local inventory edits. Anti-tamper checksum can disable submissions if key ScriptableObjects differ.

- Replay submit (copy a valid payload)
  - Goal: reuse a known-good payload to post on another account.
  - Defense: Nonces are user-scoped, single-use, TTL-enforced, and must be reserved before submit. Replay fails with `already-exists` or `Nonce not reserved`.

- Speed hack (time dilation, OS clock skew)
  - Goal: accelerate the client game loop; fake issuedAt.
  - Defense: Server re-simulates with fixed dt; client speed changes do not affect server result. Clock skew limited to ±120s; server timestamps used on write.

- Code tamper / IL2CPP hook
  - Goal: bypass submit path checks, alter plane/track definitions.
  - Defense: IL2CPP + stripping reduces surface; submissions still validated by server. Anti-tamper checksum can disable submissions if definitions differ from shipped resources.

- Flood / brute force
  - Goal: many submits to find passing payloads.
  - Defense: Token-bucket per user in-memory + Firestore fallback counters; `resource-exhausted` errors; quarantine and bans.

- Malicious top scores
  - Goal: barely-possible or perfectly optimal times.
  - Defense: Suspicious heuristics: near-lower-bound or zero diff vs re-sim → `quarantineRuns` for manual review. Moderation bans: `moderation/bans/users/{uid}` or `bans/{uid}` block future submits.

### Server paths & policies
- Writes: only via Cloud Functions (Admin SDK). Client is read-only for leaderboards.
- Collections:
  - `leaderboards/{trackId}/daily-YYYYMMDD/{entryId}` (readable to all; write server-only)
  - `nonces/{uid}/nonces/{nonceId}` (server-managed; reserve/consume; TTL metadata)
  - `quarantineRuns/{trackId}/daily-YYYYMMDD/{entryId}` (server-only)
  - `moderation/bans/users/{uid}` and `bans/{uid}` (server-only)
- Rules: clients cannot write to the above; reads allowed for public/leaderboards only.

### 10-minute pre-release checklist

1. Firestore Rules deployed; reads limited to `public/*` and leaderboards daily subcollections; client writes denied.
2. App Check enabled for platforms (Android Play Integrity, iOS DeviceCheck/App Attest); Debug provider disabled for prod.
3. Cloud Functions env set: `HMAC_SECRET` (if used server-to-server), `CLOCK_SKEW_SECONDS`, `SUBMISSIONS_PER_HOUR`, `NONCE_TTL_SECONDS`.
4. `tracks/{trackId}` documents exist and match the shipped resources; server re-sim succeeds against them.
5. `reserveNonce` and `submitRun` tested end-to-end; replay with same nonce fails; expired nonce blocked.
6. Quarantine path exists; suspicious-run test lands in `quarantineRuns/*` and not leaderboards.
7. Moderation bans path: creating `moderation/bans/users/{uid}` blocks submits immediately.
8. CI green: Unity tests (Edit+PlayMode) pass; npm audit critical = 0; gitleaks clean; SBOM generated and uploaded.
9. Android signing and WebGL builds succeed from CI artifacts.
10. Unity PlayerSettings: IL2CPP, Strip Engine Code, Managed Stripping = High; Android R8 minify on.
11. Anti-tamper checksum produces stable hash for release builds; submissions disabled on mismatch (manual spot-check).
12. Telemetry: uploads default OFF; privacy toggle present; App Check + Auth guard telemetry if enabled.
13. Leaderboard reads verify ordering by `finishTimeMs` only; no user-field sorts.
14. Monitoring/alerts in place for submit error spikes, quarantine volume, and rate-limit hits.
