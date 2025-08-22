using System;
using System.Collections.Generic;

namespace DragFlyRacer.Telemetry
{
	[Serializable]
	public class TelemetryAggregates
	{
		public int sessions;
		public int racesStarted;
		public int racesFinished;
		public int racesWon;
		public int racesLost;

		public int launchPerfect;
		public int launchGood;
		public int launchOther;

		public int afterburnerPerfect;
		public int afterburnerGood;

		public int triggerBoostRing;
		public int triggerSlowCloud;
		public int triggerCrosswind;

		public int bestFinishMs = int.MaxValue;
	}

	[Serializable]
	public class TelemetryEnvelope
	{
		public TelemetryAggregates aggregates = new TelemetryAggregates();
		public List<string> funnelSteps = new List<string>();
		public long updatedAt;
	}
}
