using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using DragFlyRacer.Game.Race;

public class RaceSimulatorDeterminismTests
{
	private PlaneStats MakePlane()
	{
		return new PlaneStats { thrust = 55f, drag = 0.018f, weight = 10.5f, grip = 0.7f, lanes = 3, afterburnerBoost = 0.25f, overheatPenalty = 0.3f };
	}

	private TrackData MakeTrack()
	{
		var td = ScriptableObject.CreateInstance<TrackData>();
		td.trackLengthMeters = 800f;
		td.triggers.Add(new TrackTrigger{ type = TrackTrigger.TriggerType.BoostRing, distanceMeters = 200f, laneIndex = 0, magnitude = 1f });
		return td;
	}

	private PlayerActions MakeActions()
	{
		var pa = new PlayerActions();
		pa.launch.launchTimingMs = 10;
		pa.afterburners = new List<AfterburnerAction>{ new AfterburnerAction{ timeMs = 1200 }, new AfterburnerAction{ timeMs = 2600 } };
		pa.laneChanges = new List<LaneChangeAction>{ new LaneChangeAction{ timeMs = 900, deltaLane = +1 } };
		return pa;
	}

	[Test]
	public void Deterministic_For_Seeds()
	{
		var plane = MakePlane();
		var track = MakeTrack();
		var actions = MakeActions();
		var sim = new RaceSimulator();

		for (int seed = 1; seed <= 100; seed++)
		{
			var r1 = sim.Simulate(plane, track, actions, seed);
			var r2 = sim.Simulate(plane, track, actions, seed);
			Assert.AreEqual(r1.finishTimeMs, r2.finishTimeMs, $"seed {seed}");
			Assert.AreEqual(r1.per50mSplitsMs.Count, r2.per50mSplitsMs.Count);
			for (int i = 0; i < r1.per50mSplitsMs.Count; i++) Assert.AreEqual(r1.per50mSplitsMs[i], r2.per50mSplitsMs[i]);
		}
	}
}
