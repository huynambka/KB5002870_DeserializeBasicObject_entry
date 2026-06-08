using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class RankerResults
{
	internal Dictionary<long, double[]> Metrics;

	internal Dictionary<long, Dictionary<long, double>> Scores;

	internal RankerResults()
	{
		Metrics = new Dictionary<long, double[]>();
		Scores = new Dictionary<long, Dictionary<long, double>>();
	}

	internal void AddScores(long qid, long did, double score)
	{
		if (!Scores.ContainsKey(qid))
		{
			Scores.Add(qid, new Dictionary<long, double>());
		}
		Scores[qid].Add(did, score);
	}

	internal AggregateRankMetrics AggregateMetrics()
	{
		return new AggregateRankMetrics(Metrics.Values.ToList());
	}
}
