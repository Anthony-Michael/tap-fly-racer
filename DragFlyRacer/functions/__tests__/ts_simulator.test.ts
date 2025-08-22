import { simulate, lowerBoundMs } from '../src/simulator';
import { PlaneStats, TrackData, PlayerActions } from '../src/schema';

describe('TS Simulator', () => {
  const plane: PlaneStats = { thrust:55, drag:0.018, weight:10.5, grip:0.7, lanes:3, afterburnerBoost:0.25, overheatPenalty:0.3 };
  const track: TrackData = { trackLengthMeters: 800, triggers: [ { type:'BoostRing', distanceMeters:200, laneIndex:0, magnitude:1 } ] };
  const actions: PlayerActions = { launch:{ launchTimingMs: 10 }, afterburners:[{ timeMs:1200 },{ timeMs:2600 }], laneChanges:[] };

  test('deterministic for fixed seed', () => {
    const r1 = simulate(plane, track, actions, undefined, 123);
    const r2 = simulate(plane, track, actions, undefined, 123);
    expect(r1.finishTimeMs).toBe(r2.finishTimeMs);
  });

  test('lower bound positive', () => {
    const lb = lowerBoundMs(plane, 1000);
    expect(lb).toBeGreaterThan(0);
  });
});
