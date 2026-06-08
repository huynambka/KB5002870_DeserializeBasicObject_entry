using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Server;

internal class TopologicallySortedGraph<Node> where Node : class
{
	private IList<Node> nodes;

	internal IEnumerable<Node> SortedNodes => nodes;

	internal TopologicallySortedGraph(IEnumerable<Node> nodes, IEnumerable<Tuple<Node, Node>> arcs, bool allowSelfReferences)
	{
		IList<Node> list = Sort(nodes, arcs, allowSelfReferences);
		this.nodes = list;
	}

	private static IList<Node> Sort(IEnumerable<Node> nodesDoNotEdit, IEnumerable<Tuple<Node, Node>> arcsDoNotEdit, bool allowSelfReferences)
	{
		IList<Node> list = new List<Node>(nodesDoNotEdit);
		List<Tuple<Node, Node>> list2 = new List<Tuple<Node, Node>>(arcsDoNotEdit);
		if (allowSelfReferences)
		{
			list2.RemoveAll((Tuple<Node, Node> arc) => arc.Item1 == arc.Item2);
		}
		IList<Tuple<Node, Node>> list3 = new List<Tuple<Node, Node>>(list2);
		IList<Node> list4 = new List<Node>();
		IList<Node> nodesWithNoIncomingEdges = GetNodesWithNoIncomingEdges(list, list3);
		while (nodesWithNoIncomingEdges.Count > 0)
		{
			Node val = nodesWithNoIncomingEdges.Last();
			nodesWithNoIncomingEdges.Remove(val);
			list4.Add(val);
			while (true)
			{
				GetNextDestination(val, list3, out var m, out var e);
				if (m == null)
				{
					break;
				}
				list3.Remove(e);
				if (GetSources(m, list3).Count() == 0)
				{
					nodesWithNoIncomingEdges.Add(m);
				}
			}
		}
		if (list3.Count > 0)
		{
			throw new InvalidOperationException("The graph could not be topologically sorted because it contains a cycle.");
		}
		return list4;
	}

	private static IList<Node> GetNodesWithNoIncomingEdges(IEnumerable<Node> nodes, IEnumerable<Tuple<Node, Node>> a)
	{
		IList<Node> list = new List<Node>(nodes);
		foreach (Tuple<Node, Node> item in a)
		{
			if (list.Contains(item.Item2))
			{
				list.Remove(item.Item2);
			}
		}
		return list;
	}

	private static void GetNextDestination(Node n, IEnumerable<Tuple<Node, Node>> a, out Node m, out Tuple<Node, Node> e)
	{
		foreach (Tuple<Node, Node> item in a)
		{
			if (item.Item1 == n)
			{
				m = item.Item2;
				e = item;
				return;
			}
		}
		m = null;
		e = null;
	}

	private static IEnumerable<Node> GetSources(Node m, IEnumerable<Tuple<Node, Node>> a)
	{
		IList<Node> list = new List<Node>();
		foreach (Tuple<Node, Node> item in a)
		{
			if (item.Item2 == m)
			{
				list.Add(item.Item1);
			}
		}
		return list;
	}
}
