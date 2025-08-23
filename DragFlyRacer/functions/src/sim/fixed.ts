export const FRACTIONAL_BITS = 16;
export const ONE_RAW = 1 << FRACTIONAL_BITS;
export const HALF_RAW = ONE_RAW >> 1;

export class Fixed {
  readonly raw: number;
  private constructor(raw: number) { this.raw = raw | 0; }
  static fromRaw(raw: number): Fixed { return new Fixed(raw | 0); }
  static fromInt(v: number): Fixed { return new Fixed((v | 0) << FRACTIONAL_BITS); }
  static fromFloat(v: number): Fixed { return new Fixed(Math.round(v * ONE_RAW)); }
  toFloat(): number { return this.raw / ONE_RAW; }
  toIntFloor(): number { return this.raw >> FRACTIONAL_BITS; }

  add(b: Fixed): Fixed { return new Fixed((this.raw + b.raw) | 0); }
  sub(b: Fixed): Fixed { return new Fixed((this.raw - b.raw) | 0); }
  neg(): Fixed { return new Fixed((-this.raw) | 0); }
  mul(b: Fixed): Fixed {
    const mul = (this.raw as number) * (b.raw as number);
    const raw = ((mul + HALF_RAW) >> FRACTIONAL_BITS) | 0;
    return new Fixed(raw);
  }
  div(b: Fixed): Fixed {
    if (b.raw === 0) throw new Error('DivideByZero');
    const num = (this.raw as number) << FRACTIONAL_BITS;
    const adj = b.raw > 0 ? (b.raw >> 1) : -((b.raw >> 1));
    const raw = ((num + adj) / b.raw) | 0;
    return new Fixed(raw);
  }

  static cmp(a: Fixed, b: Fixed): number { return a.raw - b.raw; }
  static min(a: Fixed, b: Fixed): Fixed { return a.raw <= b.raw ? a : b; }
  static max(a: Fixed, b: Fixed): Fixed { return a.raw >= b.raw ? a : b; }
  static clamp(v: Fixed, mn: Fixed, mx: Fixed): Fixed {
    if (v.raw < mn.raw) return mn; if (v.raw > mx.raw) return mx; return v;
  }
  static lerp(a: Fixed, b: Fixed, t: Fixed): Fixed { return a.add(b.sub(a).mul(t)); }

  static sqrtApprox(v: Fixed): Fixed {
    if (v.raw <= 0) return Fixed.fromRaw(0);
    let val = (v.raw >>> 0) as number; // uint32
    let big = BigInt(val);
    big = big << BigInt(FRACTIONAL_BITS); // Q16.16 -> Q32.32
    let res = 0n;
    let bit = 1n << 62n;
    while (bit > big) bit >>= 2n;
    while (bit !== 0n) {
      if (big >= res + bit) { big -= res + bit; res = (res >> 1n) + bit; }
      else { res >>= 1n; }
      bit >>= 2n;
    }
    return Fixed.fromRaw(Number(res & BigInt(0xffffffff))); // back to Q16.16
  }
}

export const FX_ZERO = Fixed.fromRaw(0);
export const FX_ONE = Fixed.fromRaw(ONE_RAW);
