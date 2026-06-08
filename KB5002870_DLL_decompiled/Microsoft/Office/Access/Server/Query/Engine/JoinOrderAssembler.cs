using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal sealed class JoinOrderAssembler
{
	private sealed class JoinEdge
	{
		private QueryObjectJoin m_join;

		private JoinNode m_origin;

		private JoinNode m_destination;

		internal JoinNode Origin => m_origin;

		internal JoinNode Destination => m_destination;

		internal QueryObjectJoin Join => m_join;

		internal JoinEdge(QueryObjectJoin join, JoinNode origin, JoinNode destination)
		{
			m_join = join;
			m_origin = origin;
			m_destination = destination;
		}
	}

	private sealed class JoinNode
	{
		private LinkedList<JoinEdge> m_edges = new LinkedList<JoinEdge>();

		internal LinkedList<JoinEdge> Edges => m_edges;
	}

	private sealed class JoinGraph
	{
		private QueryObjectJoins m_joins;

		private Dictionary<string, JoinNode> m_nodes = new Dictionary<string, JoinNode>(StringComparer.OrdinalIgnoreCase);

		internal JoinGraph(QueryObjectJoins joins)
		{
			m_joins = joins;
		}

		internal JoinOrder FindValidOrder()
		{
			foreach (JoinNode value in m_nodes.Values)
			{
				JoinOrder joinOrder = new JoinOrder();
				BuildJoinOrder(joinOrder, value);
				if (joinOrder.Count == m_joins.Count)
				{
					return joinOrder;
				}
			}
			ULS.SendTraceTag(1681274991u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "Failing query compilation because joins have ambiguous outer joins, circular references, or do not connect.");
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinUsage);
		}

		internal JoinOrder BuildJoinOrder(JoinOrder joinOrder, JoinNode node)
		{
			foreach (JoinEdge edge in node.Edges)
			{
				if (!joinOrder.Contains(edge.Join))
				{
					if (joinOrder.Count > 0 && joinOrder.ContainsSource(edge.Join.Left) && joinOrder.ContainsSource(edge.Join.Right))
					{
						ULS.SendTraceTag(1681422948u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "JoinOrderAssembler.BuildJoinOrder: Rejecting query because a circular reference was detected.");
						throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinUsage);
					}
					joinOrder.Add(edge.Join);
					BuildJoinOrder(joinOrder, edge.Destination);
				}
			}
			return joinOrder;
		}

		internal void BuildGraph()
		{
			foreach (QueryObjectJoin join in m_joins)
			{
				JoinNode joinNode = EnsureJoinNode(join.Left);
				JoinNode joinNode2 = EnsureJoinNode(join.Right);
				bool flag = false;
				bool flag2 = false;
				switch (join.Type)
				{
				case QueryObjectJoinType.Inner:
					flag = true;
					flag2 = true;
					break;
				case QueryObjectJoinType.LeftOuter:
					flag = true;
					break;
				case QueryObjectJoinType.RightOuter:
					flag2 = true;
					break;
				}
				if (flag)
				{
					joinNode.Edges.AddLast(new JoinEdge(join, joinNode, joinNode2));
				}
				if (flag2)
				{
					joinNode2.Edges.AddLast(new JoinEdge(join, joinNode2, joinNode));
				}
			}
		}

		private JoinNode EnsureJoinNode(QueryObjectSource source)
		{
			if (!m_nodes.TryGetValue(source.Alias, out var value))
			{
				value = new JoinNode();
				m_nodes.Add(source.Alias, value);
			}
			return value;
		}
	}

	internal static JoinOrder FindJoinOrder(QueryObject queryObject)
	{
		JoinGraph joinGraph = new JoinGraph(queryObject.Joins);
		joinGraph.BuildGraph();
		return joinGraph.FindValidOrder();
	}
}
