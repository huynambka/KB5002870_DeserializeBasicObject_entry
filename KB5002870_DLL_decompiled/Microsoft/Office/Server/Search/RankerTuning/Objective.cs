namespace Microsoft.Office.Server.Search.RankerTuning;

internal abstract class Objective
{
	internal int[] LabelMap;

	internal abstract double[] Reward(double[] scores, int[] labels);

	internal abstract double[] Gradient(double[] scores, int[] labels);

	internal Objective()
	{
		LabelMap = new int[2] { 0, 1 };
	}

	internal Objective(int[] labelMap)
	{
		LabelMap = labelMap;
	}
}
