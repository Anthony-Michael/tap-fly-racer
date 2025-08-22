## DragFlyRacer

A Unity 2D URP project scaffolding a tap/hold drag-racer with deterministic simulation, Input System, ghost replays, daily events, leaderboards (mock + Firebase), AI opponents, monetization stubs, tuning tools, and CI build profiles.

### Project architecture
- **Scenes** (`Assets/Scenes`): `Boot` → `MainMenu` → `OpponentSelect` → `Race` → `Results` → `Garage`
  - `Boot`: `Bootstrapper` sets 60 fps and initializes systems. `MobileQuality` applies lightweight mobile quality.
  - `Race`: `RaceController` runs deterministic `RaceSimulator`, spawns HUD, ghost, parallax, speedlines.
- **Core** (`Assets/Scripts/Core`): `Bootstrapper`, `SceneLoader`, `InputController` (Unity Input System; mouse + touch), `DataService`, `PlayerData` (inventory, daily bonus), `MobileQuality`.
- **Game/Race** (`Assets/Scripts/Game/Race`): `RaceSimulator` + `RaceValidator`, `TrackData`/`TrackDefinition`, `PlayerActions`, `RaceResult` with event log, `RaceHUD`, `RaceController`, `TrackLoader`, ghost system (`GhostRun`, `GhostService`, `GhostPlayback`).
- **Game/Meta**: `PlaneDefinition`, `PartDefinition`, `PlaneInstance`, `DefinitionCatalog`, `UpgradeService`, `InventoryService`.
- **Game/AI**: `OpponentProfile`, `OpponentCatalog`, `AIActionsGenerator`, `DifficultyService`.
- **Game/Events**: `EventPlaylist` and `DailyRunService` (rotating daily track + bonus). Store per-day track override in `GameSession`.
- **Online**: `ILeaderboardService`, `MockLeaderboardService` (default), `FirebaseLeaderboardService` (behind `USE_FIREBASE`), `OnlineConfig` (`Resources/OnlineConfig.asset`).
- **Monetization**: `IMonetizationService`, mock + stub, Results double-reward and Garage free chest placements (hidden if unavailable).
- **UI**: `MainMenuController`, `OpponentSelectController`, `ResultsController`, `GarageController`, `SafeAreaFitter`, `PauseController`.
- **Visual**: `ParallaxBackground`, `SpeedlinesScroller` (URP unlit shader), `VfxPool`.
- **Editor** (`Assets/Editor`): `AutoProjectSetup` (creates scenes, HUD prefab, backgrounds, tracks, AI profiles, daily assets, UI placeholders, ghost prefab, monetization buttons), `BuildProfiles`, `ConfigurePlayerSettings`, `RaceTuningConfig` + `TuningPanel` window.

Auto-setup runs on first open and wires scenes/build settings. You can re-run steps by deleting `Assets/Editor/.auto_setup_done`.

### Input System
- Uses the new Input System (`activeInputHandler = 1`).
- `InputController` maps:
  - `Tap` / `QuickPress`: `<Pointer>/press` and `<Touchscreen>/primaryTouch/press` with `tap` interactions. EnhancedTouch enabled.
- UI canvases use `SafeAreaFitter` and larger default hitboxes for mobile.

### How to add a new track
1. Create a `TrackDefinition` via menu: Create → DragFlyRacer → TrackDefinition.
2. Fill fields: `trackId`, `displayName`, `lengthMeters`, `backgroundId`, `musicCue`, and `triggers` (type, distance, lane, magnitude).
3. Save under `Assets/ScriptableObjects/`. Auto-setup will copy known samples into `Assets/Resources/Tracks/` for runtime lookup, but for your new track either:
   - Place your asset directly under `Assets/Resources/Tracks/{trackId}.asset`, or
   - Add your own small editor utility to copy it (mirroring how `AutoProjectSetup.CreateTracksResourceCopies()` works).
4. The `TrackLoader` will use `GameSession.overrideTrackId` (e.g., set by daily run) to load `Resources/Tracks/{trackId}`.

### How to add a new plane
1. Create a `PlaneDefinition` via Create → DragFlyRacer → PlaneDefinition and set base `PlaneStats`.
2. Create optional `PartDefinition` assets (Engine, Aero, FuelMix) via Create → DragFlyRacer → PartDefinition.
3. Place definitions under `Assets/Resources/Definitions/` so `DefinitionCatalog` can load them.
4. To seed inventory defaults, adjust `PlayerData.CreateDefault()` or add unlock flows.

### Deterministic simulator and ghost mode
- `RaceSimulator` integrates with fixed dt and event-driven modifiers; given the same `PlaneStats` + `TrackData` + `PlayerActions` + seed, results are identical.
- The event log includes: `LaunchPerfect/Good`, `AfterburnerPerfect/Good`, `Overheat`, `TriggerHit`, `Finish`.
- Best local run per track is saved by `GhostService` as `{trackId, seed, actions, finishTimeMs}` and replayed by `GhostPlayback` alongside the player. A compact base64 ghost payload is attached to leaderboard submissions when available.

