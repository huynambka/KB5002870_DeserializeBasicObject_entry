using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal abstract class RankObjective : Objective
{
	protected double[] mDiscount;

	internal bool Pointwise => false;

	internal override double[] Reward(double[] scores, int[] labels)
	{
		return null;
	}

	internal RankObjective()
	{
		mDiscount = null;
	}

	internal RankObjective(bool stdDiscount, int rankCutoff)
	{
		ComputeDiscount(stdDiscount, rankCutoff);
	}

	internal double MaxDCG(int[] gains)
	{
		List<double> list = new List<double>();
		foreach (double num in gains)
		{
			if (num > 0.0)
			{
				list.Add(0.0 - num);
			}
		}
		list.Sort();
		double num2 = 0.0;
		for (int j = 0; j < list.Count; j++)
		{
			num2 += mDiscount[j] * (0.0 - list[j]);
		}
		return num2;
	}

	internal void ComputeDiscount(bool stdDiscount, int rankCutoff)
	{
		mDiscount = new double[rankCutoff];
		for (int i = 0; i < rankCutoff; i++)
		{
			if (stdDiscount)
			{
				mDiscount[i] = Math.Log(2.0) / Math.Log(2 + i);
			}
			else
			{
				mDiscount[i] = Math.Pow(i + 1, -0.6);
			}
		}
	}

	internal IEnumerable<KeyValuePair<int, int>> ComputePairs(int[] gains)
	{
		int l = gains.Length;
		for (int i = 0; i < l; i++)
		{
			for (int j = i + 1; j < l; j++)
			{
				if (gains[i] > gains[j])
				{
					yield return new KeyValuePair<int, int>(i, j);
				}
				else if (gains[j] > gains[i])
				{
					yield return new KeyValuePair<int, int>(j, i);
				}
			}
		}
	}
}
