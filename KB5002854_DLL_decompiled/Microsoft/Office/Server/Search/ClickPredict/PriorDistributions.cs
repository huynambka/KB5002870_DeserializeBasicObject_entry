using System;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;

namespace Microsoft.Office.Server.Search.ClickPredict;

public abstract class PriorDistributions
{
	public static double BetaSquared(int featureCount, double noiseRatio)
	{
		return (double)featureCount * noiseRatio;
	}

	public static Gaussian Bias(int featureCount, double priorClickProbability, double noiseRatio)
	{
		double mean = Integral.NormInv(priorClickProbability) * Math.Sqrt(BetaSquared(featureCount, noiseRatio) + (double)featureCount);
		return Gaussian.CreateFromMeanAndVariance(mean, 1.0);
	}

	public static Gaussian NonBias()
	{
		return new Gaussian(0.0, 1.0);
	}
}
