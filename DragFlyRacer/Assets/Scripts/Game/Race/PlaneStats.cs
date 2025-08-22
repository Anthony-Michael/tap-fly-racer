using System;
using UnityEngine;

namespace DragFlyRacer.Game.Race
{
	[Serializable]
	public class PlaneStats
	{
		[Min(0f)] public float thrust = 50f;            // N or abstract units
		[Min(0f)] public float drag = 0.02f;            // Quadratic drag coefficient
		[Min(0.01f)] public float weight = 10f;         // Mass units
		[Range(0f, 1f)] public float grip = 0.7f;       // 0..1, mitigates crosswind
		[Min(1)] public int lanes = 3;
		[Range(0f, 1f)] public float afterburnerBoost = 0.25f; // +% accel during boost
		[Range(0f, 1f)] public float overheatPenalty = 0.3f;   // -% accel when overheated
	}
}
