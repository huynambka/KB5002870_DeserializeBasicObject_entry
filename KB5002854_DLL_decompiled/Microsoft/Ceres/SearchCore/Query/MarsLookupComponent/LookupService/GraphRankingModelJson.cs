using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.SearchCore.GraphModel;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

public class GraphRankingModelJson : IGraphRankingModel
{
	internal static readonly LogContext LogContext = new LogContext("[ GraphRankingModelJson ] ");

	public List<GraphRankingFeature> features;

	public Func<List<double>, double> actorCombination;

	public Func<List<double>, double> featureCombination;

	private static long nowInTicks = DateTime.UtcNow.Ticks;

	public static long TimeNowInTicks => nowInTicks;

	public GraphRankingModelJson(GraphRankingModelData grModelData)
	{
		Parse(grModelData);
		nowInTicks = DateTime.UtcNow.Ticks;
	}

	public GraphRankingModelJson(string jsonStr)
	{
		GraphRankingModelData grModelData = GraphRankingUtils.ParseJsonToGraphRankingModel(jsonStr);
		Parse(grModelData);
		nowInTicks = DateTime.UtcNow.Ticks;
	}

	private void Parse(GraphRankingModelData grModelData)
	{
		List<GraphRankingFeatureData> list = grModelData.Features.ToList();
		features = new List<GraphRankingFeature>(list.Count());
		foreach (GraphRankingFeatureData item in list)
		{
			features.Add(new GraphRankingFeature(item));
		}
		GraphRankingUtils.ParseFunction(grModelData.ActorCombination, out var functionName, out var arg);
		GraphRankingUtils.AssignCombinationModeFunction(functionName, ref actorCombination);
		GraphRankingUtils.ParseFunction(grModelData.FeatureCombination, out functionName, out arg);
		GraphRankingUtils.AssignCombinationModeFunction(functionName, ref featureCombination);
	}

	private double RankActorEdges(List<Edge> edges)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		List<double> list = new List<double>(features.Count);
		foreach (GraphRankingFeature feature in features)
		{
			List<Edge> list2 = new List<Edge>();
			foreach (Edge edge in edges)
			{
				Edge current2 = edge;
				int action = feature.action;
				EdgeProperties properties = ((Edge)(ref current2)).Properties;
				if (action == ((EdgeProperties)(ref properties)).Action || feature.action == -1)
				{
					list2.Add(current2);
				}
			}
			if (list2.Count > 0)
			{
				list.Add(feature.Rank(list2));
			}
			list2.Clear();
		}
		if (list.Count <= 0)
		{
			return 0.0;
		}
		return featureCombination(list);
	}

	public double Rank(List<Edge> edges)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		edges.Sort();
		List<Edge> list = new List<Edge>();
		List<double> list2 = new List<double>();
		long num;
		if (edges.Count != 0)
		{
			Edge val = edges[0];
			num = ((Edge)(ref val)).ActorId;
		}
		else
		{
			num = -1L;
		}
		long num2 = num;
		for (int i = 0; i < edges.Count; i++)
		{
			Edge val2 = edges[i];
			long actorId = ((Edge)(ref val2)).ActorId;
			if (actorId != num2)
			{
				list2.Add(RankActorEdges(list));
				list.Clear();
				num2 = actorId;
			}
			list.Add(edges[i]);
		}
		if (list.Count != 0)
		{
			list2.Add(RankActorEdges(list));
			list.Clear();
		}
		return actorCombination(list2);
	}
}
