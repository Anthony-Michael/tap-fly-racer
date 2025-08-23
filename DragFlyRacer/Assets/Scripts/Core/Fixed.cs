using System;
using UnityEngine;

namespace DragFlyRacer.Core
{
	/// <summary>
	/// Fixed-point Q16.16 number. Backed by a 32-bit signed integer with 16 fractional bits.
	/// Deterministic across platforms. Provides basic arithmetic and helpers.
	/// </summary>
	[Serializable]
	public struct FixedQ16 : IEquatable<FixedQ16>, IComparable<FixedQ16>
	{
		public const int FractionalBits = 16;
		public const int OneRaw = 1 << FractionalBits;
		public const int HalfRaw = OneRaw >> 1;
		public const int MillisRaw = (OneRaw + 500) / 1000;

		public static readonly FixedQ16 Zero = new FixedQ16(0);
		public static readonly FixedQ16 One = new FixedQ16(OneRaw);
		public static readonly FixedQ16 Millis = new FixedQ16(MillisRaw);

		[SerializeField]
		private int _raw;

		public int Raw => _raw;

		public FixedQ16(int raw)
		{
			_raw = raw;
		}

		public FixedQ16(int integerPart, int fractionalMillis)
		{
			_raw = (integerPart << FractionalBits) + (int)Mathf.Round(fractionalMillis * MillisRaw);
		}

		public static FixedQ16 FromInt(int value) => new FixedQ16(value << FractionalBits);

		public static FixedQ16 FromFloat(float value)
		{
			// Rounds to nearest
			int raw = (int)Mathf.Round(value * OneRaw);
			return new FixedQ16(raw);
		}

		public float ToFloat() => _raw / (float)OneRaw;

		public int ToIntFloor() => _raw >> FractionalBits;

		public static FixedQ16 operator +(FixedQ16 a, FixedQ16 b) => new FixedQ16(a._raw + b._raw);
		public static FixedQ16 operator -(FixedQ16 a, FixedQ16 b) => new FixedQ16(a._raw - b._raw);
		public static FixedQ16 operator -(FixedQ16 v) => new FixedQ16(-v._raw);

		public static FixedQ16 operator *(FixedQ16 a, FixedQ16 b)
		{
			long mul = (long)a._raw * (long)b._raw;
			int raw = (int)((mul + HalfRaw) >> FractionalBits);
			return new FixedQ16(raw);
		}

		public static FixedQ16 operator /(FixedQ16 a, FixedQ16 b)
		{
			if (b._raw == 0) throw new DivideByZeroException();
			long num = ((long)a._raw << FractionalBits);
			int raw = (int)((num + (b._raw > 0 ? b._raw / 2 : -(b._raw / 2))) / b._raw);
			return new FixedQ16(raw);
		}

		public static bool operator ==(FixedQ16 a, FixedQ16 b) => a._raw == b._raw;
		public static bool operator !=(FixedQ16 a, FixedQ16 b) => a._raw != b._raw;
		public static bool operator <(FixedQ16 a, FixedQ16 b) => a._raw < b._raw;
		public static bool operator >(FixedQ16 a, FixedQ16 b) => a._raw > b._raw;
		public static bool operator <=(FixedQ16 a, FixedQ16 b) => a._raw <= b._raw;
		public static bool operator >=(FixedQ16 a, FixedQ16 b) => a._raw >= b._raw;

		public bool Equals(FixedQ16 other) => _raw == other._raw;
		public override bool Equals(object obj) => obj is FixedQ16 f && Equals(f);
		public override int GetHashCode() => _raw;
		public int CompareTo(FixedQ16 other) => _raw.CompareTo(other._raw);
		public override string ToString() => ToFloat().ToString("0.####");

		/// <summary>Clamp a value to [min, max].</summary>
		public static FixedQ16 Clamp(FixedQ16 v, FixedQ16 min, FixedQ16 max)
		{
			if (v._raw < min._raw) return min;
			if (v._raw > max._raw) return max;
			return v;
		}

		/// <summary>Linear interpolate between a and b by t in [0,1].</summary>
		public static FixedQ16 Lerp(FixedQ16 a, FixedQ16 b, FixedQ16 t)
		{
			return a + (b - a) * t;
		}

		/// <summary>
		/// Deterministic integer square root approximation using bitwise method.
		/// Returns floor(sqrt(v)).
		/// </summary>
		public static FixedQ16 SqrtApprox(FixedQ16 v)
		{
			if (v._raw <= 0) return Zero;
			// Convert to Q32.32 for precision during sqrt, then back to Q16.16
			ulong val = (ulong)(uint)v._raw;
			val <<= FractionalBits; // Q16.16 -> Q32.32
			ulong res = 0;
			ulong bit = 1UL << 62; // Highest power of four <= 2^64
			while (bit > val) bit >>= 2;
			while (bit != 0)
			{
				if (val >= res + bit)
				{
					val -= res + bit;
					res = (res >> 1) + bit;
				}
				else
				{
					res >>= 1;
				}
				bit >>= 2;
			}
			// res is Q16.16 result
			return new FixedQ16((int)res);
		}
	}
}
