using System;

namespace Microsoft.Office.Server.Search.ClickPredict.Gaussians;

public abstract class Integral
{
	private const double Sqrt2 = 1.4142135623730951;

	private static double ErfC(double x)
	{
		if (double.IsNegativeInfinity(x))
		{
			return 2.0;
		}
		if (double.IsPositiveInfinity(x))
		{
			return 0.0;
		}
		double num = Math.Abs(x);
		double num2 = 1.0 / (1.0 + 0.5 * num);
		double num3 = num2 * Math.Exp((0.0 - num) * num - 1.26551223 + num2 * (1.00002368 + num2 * (0.37409196 + num2 * (0.09678418 + num2 * (-0.18628806 + num2 * (0.27886807 + num2 * (-1.13520398 + num2 * (1.48851587 + num2 * (-0.82215223 + num2 * 0.17087277)))))))));
		if (x >= 0.0)
		{
			return num3;
		}
		return 2.0 - num3;
	}

	private static double ErfCInv(double y)
	{
		if (y < 0.0 || y > 2.0)
		{
			throw new ArgumentException("Inverse complementary function not defined outside [0, 2].", "y");
		}
		if (y == 0.0)
		{
			return double.PositiveInfinity;
		}
		if (y == 2.0)
		{
			return double.NegativeInfinity;
		}
		double num3;
		if (y >= 0.0485 && y <= 1.9515)
		{
			double num = y - 1.0;
			double num2 = num * num;
			num3 = (((((0.01370600482778535 * num2 - 0.3051415712357203) * num2 + 1.524304069216834) * num2 - 3.057303267970988) * num2 + 2.710410832036097) * num2 - 0.8862269264526915) * num / (((((-0.05319931523264068 * num2 + 0.6311946752267222) * num2 - 2.432796560310728) * num2 + 4.175081992982483) * num2 - 3.32017038822143) * num2 + 1.0);
		}
		else if (y < 0.0485)
		{
			double num4 = Math.Sqrt(-2.0 * Math.Log(y / 2.0));
			num3 = (((((0.005504751339936943 * num4 + 0.2279687217114118) * num4 + 1.697592457770869) * num4 + 1.80293316878195) * num4 + -3.093354679843504) * num4 - 2.077595676404383) / ((((0.007784695709041462 * num4 + 0.3224671290700398) * num4 + 2.445134137142996) * num4 + 3.754408661907416) * num4 + 1.0);
		}
		else if (y > 1.9515)
		{
			double num5 = Math.Sqrt(-2.0 * Math.Log(1.0 - y / 2.0));
			num3 = (0.0 - (((((0.005504751339936943 * num5 + 0.2279687217114118) * num5 + 1.697592457770869) * num5 + 1.80293316878195) * num5 + -3.093354679843504) * num5 - 2.077595676404383)) / ((((0.007784695709041462 * num5 + 0.3224671290700398) * num5 + 2.445134137142996) * num5 + 3.754408661907416) * num5 + 1.0);
		}
		else
		{
			num3 = 0.0;
		}
		double num6 = (ErfC(num3) - y) / (-2.0 / Math.Sqrt(Math.PI) * Math.Exp((0.0 - num3) * num3));
		return num3 - num6 / (1.0 + num3 * num6);
	}

	public static double NormCdf(double t)
	{
		return ErfC((0.0 - t) / 1.4142135623730951) / 2.0;
	}

	public static double NormPdf(double t)
	{
		return 0.398942280401433 * Math.Exp((0.0 - t) * t / 2.0);
	}

	public static double NormInv(double p)
	{
		return -1.4142135623730951 * ErfCInv(2.0 * p);
	}

	public static double v(double t)
	{
		double num = NormCdf(t);
		if (num < 2.222758749E-162)
		{
			return 0.0 - t;
		}
		return NormPdf(t) / num;
	}

	public static double w(double t)
	{
		double num = v(t);
		if (num == 0.0)
		{
			return 0.0;
		}
		if (num == 0.0 - t)
		{
			return 1.0;
		}
		return num * (num + t);
	}
}
