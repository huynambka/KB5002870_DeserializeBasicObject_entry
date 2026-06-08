using System;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class RankMetricSource : Objective
{
	protected static int MaxDepth = 10;

	protected int mZeroMaxDCGVal = 1;

	protected double[] mRankCoeffs;

	internal int[] Gains => LabelMap;

	internal override double[] Gradient(double[] scores, int[] labels)
	{
		return null;
	}

	internal RankMetricSource(int zeroMaxDCG, int[] gains, double[] rankCoeffs, int metricsToRank)
	{
		MaxDepth = metricsToRank;
		LabelMap = gains;
		mRankCoeffs = rankCoeffs;
		mZeroMaxDCGVal = zeroMaxDCG;
	}

	internal int MaxGain(QueryData qdf)
	{
		int num = 0;
		foreach (TuningJudgementLabels value in qdf.JudgementsByDocID.Values)
		{
			int num2 = LabelMap[(int)value];
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	internal override double[] Reward(double[] outputs, int[] labels)
	{
		int num = outputs.Length;
		int num2 = 0;
		double[] array = new double[MaxDepth];
		array = new double[MaxDepth];
		int num3 = MaxDepth;
		if (num3 > num)
		{
			num3 = num;
		}
		double[] array2 = new double[num];
		int num4 = 0;
		int num5 = num2;
		while (num4 < num)
		{
			array2[num4] = 0.0 - outputs[num5];
			num4++;
			num5++;
		}
		int[] array3 = new int[num];
		Array.Copy(labels, num2, array3, 0, num);
		Array.Sort(array2, array3);
		double[] array4 = new double[num3];
		array4[0] = (double)LabelMap[array3[0]] * mRankCoeffs[0];
		for (int i = 1; i < num3; i++)
		{
			array4[i] = array4[i - 1] + (double)LabelMap[array3[i]] * mRankCoeffs[i];
		}
		int num6 = 0;
		for (int j = num2; j < num2 + num; j++)
		{
			if (labels[j] > 0)
			{
				array3[num6] = -labels[j];
				num6++;
			}
		}
		double[] array5 = new double[num3];
		if (num6 > 0)
		{
			int[] array6 = new int[num6];
			Array.Copy(array3, 0, array6, 0, num6);
			Array.Sort(array6);
			int num7 = Math.Min(num3, num6);
			array5 = new double[num3];
			for (int k = 0; k < num3; k++)
			{
				if (k == 0)
				{
					array5[0] = (double)LabelMap[-array6[0]] * mRankCoeffs[0];
				}
				else if (k < num7)
				{
					array5[k] = array5[k - 1] + (double)LabelMap[-array6[k]] * mRankCoeffs[k];
				}
				else
				{
					array5[k] = array5[k - 1];
				}
				if (array5[k] > 0.0)
				{
					array[k] = array4[k] / array5[k];
				}
			}
			for (int l = num3; l < MaxDepth; l++)
			{
				array[l] = array[num3 - 1];
			}
			return array;
		}
		throw new ZeroMaxDCGException("No documents with non-zero gains found for this query: please remove from set");
	}

	internal virtual double[] MaxDCG(int[] labels)
	{
		int num = labels.Length;
		int num2 = MaxDepth;
		if (num2 > num)
		{
			num2 = num;
		}
		double[] array = new double[num];
		int num3 = 0;
		int num4 = 0;
		while (num3 < num)
		{
			array[num3] = -labels[num4];
			num3++;
			num4++;
		}
		int[] array2 = new int[num];
		Array.Copy(labels, 0, array2, 0, num);
		Array.Sort(array, array2);
		double[] array3 = new double[num2];
		array3[0] = (double)LabelMap[array2[0]] * mRankCoeffs[0];
		for (int i = 1; i < num2; i++)
		{
			array3[i] = array3[i - 1] + (double)LabelMap[array2[i]] * mRankCoeffs[i];
		}
		int num5 = 0;
		for (int j = 0; j < num; j++)
		{
			if (labels[j] > 0)
			{
				array2[num5] = -labels[j];
				num5++;
			}
		}
		double[] array4 = new double[num2];
		if (num5 > 0)
		{
			int[] array5 = new int[num5];
			Array.Copy(array2, 0, array5, 0, num5);
			Array.Sort(array5);
			int num6 = Math.Min(num2, num5);
			array4 = new double[num2];
			for (int k = 0; k < num2; k++)
			{
				if (k == 0)
				{
					array4[0] = (double)LabelMap[-array5[0]] * mRankCoeffs[0];
				}
				else if (k < num6)
				{
					array4[k] = array4[k - 1] + (double)LabelMap[-array5[k]] * mRankCoeffs[k];
				}
				else
				{
					array4[k] = array4[k - 1];
				}
			}
			return array4;
		}
		throw new ZeroMaxDCGException("No documents with non-zero gains found for this query: please remove from set");
	}
}
