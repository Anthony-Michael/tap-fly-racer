using NUnit.Framework;
using UnityEngine;
using DragFlyRacer.Game.Race;
using DragFlyRacer.Game.Meta;

public class RacePlayModeTests
{
	private PlaneStats MakePlane()
	{
		return new PlaneStats
		{
			thrust = 55f,
			drag = 0.018f,
			weight = 10.5f,
			grip = 0.7f,
			lanes = 2,
			afterburnerBoost = 0.25f,
			overheatPenalty = 0.3f
		};
	}

	private TrackData MakeTrack(float len = 800f)
	{
		var td = ScriptableObject.CreateInstance<TrackData>();
		td.trackLengthMeters = len;
		// Simple triggers
		td.triggers.Add(new TrackTrigger{ type = TrackTrigger.TriggerType.BoostRing, distanceMeters = 200f, laneIndex = 0, magnitude = 1f });
		td.triggers.Add(new TrackTrigger{ type = TrackTrigger.TriggerType.SlowCloud, distanceMeters = 450f, laneIndex = 1, magnitude = 0.6f });
		return td;
	}

	private PlayerActions MakeActions()
	{
		var pa = new PlayerActions();
		pa.launch.launchTimingMs = 8;
		pa.afterburners.Add(new AfterburnerAction{ timeMs = 1200 });
		pa.afterburners.Add(new AfterburnerAction{ timeMs = 2600 });
		pa.laneChanges.Add(new LaneChangeAction{ timeMs = 1000, deltaLane = +1 });
		pa.laneChanges.Add(new LaneChangeAction{ timeMs = 1800, deltaLane = -1 });
		return pa;
	}

	[Test]
	public void RaceSimulator_IsDeterministic()
	{
		var plane = MakePlane();
		var track = MakeTrack();
		var actions = MakeActions();
		var sim = new RaceSimulator();
		int seed = 12345;

		var r1 = sim.Simulate(plane, track, actions, seed);
		var r2 = sim.Simulate(plane, track, actions, seed);

		Assert.AreEqual(r1.finishTimeMs, r2.finishTimeMs, "Finish times should match deterministically");
		Assert.AreEqual(r1.per50mSplitsMs.Count, r2.per50mSplitsMs.Count);
		for (int i = 0; i < r1.per50mSplitsMs.Count; i++) Assert.AreEqual(r1.per50mSplitsMs[i], r2.per50mSplitsMs[i]);
	}

	[Test]
	public void Validator_LowerBound_IsCorrect()
	{
		var plane = MakePlane();
		float len = 1000f;
		// Compute lower bound used by validator
		float accel = Mathf.Max(0.0001f, plane.thrust / plane.weight);
		int lowerBoundMs = Mathf.CeilToInt(Mathf.Sqrt(2f * len / accel) * 1000f);
		Assert.IsFalse(RaceValidator.IsFinishTimePhysicallyPossible(plane, len, lowerBoundMs - 1));
		Assert.IsTrue(RaceValidator.IsFinishTimePhysicallyPossible(plane, len, lowerBoundMs));
		Assert.IsTrue(RaceValidator.IsFinishTimePhysicallyPossible(plane, len, lowerBoundMs + 100));
	}

	[Test]
	public void Upgrade_Curve_IsMonotonic()
	{
		// Stat multiplier should be non-decreasing with level
		float prev = DragFlyRacer.Game.Meta.UpgradeService.StatMultiplierForLevel(0);
		for (int lv = 1; lv <= 10; lv++)
		{
			float cur = DragFlyRacer.Game.Meta.UpgradeService.StatMultiplierForLevel(lv);
			Assert.GreaterOrEqual(cur, prev, $"Stat multiplier not monotonic at level {lv}");
			prev = cur;
		}
		// Cost should increase with level for a given rarity
		int prevCost = DragFlyRacer.Game.Meta.UpgradeService.GetUpgradeCost(Rarity.Common, 0);
		for (int lv = 1; lv <= 10; lv++)
		{
			int c = DragFlyRacer.Game.Meta.UpgradeService.GetUpgradeCost(Rarity.Common, lv);
			Assert.Greater(c, prevCost, $"Cost not increasing at level {lv}");
			prevCost = c;
		}
	}

	[Test]
	public void Ghost_Replay_Equals_Original_Run()
	{
		var plane = MakePlane();
		var track = MakeTrack();
		var actions = MakeActions();
		int seed = 777;
		var sim = new RaceSimulator();
		var original = sim.Simulate(plane, track, actions, seed);

		var ghostRun = new GhostRun{ trackId = "test", randomSeed = seed, actions = actions, finishTimeMs = original.finishTimeMs };
		var replay = sim.Simulate(plane, track, ghostRun.actions, ghostRun.randomSeed);

		Assert.AreEqual(original.finishTimeMs, replay.finishTimeMs);
		Assert.AreEqual(original.per50mSplitsMs.Count, replay.per50mSplitsMs.Count);
		for (int i = 0; i < original.per50mSplitsMs.Count; i++) Assert.AreEqual(original.per50mSplitsMs[i], replay.per50mSplitsMs[i]);
	}
}
