using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.TestTools; // For [UnitySetUp] if you prefer
using Newtonsoft.Json; // Or Unity’s JsonUtility if you want built-in

public class FixtureExporter : MonoBehaviour
{
    [System.Serializable]
    public class FixtureAction
    {
        public string type;       // "launch" | "afterburner" | "laneChange"
        public int timestampMs;   // time in ms from start
        public int fromLane;      // for laneChange
        public int toLane;        // for laneChange
    }

    [System.Serializable]
    public class Fixture
    {
        public int seed;
        public List<FixtureAction> actions;
        public int finishTimeMs;
        public int[] splits;
    }

    [ContextMenu("Export Race Fixtures")]
    public void Export()
    {
        var fixtures = new List<Fixture>();

        // Example: generate 10 random seeds
        for (int i = 0; i < 10; i++)
        {
            int seed = Random.Range(1, int.MaxValue);

            // Example actions: one launch at t=0, random afterburners
            var actions = new List<FixtureAction>
            {
                new FixtureAction { type = "launch", timestampMs = 0 }
            };

            for (int j = 0; j < 3; j++)
            {
                actions.Add(new FixtureAction
                {
                    type = "afterburner",
                    timestampMs = (j+1) * 2000
                });
            }

            // Run through your deterministic RaceSimulator
            var result = RaceSimulator.Run(seed, actions);

            fixtures.Add(new Fixture
            {
                seed = seed,
                actions = actions,
                finishTimeMs = result.finishTimeMs,
                splits = result.splits
            });
        }

        var json = JsonConvert.SerializeObject(fixtures, Formatting.Indented);
        var path = Path.Combine(Application.dataPath, "../race_fixtures.json");
        File.WriteAllText(path, json);

        Debug.Log($"Exported fixtures to {path}");
    }
}