### Leaderboards setup
- Default: mock service via `Resources/OnlineConfig.asset` (`forceMockInEditor: true`, `disableFirebase: true`). Works offline and during development.
- Firestore structure: `leaderboards/{trackId}/daily-YYYYMMDD/{entryId}` with fields: `userId`, `displayName`, `planeId`, `finishTimeMs`, `seedHash`, `ghostPayloadBase64` (optional), `createdAt`.
- `LeaderboardView` fetches top 50 + the player’s rank.
- Cloud validator (example in `functions/index.js`) rejects impossible times using a physical lower bound.

### Firebase integration
- Add Firebase Unity SDK packages: Auth + Firestore.
- Define scripting symbol `USE_FIREBASE` in Player Settings → Other Settings → Scripting Define Symbols.
- Set `Resources/OnlineConfig.asset`: `forceMockInEditor=false`, `disableFirebase=false`.
- Android/iOS: add the standard Firebase configs (google-services files) per platform.
- Optional: deploy the Cloud Function validator (`firebase deploy --only functions`).

### Daily events
- `Resources/EventPlaylist.asset` defines the rotating track list. `DailyRunService` maps UTC day index to a track and grants a once-per-day bonus (`PlayerData.lastDailyBonusYmd`).

### Tuning panel (Editor-only)
- Window: DragFlyRacer → Tuning Panel.
- Adjust timing windows (launch/afterburner), penalties/bonuses, then click “Run 100 AI sims” to estimate min/avg/max finish times for a chosen track/plane/profile.
- Use results to calibrate `RaceSimulator.Config` in production code.

### Monetization (optional)
- `IMonetizationService` with mock default. Placements:
  - Results: Double rewards (adds base reward again on success).
  - Garage: Free chest (grants soft currency in mock).
- Replace `StubMonetizationService` with AdMob/LevelPlay integration later.

### Builds & CI
- Editor build menu: Build → Windows/macOS/Android/WebGL (`Assets/Editor/BuildProfiles.cs`).
- Player settings + icons are applied by `Assets/Editor/ConfigurePlayerSettings.cs` (company: "your studio", product: "DragFlyRacer").
- CI: `.github/workflows/unity-build.yml` builds WebGL and Android using `game-ci/unity-builder`.
  - Set `UNITY_LICENSE` secret.

### Common issues & fixes
- **Input System not working**: ensure Project Settings → Player → Active Input Handling is set to the new Input System (auto-set by editor setup). Restart the editor after switching.
- **Touch not firing**: `InputController` enables EnhancedTouch. Confirm `<Touchscreen>` is present in the Input Debugger; on desktop, pointer emulates taps.
- **Firebase not configured**: keep `OnlineConfig` in mock mode. When enabling Firebase, add the SDK, define `USE_FIREBASE`, and include the platform configs. Ensure network perms on mobile.
- **Simulator validation rejects time**: client and Cloud Function use a simple physical lower bound: `t >= sqrt(2s/a)` with `a = thrust/weight`. If good times are rejected, verify plane stats, track length, and `RaceSimulator.Config` ranges.
- **Daily run shows wrong track**: ensure your track asset exists at `Resources/Tracks/{trackId}.asset` and the playlist includes that id.
- **WebGL build shader/material issues**: confirm `Assets/Materials/Speedlines.mat` uses `DragFlyRacer/SpeedlinesUnlit` and textures are included.

### Quick start
1. Open `DragFlyRacer` in Unity 2022.3 LTS (URP).
2. Let `AutoProjectSetup` generate assets/scenes the first time.
3. Press Play → Boot → MainMenu. Try “Daily Run” or select an opponent, then Race.
4. Use the Tuning Panel (Editor) to iterate on race feel.

## App Check & Secure Submission API

- App Check:
  - Android: enable Play Integrity in Firebase Console → App Check; integrate via Firebase SDK; add SHA certs; deploy; monitor tokens.
  - iOS: enable DeviceCheck/App Attest in App Check; add Associated Domains/Capabilities; integrate SDK.
  - Editor/Dev: enable Debug provider for App Check; set debug token as needed.
- Secure submission API (Cloud Functions):
  - HTTPS callable `submitRun` requires Firebase Auth + App Check.
  - Client sends: `{ trackId, seed, playerActions[], clientTimeMs, finishTimeMs, nonce, issuedAtMs, signature }`.
  - Signature: `HMAC_SHA256(secret, canonicalPayload)` computed client-side with a per-install key or ephemeral attestation key. Server verifies with server-held secret/HSM.
  - Server checks: timestamp drift (±120s), nonce unused, HMAC valid, re-simulates deterministically, enforces sane input caps; then writes sanitized record to `leaderboards/{trackId}/daily-YYYYMMDD/*`.
  - On fail: returns structured errors (unauthenticated, failed-precondition, invalid-argument, resource-exhausted). Lower bounds are not revealed.

## Privacy

- Collection: non-PII aggregates only (counts and best time): racesStarted, racesFinished, wins/losses, launch/afterburner quality counters, trigger hit counters, bestFinishMs, funnelStepsCount. No raw inputs, emails, names, or device PII are uploaded.
- Opt-in: default OFF. Toggle in UI (Privacy menu) persists `telemetryOptIn` in `PlayerData`. Upload attempts are skipped unless opted in and Firebase is available.
- App Check + Auth guard any uploads when enabled.
