using System;
using System.Drawing;

namespace Microsoft.AnalysisServices.Common;

public static class ColorHelper
{
	public struct HSB
	{
		public byte H { get; set; }

		public byte S { get; set; }

		public byte B { get; set; }

		public override bool Equals(object obj)
		{
			if (obj is HSB hSB)
			{
				return hSB == this;
			}
			return false;
		}

		public static bool operator ==(HSB x, HSB y)
		{
			if (x.H == y.H && x.S == y.S)
			{
				return x.B == y.B;
			}
			return false;
		}

		public static bool operator !=(HSB x, HSB y)
		{
			if (x.H == y.H && x.S == y.S)
			{
				return x.B != y.B;
			}
			return true;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}

	public struct HSL
	{
		public double H { get; set; }

		public double S { get; set; }

		public double L { get; set; }

		public override bool Equals(object obj)
		{
			if (obj is HSL hSL)
			{
				return hSL == this;
			}
			return false;
		}

		public static bool operator ==(HSL x, HSL y)
		{
			if (x.H == y.H && x.S == y.S)
			{
				return x.L == y.L;
			}
			return false;
		}

		public static bool operator !=(HSL x, HSL y)
		{
			if (x.H == y.H && x.S == y.S)
			{
				return x.L != y.L;
			}
			return true;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}

	public static Color HSL2RGB(HSL hsl)
	{
		double num;
		double num2;
		double num3;
		if (hsl.S == 0.0)
		{
			num = (num2 = (num3 = hsl.L));
		}
		else
		{
			double num4 = ((!(hsl.L < 0.5)) ? (hsl.L + hsl.S - hsl.L * hsl.S) : (hsl.L * (1.0 + hsl.S)));
			double temp = 2.0 * hsl.L - num4;
			num = MoreConvert("r", hsl.H, temp, num4);
			num2 = MoreConvert("g", hsl.H, temp, num4);
			num3 = MoreConvert("b", hsl.H, temp, num4);
		}
		return Color.FromArgb((int)(num * 255.0), (int)(num2 * 255.0), (int)(num3 * 255.0));
	}

	public static HSL RGB2HSL(Color rgbColor)
	{
		double num = (double)(int)rgbColor.R / 255.0;
		double num2 = (double)(int)rgbColor.G / 255.0;
		double num3 = (double)(int)rgbColor.B / 255.0;
		double num4 = ((num > num2) ? num : num2);
		num4 = ((num4 > num3) ? num4 : num3);
		double num5 = ((num < num2) ? num : num2);
		num5 = ((num5 < num3) ? num5 : num3);
		double h = ((num4 == num5) ? 0.0 : ((num4 == num) ? ((60.0 * (num2 - num3) / (num4 - num5) + 360.0) % 360.0 / 360.0) : ((num4 != num2) ? ((60.0 * (num - num2) / (num4 - num5) + 240.0) / 360.0) : ((60.0 * (num3 - num) / (num4 - num5) + 120.0) / 360.0))));
		double num6 = 0.5 * (num4 + num5);
		double s = ((num4 == num5) ? 0.0 : ((!(num6 <= 0.5)) ? ((num4 - num5) / (2.0 - num4 - num5)) : ((num4 - num5) / (num4 + num5))));
		return new HSL
		{
			H = h,
			S = s,
			L = num6
		};
	}

	public static uint RGB2HSBUint(Color rgbColor)
	{
		HSL hsl = RGB2HSL(rgbColor);
		HSB hsb = HSL2HSB(hsl);
		return HSB2Uint(hsb);
	}

	private static HSB HSL2HSB(HSL hsl)
	{
		HSB result = new HSB
		{
			H = (byte)(255.0 * hsl.H),
			S = (byte)(255.0 * hsl.S)
		};
		if (0.1793 <= hsl.L && hsl.L <= 0.9821)
		{
			result.B = (byte)(257.7 + 149.9 * Math.Log(hsl.L));
		}
		else
		{
			result.B = (byte)(255.0 * hsl.L);
		}
		return result;
	}

	private static uint HSB2Uint(HSB hsb)
	{
		return (uint)(hsb.H | (hsb.S << 8) | (hsb.B << 16));
	}

	private static double MoreConvert(string componentName, double H, double temp1, double temp2)
	{
		double num = (string.Equals(componentName, "r", StringComparison.OrdinalIgnoreCase) ? (H + 1.0 / 3.0) : ((!string.Equals(componentName, "g", StringComparison.OrdinalIgnoreCase)) ? (H - 1.0 / 3.0) : H));
		if (num < 0.0)
		{
			num += 1.0;
		}
		else if (num > 1.0)
		{
			num -= 1.0;
		}
		if (6.0 * num < 1.0)
		{
			return temp1 + (temp2 - temp1) * 6.0 * num;
		}
		if (2.0 * num < 1.0)
		{
			return temp2;
		}
		if (3.0 * num < 2.0)
		{
			return temp1 + (temp2 - temp1) * (2.0 / 3.0 - num) * 6.0;
		}
		return temp1;
	}
}
