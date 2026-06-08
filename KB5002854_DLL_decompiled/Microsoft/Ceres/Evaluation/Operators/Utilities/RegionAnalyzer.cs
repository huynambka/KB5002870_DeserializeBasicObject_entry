using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.Operators.Graphs;

namespace Microsoft.Ceres.Evaluation.Operators.Utilities;

public static class RegionAnalyzer
{
	public static IList<TRegion> Analyze<TRegion>(OperatorGraph graph, Func<TRegion> regionFactory, Func<OperatorBase, bool> operatorIsBoundary) where TRegion : Region<TRegion>
	{
		IList<TRegion> list = new List<TRegion>();
		IDictionary<OperatorBase, TRegion> detectedMultiOutputOperators = new Dictionary<OperatorBase, TRegion>();
		foreach (OperatorBase root in graph.Roots)
		{
			TRegion val = regionFactory();
			list.Add(val);
			Recursive(root, list, val, detectedMultiOutputOperators, regionFactory, operatorIsBoundary);
		}
		if (list.Count == 1)
		{
			TRegion val2 = list[0];
			val2.GraphOperators = graph.Operators;
		}
		return list;
	}

	private static void Recursive<TRegion>(OperatorBase root, IList<TRegion> regions, TRegion current, IDictionary<OperatorBase, TRegion> detectedMultiOutputOperators, Func<TRegion> regionFactory, Func<OperatorBase, bool> operatorIsBoundary) where TRegion : Region<TRegion>
	{
		if (root.OutputCount > 1)
		{
			if (detectedMultiOutputOperators.Keys.Contains(root))
			{
				if (detectedMultiOutputOperators[root] != current)
				{
					TRegion obsolete = detectedMultiOutputOperators[root];
					MergeRegions(detectedMultiOutputOperators, current, regions, obsolete);
				}
				return;
			}
			detectedMultiOutputOperators.Add(root, current);
		}
		if (operatorIsBoundary(root))
		{
			TRegion val = CreateNewRegion(root, current, regionFactory);
			current = val;
			regions.Add(current);
		}
		foreach (Edge input in root.Inputs)
		{
			Recursive(input.Source, regions, current, detectedMultiOutputOperators, regionFactory, operatorIsBoundary);
		}
	}

	private static void MergeRegions<TRegion>(IDictionary<OperatorBase, TRegion> detectedMultiOutputOperators, TRegion current, IList<TRegion> regions, TRegion obsolete) where TRegion : Region<TRegion>
	{
		regions.Remove(obsolete);
		current.MergeInButKeepSelfBoundaries(obsolete);
		List<KeyValuePair<OperatorBase, TRegion>> list = detectedMultiOutputOperators.Where((KeyValuePair<OperatorBase, TRegion> p) => p.Value == obsolete).ToList();
		foreach (KeyValuePair<OperatorBase, TRegion> item in list)
		{
			detectedMultiOutputOperators.Remove(item.Key);
			detectedMultiOutputOperators.Add(item.Key, current);
		}
	}

	private static TRegion CreateNewRegion<TRegion>(OperatorBase root, TRegion current, Func<TRegion> regionFactory) where TRegion : Region<TRegion>
	{
		TRegion result = regionFactory();
		result.AddSuccessor(root, current);
		return result;
	}
}
