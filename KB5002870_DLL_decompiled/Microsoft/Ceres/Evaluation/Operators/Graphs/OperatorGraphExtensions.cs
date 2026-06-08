using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs;

public static class OperatorGraphExtensions
{
	public static IEnumerable<Edge> GetEdges(this OperatorGraph graph)
	{
		return graph.Operators.SelectMany((OperatorBase op) => op.Outputs);
	}

	public static IList<Diamond> GetDiamondBasis(this OperatorGraph graph)
	{
		List<Diamond> list = new List<Diamond>();
		HashSet<Edge> hashSet = graph.MinimalSpanningForest();
		HashSet<Edge> hashSet2 = new HashSet<Edge>(graph.GetEdges().Except(hashSet));
		foreach (Edge item in hashSet2)
		{
			list.Add(DetectDiamond(item, hashSet));
		}
		return list;
	}

	private static Diamond DetectDiamond(Edge seed, HashSet<Edge> mst)
	{
		List<Edge> cycle = FindCycle(seed, mst);
		return new Diamond(cycle);
	}

	private static List<Edge> FindCycle(Edge seed, HashSet<Edge> mst)
	{
		HashSet<Edge> hashSet = new HashSet<Edge>();
		hashSet.Add(seed);
		HashSet<Edge> hashSet2 = hashSet;
		Queue<Edge> queue = new Queue<Edge>();
		queue.Enqueue(seed);
		IDictionary<Edge, Edge> dictionary = new Dictionary<Edge, Edge>();
		while (true)
		{
			Edge edge = queue.Dequeue();
			IEnumerable<Edge> inputs = edge.Source.Inputs;
			inputs = inputs.Concat(edge.Source.Outputs);
			if (edge != seed)
			{
				inputs = inputs.Concat(edge.Target.Inputs);
				inputs = inputs.Concat(edge.Target.Outputs);
			}
			foreach (Edge item in inputs)
			{
				if (item == edge)
				{
					continue;
				}
				if (item == seed && dictionary[edge] != seed)
				{
					List<Edge> list = new List<Edge>();
					Edge edge2 = edge;
					while (dictionary.ContainsKey(edge2))
					{
						list.Add(edge2);
						edge2 = dictionary[edge2];
					}
					list.Add(seed);
					return list;
				}
				if (!hashSet2.Contains(item))
				{
					hashSet2.Add(item);
					if (mst.Contains(item))
					{
						dictionary.Add(item, edge);
						queue.Enqueue(item);
					}
				}
			}
		}
	}

	public static void BreadthFirstSearch<T>(this OperatorGraph graph, IEnumerable<OperatorBase> initialQueue, Func<OperatorBase, OperatorGraph, IEnumerable<OperatorBase>> successor, T resultStorage, Action<OperatorBase, T> found, Func<OperatorBase, bool> stopSearch, Func<OperatorBase, T, bool> shortCircuitSearch)
	{
		HashSet<OperatorBase> visited = new HashSet<OperatorBase>();
		Queue<OperatorBase> queue = new Queue<OperatorBase>(initialQueue);
		while (queue.Any())
		{
			OperatorBase operatorBase = queue.Dequeue();
			if (visited.Contains(operatorBase))
			{
				continue;
			}
			visited.Add(operatorBase);
			found(operatorBase, resultStorage);
			if (stopSearch == null || !stopSearch(operatorBase))
			{
				foreach (OperatorBase item in from o in successor(operatorBase, graph)
					where !visited.Contains(o)
					select o)
				{
					queue.Enqueue(item);
				}
			}
			if (shortCircuitSearch != null && shortCircuitSearch(operatorBase, resultStorage))
			{
				break;
			}
		}
	}

	public static bool IsIsolatedDownstreamSubgraph(this OperatorGraph graph, OperatorBase subgraphRoot)
	{
		HashSet<OperatorBase> hashSet = new HashSet<OperatorBase>();
		hashSet.Add(subgraphRoot);
		HashSet<OperatorBase> hashSet2 = hashSet;
		foreach (OperatorBase item in subgraphRoot.Outputs.Select((Edge i) => i.Target))
		{
			RecursivelyTraverseAllEdges(hashSet2, item);
		}
		return graph.OperatorCount != hashSet2.Count;
	}

