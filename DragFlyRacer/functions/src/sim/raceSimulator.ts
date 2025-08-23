import { Fixed, FX_ZERO, FX_ONE } from './fixed';
import * as fs from 'node:fs';
import * as path from 'node:path';

export type PlaneStats = { thrust:number; drag:number; weight:number; grip:number; lanes:number; afterburnerBoost:number; overheatPenalty:number };
export type TrackTrigger = { type:'BoostRing'|'SlowCloud'|'Crosswind'; distanceMeters:number; laneIndex:number; magnitude?:number };
export type TrackData = { trackLengthMeters:number; triggers:TrackTrigger[] };
export type LaunchAction = { launchTimingMs:number };
export type AfterburnerAction = { timeMs:number };
export type LaneChangeAction = { timeMs:number; deltaLane:number };
export type PlayerActions = { launch:LaunchAction; afterburners:AfterburnerAction[]; laneChanges:LaneChangeAction[] };
export type RaceResult = { finishTimeMs:number; per50mSplitsMs:number[] };

export type SimConstants = {
  dtMs:number; launchPerfectWindowMs:number; launchGoodWindowMs:number;
  afterburnerPerfectWindowMs:number; afterburnerGoodWindowMs:number;
  afterburnerDurationMs:number; overheatThresholdMs:number;
  boostRingAccelBonus:number; slowCloudAccelPenalty:number; crosswindLateralPenalty:number;
}

let CONSTS: SimConstants | null = null;
function loadConsts(){ if (CONSTS) return CONSTS; const p = path.join(__dirname, '..','..','assets','sim_constants.json'); CONSTS = JSON.parse(fs.readFileSync(p,'utf8')); return CONSTS; }

export function lowerBoundMs(plane:PlaneStats, trackLen:number): number {
  const a = Math.max(0.0001, plane.thrust / plane.weight);
  return Math.ceil(Math.sqrt(2*trackLen/a)*1000);
}

export function simulate(plane:PlaneStats, track:TrackData, actions:PlayerActions, seed:number): RaceResult {
  const C = loadConsts();
  const dtMs = Fixed.fromFloat(Math.max(1, C.dtMs));
  let timeMs = FX_ZERO, distance = FX_ZERO, velocity = FX_ZERO;
  let lane = Math.max(0, Math.min((plane.lanes||3)-1, 0));
  const result: RaceResult = { finishTimeMs: 0, per50mSplitsMs: new Array(Math.ceil(track.trackLengthMeters/50)).fill(0) };
  let splitIdx = 0; let nextSplit = Fixed.fromFloat(50);

  const triggers = (track.triggers||[]).slice().sort((a,b)=>a.distanceMeters-b.distanceMeters);
  let nextAB = 0, nextLC = 0; let boostUntil = Fixed.fromInt(-1), overheatUntil = Fixed.fromInt(-1), lastBoostStart = Fixed.fromInt(-1000000);

  const launchMs = (actions && actions.launch ? actions.launch.launchTimingMs : 0) || 0;
  const launchScale = FX_ONE.sub(Fixed.fromFloat(Math.min(1, Math.abs(launchMs)/(C.launchGoodWindowMs*2)))) as any as Fixed;

  const trackLenFx = Fixed.fromFloat(track.trackLengthMeters);
  const fifty = Fixed.fromFloat(50);
  const five = Fixed.fromFloat(5);

  while (Fixed.cmp(distance, trackLenFx) < 0){
    if (actions && nextLC < (actions.laneChanges||[]).length){ const lc = actions.laneChanges[nextLC]; if (timeMs.raw >= (lc.timeMs<<16)){ lane = Math.max(0, Math.min((plane.lanes||3)-1, lane + Math.max(-1, Math.min(1, lc.deltaLane|0)))); nextLC++; } }
    if (actions && nextAB < (actions.afterburners||[]).length){ const ab = actions.afterburners[nextAB]; if (timeMs.raw >= (ab.timeMs<<16)){ if (Fixed.cmp(timeMs.sub(lastBoostStart), Fixed.fromFloat(C.overheatThresholdMs)) < 0){ overheatUntil = timeMs.add(Fixed.fromFloat(C.afterburnerDurationMs*0.75)); } else { boostUntil = timeMs.add(Fixed.fromFloat(C.afterburnerDurationMs)); lastBoostStart = timeMs; } nextAB++; } }

    let accel = Fixed.fromFloat(plane.thrust/plane.weight).mul(launchScale).sub(Fixed.fromFloat(plane.drag).mul(velocity).mul(velocity));
    const boosted = Fixed.cmp(timeMs, boostUntil) < 0 && Fixed.cmp(timeMs, FX_ZERO) >= 0;
    const overheated = Fixed.cmp(timeMs, overheatUntil) < 0 && Fixed.cmp(timeMs, FX_ZERO) >= 0;
    if (boosted) accel = accel.mul(FX_ONE.add(Fixed.fromFloat(C.boostRingAccelBonus)));
    if (overheated) accel = accel.mul(FX_ONE.sub(Fixed.fromFloat(C.slowCloudAccelPenalty)));

    for (let i=0;i<triggers.length;i++){
      const t = triggers[i]; const trigDist = Fixed.fromFloat(t.distanceMeters); if (Fixed.cmp(trigDist, distance) <= 0) continue; if (Fixed.cmp(trigDist, distance.add(velocity.mul(dtMs.div(Fixed.fromFloat(1000))).add(five))) > 0) break; if (t.laneIndex !== lane) continue; const mag = Fixed.fromFloat(Math.max(0, t.magnitude||1));
      if (t.type==='BoostRing') accel = accel.mul(FX_ONE.add(Fixed.fromFloat(C.boostRingAccelBonus)).mul(mag));
      else if (t.type==='SlowCloud') accel = accel.mul(FX_ONE.sub(Fixed.fromFloat(C.slowCloudAccelPenalty).mul(mag)));
      else if (t.type==='Crosswind'){ const wind = FX_ONE.sub(Fixed.fromFloat(plane.grip)).mul(Fixed.fromFloat(C.crosswindLateralPenalty)).mul(mag); accel = accel.mul(FX_ONE.sub(wind)); }
    }

    const dt = dtMs.div(Fixed.fromFloat(1000));
    velocity = Fixed.fromRaw(Math.max(0, velocity.add(accel.mul(dt)).raw));
    const newDistance = distance.add(velocity.mul(dt));
    timeMs = timeMs.add(dtMs);

    while (splitIdx < result.per50mSplitsMs.length && Fixed.cmp(newDistance, nextSplit) >= 0){ result.per50mSplitsMs[splitIdx] = timeMs.toIntFloor(); splitIdx++; nextSplit = nextSplit.add(fifty); }
    distance = newDistance;
  }

  result.finishTimeMs = timeMs.toIntFloor();
  return result;
}
