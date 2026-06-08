using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class LambdaRank : RankObjective
{
	internal LambdaRank()
		: base(stdDiscount: false, 1000)
	{
	}

	internal override double[] Reward(double[] scores, int[] labels)
	{
		return null;
	}

	internal override double[] Gradient(double[] scores, int[] gains)
	{
		double[] array = new double[scores.Length];
		int[] array2 = ComputeRank(scores);
		foreach (KeyValuePair<int, int> item in ComputePairs(gains))
		{
			int key = item.Key;
			int value = item.Value;
			double num = 2.0 * (scores[key] - scores[value]);
			double num3;
			if (num > 0.0)
			{
				double num2 = Math.Exp(0.0 - num);
				num3 = 2.0 * num2 / (1.0 + num2);
			}
			else
			{
				num3 = 2.0 / (1.0 + Math.Exp(num));
			}
			double num4 = ((array2[key] >= mDiscount.Length) ? 0.0 : mDiscount[array2[key]]);
			double num5 = ((array2[value] >= mDiscount.Length) ? 0.0 : mDiscount[array2[value]]);
			double num6 = Math.Abs((double)(gains[key] - gains[value]) * (num4 - num5) * num3);
			array[value] -= num6;
			array[key] += num6;
		}
		double num7 = 1.0 / MaxDCG(gains);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] *= num7;
		}
		return array;
	}

	protected int[] ComputeRank(double[] scores)
	{
		double[] array = new double[scores.Length];
		int[] array2 = new int[scores.Length];
		for (int i = 0; i < scores.Length; i++)
		{
			array2[i] = i;
			array[i] = 0.0 - scores[i];
		}
		Array.Sort(array, array2);
		int[] array3 = new int[scores.Length];
		for (int j = 0; j < scores.Length; j++)
		{
			array3[array2[j]] = j;
		}
		return array3;
	}
}