	private static void RecursivelyTraverseAllEdges(HashSet<OperatorBase> ops, OperatorBase current)
	{
		if (ops.Contains(current))
		{
			return;
		}
		ops.Add(current);
		foreach (OperatorBase item in current.Outputs.Select((Edge i) => i.Target))
		{
			RecursivelyTraverseAllEdges(ops, item);
		}
		foreach (OperatorBase item2 in current.Inputs.Select((Edge i) => i.Source))
		{
			RecursivelyTraverseAllEdges(ops, item2);
		}
	}

	public static bool IsIsolatedSubgraph(this OperatorGraph graph, OperatorBase subgraphRoot)
	{
		ICollection<OperatorBase> collection = graph.SubgraphOperators(subgraphRoot);
		HashSet<OperatorBase> hashSet = new HashSet<OperatorBase>();
		RecursiveFindUpstreamPlusSuccessors(hashSet, subgraphRoot);
		return hashSet.All(collection.Contains);
	}

	private static void RecursiveFindUpstreamPlusSuccessors(HashSet<OperatorBase> set, OperatorBase subgraphRoot)
	{
		set.Add(subgraphRoot);
		foreach (OperatorBase item in subgraphRoot.Inputs.Select((Edge i) => i.Source))
		{
			foreach (OperatorBase item2 in item.Outputs.Select((Edge i) => i.Target))
			{
				set.Add(item2);
			}
			RecursiveFindUpstreamPlusSuccessors(set, item);
		}
	}

	public static ICollection<OperatorBase> SubgraphOperators(this OperatorGraph graph, Edge edge, bool traverseOutputs)
	{
		if (!traverseOutputs)
		{
			return graph.SubgraphOperators(edge.Source);
		}
		HashSet<OperatorBase> hashSet = new HashSet<OperatorBase>();
		hashSet.Add(edge.Target);
		HashSet<OperatorBase> hashSet2 = hashSet;
		RecursiveFindPredecessorWithOutputs(hashSet2, edge.Source, edge.Target);
		hashSet2.Remove(edge.Target);
		return hashSet2;
	}

	public static ICollection<OperatorBase> SubgraphOperators(this OperatorGraph graph, OperatorBase subgraphRoot, bool traverseOutputs)
	{
		if (!traverseOutputs)
		{
			return graph.SubgraphOperators(subgraphRoot);
		}
		HashSet<OperatorBase> hashSet = new HashSet<OperatorBase>();
		RecursiveFindPredecessorWithOutputs(hashSet, subgraphRoot, subgraphRoot);
		return hashSet;
	}

	private static void RecursiveFindPredecessorWithOutputs(HashSet<OperatorBase> set, OperatorBase root, OperatorBase subgraphRoot)
	{
		set.Add(root);
		foreach (OperatorBase item in root.Inputs.Select((Edge i) => i.Source))
		{
			if (!set.Contains(item))
			{
				RecursiveFindPredecessorWithOutputs(set, item, subgraphRoot);
			}
		}
		if (root == subgraphRoot)
		{
			return;
		}
		foreach (OperatorBase item2 in root.Outputs.Select((Edge i) => i.Target))
		{
			if (!set.Contains(item2))
			{
				RecursiveFindPredecessorWithOutputs(set, item2, subgraphRoot);
			}
		}
	}

	public static ICollection<OperatorBase> SubgraphOperators(this OperatorGraph graph, OperatorBase subgraphRoot)
	{
		HashSet<OperatorBase> hashSet = new HashSet<OperatorBase>();
		RecursiveFindPredecessor(hashSet, subgraphRoot);
		return hashSet;
	}

