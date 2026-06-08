using System;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;

namespace Microsoft.Office.Server.Search.ClickPredict;

public class GaussianShrinkageOps : IGaussianShrinkageOps
{
	private int additionsBetweenShrink;

	private double epsilon;

	private double betaSquared;

	private int featureCount;

	private double noiseRatio;

	public int AdditionsBetweenShrink => additionsBetweenShrink;

	public double Epsilon => epsilon;

	public GaussianShrinkageOps(int featureCount, double noiseRatio, int additionsBetweenShrink, double epsilon)
	{
		this.additionsBetweenShrink = additionsBetweenShrink;
		this.epsilon = epsilon;
		betaSquared = PriorDistributions.BetaSquared(featureCount, noiseRatio);
		this.featureCount = featureCount;
		this.noiseRatio = noiseRatio;
	}

	public double Distance(GaussianWithTime current, GaussianWithTime prior)
	{
		double num = Integral.NormCdf(current.Value.Mu / Math.Sqrt(current.Value.Variance + betaSquared));
		double num2 = Integral.NormCdf(prior.Value.Mu / Math.Sqrt(prior.Value.Variance + betaSquared));
		return num * Math.Log(num / num2) + (1.0 - num) * Math.Log((1.0 - num) / (1.0 - num2));
	}

	public IGaussianShrinkageOps Clone()
	{
		return new GaussianShrinkageOps(featureCount, noiseRatio, additionsBetweenShrink, epsilon);
	}
}
