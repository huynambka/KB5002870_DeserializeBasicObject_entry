using System;
using System.Collections.Generic;
using Microsoft.Ceres.Common.Utils.Collections;

namespace Microsoft.Ceres.Evaluation.Operators.Utilities;

public static class GraphAlgorithms
{
	private enum DfsColor : byte
	{
		Gray,
		Black
	}

	private sealed class TrajanNodeInfo
	{
		public int Index { get; set; }

		public int LowLink { get; set; }

		public bool InStack { get; set; }
	}

	public static bool GraphContains<TNode>(IEnumerable<TNode> searchSeeds, Func<TNode, bool> searchFor, Func<TNode, bool> terminateSearchAt, Func<TNode, IEnumerable<TNode>> successor)
	{
		HashSet<TNode> hashSet = new HashSet<TNode>();
		Queue<TNode> queue = new Queue<TNode>(searchSeeds);
		while (queue.Count > 0)
		{
			TNode val = queue.Dequeue();
			bool flag = terminateSearchAt(val);
			if (searchFor(val) && !flag)
			{
				return true;
			}
			if (!hashSet.Contains(val) && !flag)
			{
				hashSet.Add(val);
				EnumerableHelper.ForEach<TNode>(successor(val), (Action<TNode>)queue.Enqueue);
			}
		}
		return false;
	}

	public static IEnumerable<TNode> FindPathTo<TNode>(IEnumerable<TNode> searchSeeds, Func<TNode, bool> searchFor, Func<TNode, bool> terminateSearchAt, Func<TNode, IEnumerable<TNode>> successor)
	{
		HashSet<TNode> hashSet = new HashSet<TNode>();
		HashSet<TNode> hashSet2 = new HashSet<TNode>(searchSeeds);
		Queue<TNode> queue = new Queue<TNode>(searchSeeds);
		IDictionary<TNode, TNode> dictionary = new Dictionary<TNode, TNode>();
		while (queue.Count > 0)
		{
			TNode value = queue.Dequeue();
			bool flag = terminateSearchAt(value);
			if (searchFor(value) && !flag)
			{
				LinkedList<TNode> linkedList = new LinkedList<TNode>();
				linkedList.AddLast(value);
				while (!hashSet2.Contains(value) && dictionary.TryGetValue(value, out value))
				{
					linkedList.AddFirst(value);
				}
				return linkedList;
			}
			if (hashSet.Contains(value) || flag)
			{
				continue;
			}
			hashSet.Add(value);
			foreach (TNode item in successor(value))
			{
				queue.Enqueue(item);
				if (!dictionary.ContainsKey(item))
				{
					dictionary.Add(item, value);
				}
			}
		}
		return null;
	}

	public static void DiscoverGraph<TNode>(IEnumerable<TNode> seeds, Action<TNode> discovered, Func<TNode, bool> terminateAt, Func<TNode, IEnumerable<TNode>> successor)
	{
		HashSet<TNode> hashSet = new HashSet<TNode>();
		Queue<TNode> queue = new Queue<TNode>(seeds);
		while (queue.Count > 0)
		{
			TNode val = queue.Dequeue();
			if (!hashSet.Contains(val) && !terminateAt(val))
			{
				discovered(val);
				hashSet.Add(val);
				EnumerableHelper.ForEach<TNode>(successor(val), (Action<TNode>)queue.Enqueue);
			}
		}
	}

	public static void FindAll<TNode>(IEnumerable<TNode> searchSeeds, Action<TNode> found, Func<TNode, bool> searchFor, Func<TNode, bool> terminateSearchAt, Func<TNode, IEnumerable<TNode>> successor)
	{
		HashSet<TNode> hashSet = new HashSet<TNode>();
		Queue<TNode> queue = new Queue<TNode>(searchSeeds);
		while (queue.Count > 0)
		{
			TNode val = queue.Dequeue();
			if (!hashSet.Contains(val))
			{
				bool flag = terminateSearchAt(val);
				if (searchFor(val) && !flag)
				{
					found(val);
				}
				if (!flag)
				{
					hashSet.Add(val);
					EnumerableHelper.ForEach<TNode>(successor(val), (Action<TNode>)queue.Enqueue);
				}
			}
		}
	}

