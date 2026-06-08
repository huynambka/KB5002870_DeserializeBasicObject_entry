using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint
{
	// Token: 0x0200270C RID: 9996
	internal class TopologicallySortedGraph<Node> where Node : class
	{
		// Token: 0x060181B4 RID: 98740 RVA: 0x0091B110 File Offset: 0x00919310
		internal TopologicallySortedGraph(IEnumerable<Node> nodes, IEnumerable<Tuple<Node, Node>> arcs, bool allowSelfReferences)
		{
			IList<Node> list = TopologicallySortedGraph<Node>.Sort(nodes, arcs, allowSelfReferences);
			this.nodes = list;
		}

		// Token: 0x17007446 RID: 29766
		// (get) Token: 0x060181B5 RID: 98741 RVA: 0x0091B133 File Offset: 0x00919333
		internal IEnumerable<Node> SortedNodes
		{
			get
			{
				return this.nodes;
			}
		}

		// Token: 0x060181B6 RID: 98742 RVA: 0x0091B158 File Offset: 0x00919358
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
			IList<Node> nodesWithNoIncomingEdges = TopologicallySortedGraph<Node>.GetNodesWithNoIncomingEdges(list, list3);
			while (nodesWithNoIncomingEdges.Count > 0)
			{
				Node node = nodesWithNoIncomingEdges.Last<Node>();
				nodesWithNoIncomingEdges.Remove(node);
				list4.Add(node);
				for (;;)
				{
					Node node2;
					Tuple<Node, Node> tuple;
					TopologicallySortedGraph<Node>.GetNextDestination(node, list3, out node2, out tuple);
					if (node2 == null)
					{
						break;
					}
					list3.Remove(tuple);
					if (TopologicallySortedGraph<Node>.GetSources(node2, list3).Count<Node>() == 0)
					{
						nodesWithNoIncomingEdges.Add(node2);
					}
				}
			}
			if (list3.Count > 0)
			{
				throw new InvalidOperationException("The graph could not be topologically sorted because it contains a cycle.");
			}
			return list4;
		}

		// Token: 0x060181B7 RID: 98743 RVA: 0x0091B224 File Offset: 0x00919424
		private static IList<Node> GetNodesWithNoIncomingEdges(IEnumerable<Node> nodes, IEnumerable<Tuple<Node, Node>> a)
		{
			IList<Node> list = new List<Node>(nodes);
			foreach (Tuple<Node, Node> tuple in a)
			{
				if (list.Contains(tuple.Item2))
				{
					list.Remove(tuple.Item2);
				}
			}
			return list;
		}

		// Token: 0x060181B8 RID: 98744 RVA: 0x0091B288 File Offset: 0x00919488
		private static void GetNextDestination(Node n, IEnumerable<Tuple<Node, Node>> a, out Node m, out Tuple<Node, Node> e)
		{
			foreach (Tuple<Node, Node> tuple in a)
			{
				if (tuple.Item1 == n)
				{
					m = tuple.Item2;
					e = tuple;
					return;
				}
			}
			m = default(Node);
			e = null;
		}

		// Token: 0x060181B9 RID: 98745 RVA: 0x0091B2F8 File Offset: 0x009194F8
		private static IEnumerable<Node> GetSources(Node m, IEnumerable<Tuple<Node, Node>> a)
		{
			IList<Node> list = new List<Node>();
			foreach (Tuple<Node, Node> tuple in a)
			{
				if (tuple.Item2 == m)
				{
					list.Add(tuple.Item1);
				}
			}
			return list;
		}

		// Token: 0x0400F549 RID: 62793
		private IList<Node> nodes;
	}
}
