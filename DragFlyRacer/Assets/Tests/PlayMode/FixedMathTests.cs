using NUnit.Framework;
using DragFlyRacer.Core;

public class FixedMathTests
{
	[Test]
	public void AddMulDiv_RoundTrip()
	{
		var a = FixedQ16.FromFloat(1.5f);
		var b = FixedQ16.FromFloat(2.25f);
		var c = a + b; // 3.75
		Assert.AreEqual(3.75f, c.ToFloat(), 1f / (1<<FixedQ16.FractionalBits));

		var d = a * b; // 3.375
		Assert.AreEqual(3.375f, d.ToFloat(), 2f / (1<<FixedQ16.FractionalBits));

		var e = b / a; // 1.5
		Assert.AreEqual(1.5f, e.ToFloat(), 2f / (1<<FixedQ16.FractionalBits));
	}

	[Test]
	public void ClampAndLerp()
	{
		var x = FixedQ16.FromFloat(-1f);
		var cl = FixedQ16.Clamp(x, FixedQ16.Zero, FixedQ16.One);
		Assert.AreEqual(0f, cl.ToFloat(), 0.0001f);

		var y = FixedQ16.Lerp(FixedQ16.Zero, FixedQ16.FromFloat(10f), FixedQ16.FromFloat(0.5f));
		Assert.AreEqual(5f, y.ToFloat(), 0.01f);
	}

	[Test]
	public void SqrtApprox_Works()
	{
		var v = FixedQ16.FromFloat(9f);
		var s = FixedQ16.SqrtApprox(v);
		Assert.AreEqual(3f, s.ToFloat(), 0.01f);
	}
}
