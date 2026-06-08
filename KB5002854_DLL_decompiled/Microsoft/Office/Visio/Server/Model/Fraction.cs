using System;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Fraction
{
	private int numer;

	private int denom;

	private long whole;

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

	private static int ComputeGcd(int u, int v)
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
			int num = ComputeGcd(numer, denom);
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
			whole = 0L;
			sign = 1;
			return;
		}
		int num = ((!(value < 0.0)) ? 1 : (-1));
		value *= (double)num;
		double num2 = Math.Truncate(value);
		whole = Convert.ToInt64(num2);
		sign = num;
		uint[] array = new uint[12]
		{
			100u, 125u, 250u, 500u, 1000u, 1250u, 2500u, 5000u, 10000u, 12500u,
			25000u, 0u
		};
		uint num3 = ((numDenomDigits <= 1) ? 9u : (numDenomDigits switch
		{
			2 => 99u, 
			3 => 999u, 
			4 => 9999u, 
			_ => 25000u, 
		}));
		double num4 = (value - num2) * 100000.0 + 0.5;
		uint num5 = checked((uint)num4);
		uint num6 = uint.MaxValue;
		uint num7 = 2u;
		int num8 = 0;
		do
		{
			uint num9 = checked(num5 * num7 + 50000) / 100000;
			uint num10 = checked(num9 * 100000) / num7;
			checked
			{
				uint num11 = ((num5 <= num10) ? (num10 - num5) : (num5 - num10));
				if (num11 < 1)
				{
					numer = (int)num9;
					denom = (int)num7;
					break;
				}
				if (num6 > num11)
				{
					num6 = num11;
					numer = (int)num9;
					denom = (int)num7;
				}
				num7 = ((num7 < 100) ? (num7 + 1) : array[num8++]);
			}
		}
		while (num7 <= num3 && num7 != 0);
		if (numer == denom)
		{
			numer = (denom = 1);
		}
	}
}
