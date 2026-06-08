using System;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;
using Microsoft.Office.Server.Search.ClickPredict.Time;

namespace Microsoft.Office.Server.Search.ClickPredict;

public abstract class Probit
{
	private static double TotalMu(GaussianWithTime[] beliefs)
	{
		double num = 0.0;
		for (int i = 0; i < beliefs.Length; i++)
		{
			num += beliefs[i].Value.Mean;
		}
		return num;
	}

	private static double TotalSigmaSquared(GaussianWithTime[] beliefs)
	{
		double num = 0.0;
		for (int i = 0; i < beliefs.Length; i++)
		{
			num += beliefs[i].Value.Variance;
		}
		return num;
	}

	private static double TotalSigmaSquaredWithTime(GaussianWithTime[] beliefs, ModuloTimeOption time, ushort maxTimeDifference, double tauSquared)
	{
		double num = 0.0;
		for (int i = 0; i < beliefs.Length; i++)
		{
			num += 1.0 / beliefs[i].GetPrecisionWithTime(time, maxTimeDifference, tauSquared);
		}
		return num;
	}

	public static double MeanPredictedProbClick(GaussianWithTime[] beliefs, double betaSquared)
	{
		double num = TotalSigmaSquared(beliefs);
		double num2 = TotalMu(beliefs);
		return Integral.NormCdf(num2 / Math.Sqrt(num + betaSquared));
	}

	public static double MedianPredictedProbClick(GaussianWithTime[] beliefs, double betaSquared)
	{
		double num = TotalMu(beliefs);
		return Integral.NormCdf(num / Math.Sqrt(betaSquared));
	}

	public static ConfidenceInterval ConfidenceIntervalPredictedProbClick(GaussianWithTime[] beliefs, double betaSquared, double significanceLevel)
	{
		double num = Math.Sqrt(TotalSigmaSquared(beliefs));
		double num2 = Math.Sqrt(betaSquared);
		double num3 = TotalMu(beliefs);
		double num4 = Integral.NormInv((1.0 + significanceLevel) / 2.0);
		double lower = Integral.NormCdf((num3 - num4 * num) / num2);
		double upper = Integral.NormCdf((num3 + num4 * num) / num2);
		return new ConfidenceInterval(lower, upper, significanceLevel);
	}

	public static ClickProbabilityDistribution PredictedProbClickDistribution(GaussianWithTime[] beliefs, double betaSquared, double significanceLevel)
	{
		double num = TotalMu(beliefs);
		double num2 = TotalSigmaSquared(beliefs);
		double num3 = Math.Sqrt(num2);
		double num4 = Math.Sqrt(betaSquared);
		double mean = Integral.NormCdf(num / Math.Sqrt(num2 + betaSquared));
		double median = Integral.NormCdf(num / num4);
		double num5 = Integral.NormInv((1.0 + significanceLevel) / 2.0);
		double lowerQuantile = Integral.NormCdf((num - num5 * num3) / num4);
		double upperQuantile = Integral.NormCdf((num + num5 * num3) / num4);
		return new ClickProbabilityDistribution(mean, median, lowerQuantile, upperQuantile, significanceLevel, num, num2);
	}

	public static double SampleProbClick(GaussianWithTime[] beliefs, double betaSquared, ISampler sampler)
	{
		double d = TotalSigmaSquared(beliefs);
		double num = TotalMu(beliefs);
		return Integral.NormCdf((sampler.NextDouble() * Math.Sqrt(d) + num) / Math.Sqrt(betaSquared));
	}

	public static double EPUpdate(GaussianWithTime[] beliefs, double betaSquared, bool click, ModuloTimeOption time, ushort maxTimeDifference, double tauSquared)
	{
		double num = TotalSigmaSquaredWithTime(beliefs, time, maxTimeDifference, tauSquared);
		double num2 = TotalMu(beliefs);
		double num3 = num + betaSquared;
		double num4 = Math.Sqrt(num3);
		double num5 = (click ? Integral.v(num2 / num4) : (0.0 - Integral.v((0.0 - num2) / num4)));
		double num6 = (click ? Integral.w(num2 / num4) : Integral.w((0.0 - num2) / num4));
		for (int i = 0; i < beliefs.Length; i++)
		{
			GaussianWithTime gaussianWithTime = beliefs[i];
			Gaussian valueWithTime = gaussianWithTime.GetValueWithTime(time, maxTimeDifference, tauSquared);
			double num7 = valueWithTime.Mu + valueWithTime.Variance / num4 * num5;
			double num8 = valueWithTime.Variance * (1.0 - valueWithTime.Variance / num3 * num6);
			ref GaussianWithTime reference = ref beliefs[i];
			reference = new GaussianWithTime(new Gaussian(num7 / num8, 1.0 / num8), time);
		}
		return Integral.NormCdf(num2 / Math.Sqrt(num + betaSquared));
	}

	public static double EPUpdate(GaussianWithTime[] beliefs, double betaSquared, bool click)
	{
		double num = TotalSigmaSquared(beliefs);
		double num2 = TotalMu(beliefs);
		double num3 = num + betaSquared;
		double num4 = Math.Sqrt(num3);
		double num5 = (click ? Integral.v(num2 / num4) : (0.0 - Integral.v((0.0 - num2) / num4)));
		double num6 = (click ? Integral.w(num2 / num4) : Integral.w((0.0 - num2) / num4));
		for (int i = 0; i < beliefs.Length; i++)
		{
			GaussianWithTime gaussianWithTime = beliefs[i];
			Gaussian value = gaussianWithTime.Value;
			double num7 = value.Mu + value.Variance / num4 * num5;
			double num8 = value.Variance * (1.0 - value.Variance / num3 * num6);
			ref GaussianWithTime reference = ref beliefs[i];
			reference = new GaussianWithTime(new Gaussian(num7 / num8, 1.0 / num8));
		}
		return Integral.NormCdf(num2 / Math.Sqrt(num + betaSquared));
	}
}
