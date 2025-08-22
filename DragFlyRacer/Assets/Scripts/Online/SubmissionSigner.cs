using System;using System.Collections;using System.Text;using UnityEngine;using UnityEngine.Networking;using System.Collections.Generic;using DragFlyRacer.Game.Race;

namespace DragFlyRacer.Online
{
	public static class SubmissionSigner
	{
		[Serializable]
		public class SubmitPayload
		{
			public string trackId;
			public int seed;
			public PlayerActions playerActions;
			public int clientTimeMs;
			public int finishTimeMs;
			public string nonce;
			public long issuedAtMs;
		}

		public static SubmitPayload BuildPayload(string trackId, int seed, PlayerActions actions, int clientTimeMs, int finishTimeMs)
		{
			return new SubmitPayload
			{
				trackId = trackId,
				seed = seed,
				playerActions = actions,
				clientTimeMs = clientTimeMs,
				finishTimeMs = finishTimeMs,
				nonce = System.Guid.NewGuid().ToString(),
				issuedAtMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
			};
		}
	}
}