	private static void RecursiveFindPredecessor(HashSet<OperatorBase> set, OperatorBase subgraphRoot)
	{
		set.Add(subgraphRoot);
		foreach (OperatorBase item in subgraphRoot.Inputs.Select((Edge i) => i.Source))
		{
			RecursiveFindPredecessor(set, item);
		}
	}

	public static int GetSourcePosition(this Edge edge)
	{
		return edge.Source.Outputs.IndexOf(edge);
	}

	public static int GetTargetPosition(this Edge edge)
	{
		return edge.Target.Inputs.IndexOf(edge);
	}

	public static void SafeAddEdge(this OperatorFlow graph, OperatorBase source, OperatorBase target)
	{
		if (!source.Outputs.Any((Edge e) => e.Target == target))
		{
			graph.AddEdge(source, target);
		}
	}

	public static OperatorFlow CopyGraphSegment(this OperatorGraph graph, IEnumerable<OperatorBase> segmentRoots)
	{
		List<OperatorBase> list = new List<OperatorBase>();
		foreach (OperatorBase segmentRoot in segmentRoots)
		{
			FindLeafs(segmentRoot, list);
		}
		return graph.CopyGraphSegment(segmentRoots, list);
	}

	private static void FindLeafs(OperatorBase current, List<OperatorBase> leafs)
	{
		if (current.InputCount == 0)
		{
			if (!leafs.Contains(current))
			{
				leafs.Add(current);
			}
			return;
		}
		foreach (Edge input in current.Inputs)
		{
			FindLeafs(input.Source, leafs);
		}
	}

	public static OperatorFlow CopyGraphSegment(this OperatorGraph graph, IEnumerable<OperatorBase> segmentRoots, IEnumerable<OperatorBase> segmentLeafs)
	{
		OperatorFlow operatorFlow = new OperatorFlow();
		HashSet<OperatorBase> rootsLookup = new HashSet<OperatorBase>(segmentRoots);
		Dictionary<OperatorBase, OperatorBase> added = new Dictionary<OperatorBase, OperatorBase>();
		foreach (OperatorBase segmentLeaf in segmentLeafs)
		{
			RecursiveCopyGraphSegmentDownstream(operatorFlow, segmentLeaf, rootsLookup, added);
		}
		return operatorFlow;
	}

	private static OperatorBase RecursiveCopyGraphSegmentDownstream(OperatorFlow outputFlow, OperatorBase op, HashSet<OperatorBase> rootsLookup, IDictionary<OperatorBase, OperatorBase> added)
	{
		if (!added.TryGetValue(op, out var value))
		{
			value = (added[op] = op.Duplicate());
			outputFlow.AddOperator(value);
			if (!rootsLookup.Contains(op))
			{
				foreach (OperatorBase item in op.Outputs.Select((Edge e) => e.Target))
				{
					if (!added.TryGetValue(item, out var value2))
					{
						value2 = RecursiveCopyGraphSegmentDownstream(outputFlow, item, rootsLookup, added);
					}
					outputFlow.AddEdge(value, value2);
				}
			}
		}
		return value;
	}

	public static HashSet<Edge> MinimalSpanningForest(this OperatorGraph graph)
	{
		HashSet<Edge> result = new HashSet<Edge>();
		HashSet<OperatorBase> visited = new HashSet<OperatorBase>();
		foreach (OperatorBase root in graph.Roots)
		{
			RecursiveSpanningTree(root, result, visited);
		}
		return result;
	}

	private static void RecursiveSpanningTree(OperatorBase seed, HashSet<Edge> result, HashSet<OperatorBase> visited)
	{
		visited.Add(seed);
		foreach (Edge input in seed.Inputs)
		{
			if (!visited.Contains(input.Source))
			{
				result.Add(input);
				RecursiveSpanningTree(input.Source, result, visited);
			}
		}
		foreach (Edge output in seed.Outputs)
		{
			if (!visited.Contains(output.Target))
			{
				result.Add(output);
				RecursiveSpanningTree(output.Target, result, visited);
			}
		}
	}
}
