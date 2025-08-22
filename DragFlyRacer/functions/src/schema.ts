export type PlaneStats = {
  thrust: number;
  drag: number;
  weight: number;
  grip: number;
  lanes: number;
  afterburnerBoost: number;
  overheatPenalty: number;
};

export type TrackTrigger = {
  type: 'BoostRing' | 'SlowCloud' | 'Crosswind';
  distanceMeters: number;
  laneIndex: number;
  magnitude?: number;
};

export type TrackData = {
  trackLengthMeters: number;
  triggers: TrackTrigger[];
};

export type LaunchAction = { launchTimingMs: number };
export type AfterburnerAction = { timeMs: number };
export type LaneChangeAction = { timeMs: number; deltaLane: number };

export type PlayerActions = {
  launch: LaunchAction;
  afterburners: AfterburnerAction[];
  laneChanges: LaneChangeAction[];
};

export type RaceResult = { finishTimeMs: number };

export type SimConfig = {
  dtMs: number;
  launchPerfectWindowMs: number;
  launchGoodWindowMs: number;
  afterburnerPerfectWindowMs: number;
  afterburnerGoodWindowMs: number;
  afterburnerDurationMs: number;
  overheatThresholdMs: number;
  boostRingAccelBonus: number;
  slowCloudAccelPenalty: number;
  crosswindLateralPenalty: number;
};

export const DefaultConfig: SimConfig = {
  dtMs: 10,
  launchPerfectWindowMs: 25,
  launchGoodWindowMs: 75,
  afterburnerPerfectWindowMs: 50,
  afterburnerGoodWindowMs: 120,
  afterburnerDurationMs: 600,
  overheatThresholdMs: 1600,
  boostRingAccelBonus: 0.35,
  slowCloudAccelPenalty: 0.3,
  crosswindLateralPenalty: 0.2,
};
