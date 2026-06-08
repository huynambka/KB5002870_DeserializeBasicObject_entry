namespace Microsoft.Office.Server.Search.RankerTuning;

internal abstract class PointwiseObjective : Objective
{
	internal abstract double Reward(double score, int label);

	internal abstract double Gradient(double score, int label);

	internal override double[] Reward(double[] scores, int[] labels)
	{
		return new double[1] { Reward(scores[0], labels[0]) };
	}

	internal override double[] Gradient(double[] scores, int[] labels)
	{
		return new double[1] { Gradient(scores[0], labels[0]) };
	}

	internal PointwiseObjective()
	{
	}
}
