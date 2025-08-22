import { PlaneStats, TrackData, PlayerActions, RaceResult, SimConfig, DefaultConfig } from './schema';

export function simulate(plane: PlaneStats, track: TrackData, actions: PlayerActions | undefined, cfg?: Partial<SimConfig>, seed?: number): RaceResult {
  const C: SimConfig = { ...DefaultConfig, ...(cfg||{}) } as SimConfig;
  let timeMs = 0, distance = 0, velocity = 0; const trackLen = track.trackLengthMeters;
  let lane = Math.max(0, Math.min((plane.lanes||3)-1, 0));
  let nextAB = 0, nextLC = 0; let boostUntilMs = -1, overheatedUntilMs = -1, lastBoostStart = -1e6;
  const dt = C.dtMs/1000;
  const launchMs = (actions && actions.launch ? actions.launch.launchTimingMs : 0) || 0;
  const launchScale = 1 - Math.min(1, Math.abs(launchMs) / (C.launchGoodWindowMs*2));
  const triggers = (track.triggers||[]).slice().sort((a,b)=>a.distanceMeters-b.distanceMeters);

  while (distance < trackLen) {
    if (actions && nextLC < (actions.laneChanges||[]).length) {
      const lc = actions.laneChanges[nextLC];
      if (timeMs >= lc.timeMs) { lane = Math.max(0, Math.min((plane.lanes||3)-1, lane + Math.max(-1, Math.min(1, lc.deltaLane|0)))); nextLC++; }
    }
    if (actions && nextAB < (actions.afterburners||[]).length) {
      const ab = actions.afterburners[nextAB];
      if (timeMs >= ab.timeMs) {
        if (timeMs - lastBoostStart < C.overheatThresholdMs) { overheatedUntilMs = timeMs + C.afterburnerDurationMs*0.75; }
        else { boostUntilMs = timeMs + C.afterburnerDurationMs; lastBoostStart = timeMs; }
        nextAB++;
      }
    }

    let accel = (plane.thrust/plane.weight) * launchScale - plane.drag*velocity*velocity;
    const boosted = timeMs < boostUntilMs && timeMs >= 0; const overheated = timeMs < overheatedUntilMs && timeMs >= 0;
    if (boosted) accel *= (1 + plane.afterburnerBoost);
    if (overheated) accel *= (1 - plane.overheatPenalty);

    for (let i=0;i<triggers.length;i++) {
      const t = triggers[i]; if (t.distanceMeters <= distance) continue; if (t.distanceMeters > distance + velocity*dt + 5) break; if (t.laneIndex !== lane) continue;
      const mag = Math.max(0, t.magnitude||1);
      if (t.type === 'BoostRing') accel *= (1 + C.boostRingAccelBonus*mag);
      else if (t.type === 'SlowCloud') accel *= (1 - C.slowCloudAccelPenalty*mag);
      else if (t.type === 'Crosswind') { const windPenalty = (1 - (plane.grip||0.7)) * C.crosswindLateralPenalty*mag; accel *= (1 - windPenalty); }
    }

    velocity = Math.max(0, velocity + accel*dt);
    distance += velocity*dt;
    timeMs += C.dtMs;
  }
  return { finishTimeMs: Math.round(timeMs) };
}

export function lowerBoundMs(plane: PlaneStats, trackLen: number): number {
  const accel = Math.max(0.0001, plane.thrust/plane.weight);
  return Math.ceil(Math.sqrt(2*trackLen/accel)*1000);
}
