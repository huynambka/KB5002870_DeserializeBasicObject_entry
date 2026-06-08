using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class AggregateRankMetrics
{
	internal int SampleSize;

	internal double[] SampleMeans;

	internal double[] SampleVars;

	internal AggregateRankMetrics(int sampleSize, double[] means)
	{
		SampleMeans = means;
		SampleSize = sampleSize;
	}

	internal AggregateRankMetrics(List<double[]> results)
	{
		SampleSize = results.Count;
		int num = results[0].Length;
		SampleMeans = new double[num];
		foreach (double[] result in results)
		{
			for (int i = 0; i < num; i++)
			{
				SampleMeans[i] += result[i];
			}
		}
		for (int j = 0; j < SampleMeans.Length; j++)
		{
			SampleMeans[j] /= SampleSize;
		}
	}

	internal string PrintResultVector()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("Nq:{0}\t", SampleSize);
		double[] sampleMeans = SampleMeans;
		foreach (double num in sampleMeans)
		{
			stringBuilder.AppendFormat("{0:F4}\t", num * 100.0);
		}
		return stringBuilder.ToString();
	}
}
