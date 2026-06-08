using System;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;

namespace Microsoft.Office.Server.Search.ClickPredict;

public class BiasShrinkageOps : IGaussianShrinkageOps
{
	private int additionsBetweenShrink;

	private double epsilon;

	private double betaSquared;

	private Gaussian biasBelief;

	private int featureCount;

	private double priorClickProbability;

	private double noiseRatio;

	public int AdditionsBetweenShrink => additionsBetweenShrink;

	public double Epsilon => epsilon;

	public BiasShrinkageOps(int featureCount, double priorClickProbability, double noiseRatio, int additionsBetweenShrink, double epsilon)
	{
		this.featureCount = featureCount;
		this.priorClickProbability = priorClickProbability;
		this.noiseRatio = noiseRatio;
		this.additionsBetweenShrink = additionsBetweenShrink;
		this.epsilon = epsilon;
		betaSquared = PriorDistributions.BetaSquared(featureCount, noiseRatio);
		biasBelief = PriorDistributions.Bias(featureCount, priorClickProbability, noiseRatio);
	}

	public double Distance(GaussianWithTime current, GaussianWithTime prior)
	{
		double num = Integral.NormCdf((current.Value.Mu + biasBelief.Mu) / Math.Sqrt(current.Value.Variance + biasBelief.Variance + betaSquared));
		double num2 = Integral.NormCdf((prior.Value.Mu + biasBelief.Mu) / Math.Sqrt(prior.Value.Variance + biasBelief.Variance + betaSquared));
		return num * Math.Log(num / num2) + (1.0 - num) * Math.Log((1.0 - num) / (1.0 - num2));
	}

	public IGaussianShrinkageOps Clone()
	{
		return new BiasShrinkageOps(featureCount, priorClickProbability, noiseRatio, additionsBetweenShrink, epsilon);
	}
}
