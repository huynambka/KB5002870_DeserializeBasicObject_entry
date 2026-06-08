using System;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class Fraction
{
	private int numer;

	private int denom;

	private int whole;

	private int sign;

	private CultureInfo cultureInfo;

	internal Fraction(double d, string format, CultureInfo culture)
	{
		cultureInfo = culture;
		string[] array = format.Split('/');
		string text = array[1];
		int num = 0;
		int length = text.Length;
		checked
		{
			for (int i = 0; i < length && text[i] == '#'; i++)
			{
				num++;
			}
			Round(d, num);
			Reduce();
		}
	}

	public static bool IsFractionalFormat(string format)
	{
		return format?.Contains("/") ?? false;
	}

	public override string ToString()
	{
		checked
		{
			if (numer == 0 || denom == 0)
			{
				return string.Format(cultureInfo, "{0:#}", new object[1] { whole * sign });
			}
			if (whole == 0)
			{
				if (sign < 0)
				{
					return string.Format(cultureInfo, "- {0:##}/{1:##}", new object[2] { numer, denom });
				}
				return string.Format(cultureInfo, "{0:##}/{1:##}", new object[2] { numer, denom });
			}
			return string.Format(cultureInfo, "{0:#} {1:##}/{2:##}", new object[3]
			{
				whole * sign,
				numer,
				denom
			});
		}
	}

	private static int Gcd(int u, int v)
	{
		u = Math.Abs(u);
		v = Math.Abs(v);
		if (u == 0)
		{
			return v;
		}
		if (v == 0)
		{
			return u;
		}
		int num = 0;
		int num3;
		checked
		{
			while ((u & 1) == 0 && (v & 1) == 0)
			{
				u >>= 1;
				v >>= 1;
				num++;
			}
			int num2 = 1;
			if ((u & num2) > 0)
			{
				num3 = -v;
				goto IL_004a;
			}
			num3 = u;
			goto IL_0046;
		}
		IL_0046:
		num3 >>= 1;
		goto IL_004a;
		IL_004a:
		checked
		{
			if ((num3 & 1) != 0)
			{
				if (num3 > 0)
				{
					u = num3;
				}
				else
				{
					v = -num3;
				}
				num3 = u - v;
				if (num3 == 0)
				{
					return u << num;
				}
			}
			goto IL_0046;
		}
	}

	private void Reduce()
	{
		if (numer != 0 && denom != 0)
		{
			int num = Gcd(numer, denom);
			if (num != 1)
			{
				numer /= num;
				denom /= num;
			}
			checked
			{
				if (numer == 1 && denom == 1)
				{
					whole++;
					numer = 0;
					denom = 0;
				}
			}
		}
	}

	private void Round(double value, int numDenomDigits)
	{
		numDenomDigits = Math.Min(numDenomDigits, 5);
		if (value == 0.0)
		{
			numer = 0;
			denom = 0;
			whole = 0;
			sign = 1;
			return;
		}
		int num = ((!(value < 0.0)) ? 1 : (-1));
		value *= (double)num;
		double num2 = Math.Truncate(value);
		checked
		{
			whole = (int)num2;
			sign = num;
			uint num3 = 25000u;
			uint[] array = new uint[12]
			{
				100u, 125u, 250u, 500u, 1000u, 1250u, 2500u, 5000u, 10000u, 12500u,
				0u, 0u
			};
			array[10] = num3;
			uint[] array2 = array;
			uint num4 = ((numDenomDigits <= 1) ? 9u : (numDenomDigits switch
			{
				2 => 99u, 
				3 => 999u, 
				4 => 9999u, 
				_ => num3, 
			}));
			uint num5 = 100000u;
			double num6 = (value - num2) * (double)num5 + 0.5;
			uint num7 = (uint)num6;
			uint num8 = uint.MaxValue;
			uint num9 = 2u;
			int num10 = 0;
			do
			{
				uint num11;
				uint num12;
				unchecked
				{
					num11 = checked(num7 * num9 + unchecked(num5 / 2)) / num5;
					num12 = checked(num11 * num5) / num9;
				}
				uint num13 = ((num7 <= num12) ? (num12 - num7) : (num7 - num12));
				if (num13 < 1)
				{
					numer = (int)num11;
					denom = (int)num9;
					break;
				}
				if (num8 > num13)
				{
					num8 = num13;
					numer = (int)num11;
					denom = (int)num9;
				}
				num9 = ((num9 < 100) ? (num9 + 1) : array2[num10++]);
			}
			while (num9 <= num4 && num9 != 0);
			if (numer == denom)
			{
				numer = (denom = 1);
			}
		}
	}
}
