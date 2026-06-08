using System;
using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.GraphModel;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

public class GraphRankingFeature
{
	public int action;

	public double weight;

	public Func<Edge, double> function;

	public Func<List<double>, double> edgeCombination;

	public GraphRankingFeature(int action, double weight, Func<Edge, double> function, Func<List<double>, double> edgeCombination)
	{
		this.action = action;
		this.weight = weight;
		this.function = function;
		this.edgeCombination = edgeCombination;
	}

	public GraphRankingFeature(GraphRankingFeatureData grFeatureData)
	{
		Parse(grFeatureData);
	}

	public double Evaluate(Edge edge)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return weight * function(edge);
	}

	public double Rank(List<Edge> edges)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		List<double> list = new List<double>();
		foreach (Edge edge in edges)
		{
			list.Add(Evaluate(edge));
		}
		return edgeCombination(list);
	}

	private void Parse(GraphRankingFeatureData grFeatureData)
	{
		action = grFeatureData.Action;
		weight = grFeatureData.Weight;
		if (!string.IsNullOrEmpty(grFeatureData.Function))
		{
			GraphRankingUtils.ParseFunction(grFeatureData.Function, out var functionName, out var arg);
			GraphRankingUtils.AssignFunction(functionName, ref function, arg);
		}
		if (!string.IsNullOrEmpty(grFeatureData.EdgeCombination))
		{
			GraphRankingUtils.ParseFunction(grFeatureData.EdgeCombination, out var functionName2, out var _);
			GraphRankingUtils.AssignCombinationModeFunction(functionName2, ref edgeCombination);
		}
	}
}
