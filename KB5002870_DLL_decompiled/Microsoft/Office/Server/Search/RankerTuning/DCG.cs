using System;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class DCG : RankMetricSource
{
	internal DCG(int zeroMaxDCG, int[] gains, double[] rankCoeffs, int metricsToRank)
		: base(zeroMaxDCG, gains, rankCoeffs, metricsToRank)
	{
	}

	internal override double[] Reward(double[] scores, int[] labels)
	{
		int num = scores.Length;
		if (num == 0)
		{
			return new double[1];
		}
		int num2 = 0;
		int num3 = RankMetricSource.MaxDepth;
		if (num3 > num)
		{
			num3 = num;
		}
		double[] array = new double[num];
		int num4 = 0;
		int num5 = num2;
		while (num4 < num)
		{
			array[num4] = 0.0 - scores[num5];
			num4++;
			num5++;
		}
		int[] array2 = new int[num];
		Array.Copy(labels, num2, array2, 0, num);
		Array.Sort(array, array2);
		double[] array3 = new double[num3];
		array3[0] = (double)LabelMap[array2[0]] * mRankCoeffs[0];
		for (int i = 1; i < num3; i++)
		{
			array3[i] = array3[i - 1] + (double)LabelMap[array2[i]] * mRankCoeffs[i];
		}
		return array3;
	}
}