	public static bool ContainsCycle<TNode>(IEnumerable<TNode> nodes, Func<TNode, IEnumerable<TNode>> successor)
	{
		return DfsFindCycle(nodes, successor);
	}

	private static bool DfsFindCycle<TNode>(IEnumerable<TNode> nodes, Func<TNode, IEnumerable<TNode>> successor)
	{
		Dictionary<TNode, DfsColor> dictionary = new Dictionary<TNode, DfsColor>();
		bool flag = false;
		foreach (TNode node in nodes)
		{
			if (!dictionary.ContainsKey(node))
			{
				flag = DfsFindCycleVisit(node, dictionary, successor);
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	private static bool DfsFindCycleVisit<TNode>(TNode node, IDictionary<TNode, DfsColor> dfsState, Func<TNode, IEnumerable<TNode>> successor)
	{
		dfsState[node] = DfsColor.Gray;
		foreach (TNode item in successor(node))
		{
			if (dfsState.TryGetValue(item, out var value))
			{
				if (value == DfsColor.Gray)
				{
					return true;
				}
			}
			else if (DfsFindCycleVisit(item, dfsState, successor))
			{
				return true;
			}
		}
		dfsState[node] = DfsColor.Black;
		return false;
	}

	public static IEnumerable<IEnumerable<TNode>> GetStronglyConnectedComponents<TNode>(IEnumerable<TNode> nodes, Func<TNode, IEnumerable<TNode>> successor)
	{
		return TrajanStronglyConnectedComponents(nodes, successor);
	}

	private static IEnumerable<IEnumerable<TNode>> TrajanStronglyConnectedComponents<TNode>(IEnumerable<TNode> nodes, Func<TNode, IEnumerable<TNode>> successor)
	{
		int index = 0;
		Stack<TNode> stack = new Stack<TNode>();
		Dictionary<TNode, TrajanNodeInfo> dictionary = new Dictionary<TNode, TrajanNodeInfo>();
		List<IEnumerable<TNode>> list = new List<IEnumerable<TNode>>();
		foreach (TNode node in nodes)
		{
			if (!dictionary.ContainsKey(node))
			{
				TrajanVisit(node, stack, dictionary, list, ref index, successor);
			}
		}
		return list;
	}

	private static TrajanNodeInfo TrajanVisit<TNode>(TNode node, Stack<TNode> stack, Dictionary<TNode, TrajanNodeInfo> nodeInfo, List<IEnumerable<TNode>> sccCollection, ref int index, Func<TNode, IEnumerable<TNode>> successor)
	{
		TrajanNodeInfo trajanNodeInfo = new TrajanNodeInfo();
		trajanNodeInfo.Index = index;
		trajanNodeInfo.LowLink = index;
		trajanNodeInfo.InStack = true;
		TrajanNodeInfo trajanNodeInfo2 = trajanNodeInfo;
		nodeInfo.Add(node, trajanNodeInfo2);
		index++;
		stack.Push(node);
		foreach (TNode item in successor(node))
		{
			if (!nodeInfo.TryGetValue(item, out var value))
			{
				value = TrajanVisit(item, stack, nodeInfo, sccCollection, ref index, successor);
				trajanNodeInfo2.LowLink = Math.Min(trajanNodeInfo2.LowLink, value.LowLink);
			}
			else if (value.InStack)
			{
				trajanNodeInfo2.LowLink = Math.Min(trajanNodeInfo2.LowLink, value.Index);
			}
		}
		if (trajanNodeInfo2.Index == trajanNodeInfo2.LowLink)
		{
			List<TNode> list = new List<TNode>();
			TNode val;
			do
			{
				val = stack.Pop();
				nodeInfo[val].InStack = false;
				list.Add(val);
			}
			while (!object.Equals(val, node));
			sccCollection.Add(list);
		}
		return trajanNodeInfo2;
	}
}
