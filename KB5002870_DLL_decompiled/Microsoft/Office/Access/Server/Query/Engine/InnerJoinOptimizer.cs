using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal class InnerJoinOptimizer
{
	private enum JoinQuality
	{
		Other,
		None
	}

	private class JoinGraphPathNode
	{
		public JoinGraphPathNode Next { get; set; }

		public JoinGraphNode Node { get; set; }

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			AppendString(stringBuilder);
			return stringBuilder.ToString();
		}

		private void AppendString(StringBuilder sb)
		{
			sb.Append(Node.ToString());
			if (Next != null)
			{
				sb.Append("-->");
				Next.AppendString(sb);
			}
		}
	}

	private class JoinGraphNode
	{
		private const int DefaultRowCount = 1000;

		private int m_id;

		private List<JoinGraphEdge> m_edges;

		private BaseOperator m_source;

		private RestrictionQuality m_restrictionQuality;

		public int ID => m_id;

		public BaseOperator Source => m_source;

		public RestrictionQuality RestrictionQuality => m_restrictionQuality;

		public ICollection<JoinGraphEdge> Edges => m_edges;

		public virtual int EstimatedRowCount => 1000;

		public JoinGraphNode(BaseOperator source, int id)
		{
			m_id = id;
			m_edges = new List<JoinGraphEdge>(1);
			m_source = source;
			m_restrictionQuality = source.GetRestrictionQuality();
		}

		protected JoinGraphNode()
		{
			m_id = -1;
			m_edges = new List<JoinGraphEdge>(0);
			m_restrictionQuality = RestrictionQuality.Unrestricted;
		}

		public void SortEdges()
		{
			m_edges.Sort(new JoinGraphEdgeComparer());
		}

		public override string ToString()
		{
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			foreach (string providedSourceName in m_source.ProvidedSourceNames)
			{
				if (!flag)
				{
					stringBuilder.Append(";");
				}
				stringBuilder.Append(providedSourceName);
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}

	private class HeadJoinGraphNode : JoinGraphNode
	{
		public override int EstimatedRowCount => 0;
	}

	private class JoinGraphEdge
	{
		private JoinGraphNode m_destination;

		private JoinQuality m_joinQuality;

		private JoinDescription m_joinDescription;

		public JoinQuality JoinQuality => m_joinQuality;

		public JoinGraphNode Destination => m_destination;

		public JoinDescription JoinDescription => m_joinDescription;

		public JoinGraphEdge(JoinDescription joinDescription, JoinGraphNode destination)
		{
			m_joinDescription = joinDescription;
			m_destination = destination;
			InitJoinQuality();
		}

		public override string ToString()
		{
			return "--> " + m_destination.ToString();
		}

		private void InitJoinQuality()
		{
			string rightSourceKey = m_joinDescription.RightSourceKey;
			if (rightSourceKey == null)
			{
				m_joinQuality = JoinQuality.None;
			}
			else
			{
				m_joinQuality = JoinQuality.Other;
			}
		}
	}

	private class JoinGraphNodeComparer : IComparer<JoinGraphNode>
	{
		public int Compare(JoinGraphNode x, JoinGraphNode y)
		{
			int num = x.RestrictionQuality - y.RestrictionQuality;
			if (num == 0)
			{
				num = Comparer<int>.Default.Compare(x.ID, y.ID);
			}
			return num;
		}
	}

	private class JoinGraphEdgeComparer : JoinGraphNodeComparer, IComparer<JoinGraphEdge>
	{
		public int Compare(JoinGraphEdge x, JoinGraphEdge y)
		{
			return Compare(x.Destination, y.Destination);
		}
	}

	private class JoinDescription
	{
		public BaseOperator LeftSource { get; private set; }

		public BaseOperator RightSource { get; private set; }

		public string LeftSourceKey { get; private set; }

		public string RightSourceKey { get; private set; }

		public bool Reversed { get; private set; }

		public JoinDescription(BaseOperator leftSource, string leftSourceKey, BaseOperator rightSource, string rightSourceKey, bool reversedOutputOrder)
		{
			LeftSource = leftSource;
			LeftSourceKey = leftSourceKey;
			RightSource = rightSource;
			RightSourceKey = rightSourceKey;
			Reversed = reversedOutputOrder;
		}

		public JoinDescription Reverse()
		{
			return new JoinDescription(RightSource, RightSourceKey, LeftSource, LeftSourceKey, !Reversed);
		}
	}

	private abstract class JoinTreeBaseNode
	{
		public abstract IEnumerable<JoinGraphNode> ContainedNodes { get; }
	}

	private class JoinTreeNonLeaf : JoinTreeBaseNode
	{
		public JoinDescription JoinDescription { get; set; }

		public JoinTreeBaseNode First { get; set; }

		public JoinTreeBaseNode Second { get; set; }

		public override IEnumerable<JoinGraphNode> ContainedNodes => First.ContainedNodes.Concat(Second.ContainedNodes);

		public JoinTreeNonLeaf(JoinTreeBaseNode left, JoinTreeBaseNode right, JoinDescription joinDescription)
		{
			First = left;
			Second = right;
			JoinDescription = joinDescription;
		}

		public override string ToString()
		{
			return "(" + First.ToString() + "," + Second.ToString() + ")";
		}
	}

	private class JoinTreeLeaf : JoinTreeBaseNode
	{
		public JoinGraphNode Node { get; set; }

		public override IEnumerable<JoinGraphNode> ContainedNodes
		{
			get
			{
				yield return Node;
			}
		}

		public JoinTreeLeaf(JoinGraphNode node)
		{
			Node = node;
		}

		public override string ToString()
		{
			return Node.ToString();
		}
	}

	private const double DefaultEdgeScalingFactor = 1.0;

	private List<BaseOperator> m_sources = new List<BaseOperator>();

	private List<JoinDescription> m_joins = new List<JoinDescription>();

	public IEnumerable<BaseOperator> Sources => m_sources;

	public InnerJoinOptimizer(BaseOperator topJoinOperator)
	{
		BuildFromJoinTree(topJoinOperator);
	}

	public BaseOperator GetOptimizedOperatorTree()
	{
		IEnumerable<JoinGraphNode> joinGraphNodes = ConstructJoinGraph();
		IEnumerable<JoinGraphNode> optimalFetchOrder = ComputeFetchOrder(joinGraphNodes);
		JoinTreeBaseNode treeNode = BuildOptimizedJoinTreeFromFetchOrder(optimalFetchOrder);
		return BuildJoinOperatorTreeFromJoinTree(treeNode);
	}

	private static JoinDescription BuildJoinDescription(InnerJoinOperator joinOperator, IDictionary<string, BaseOperator> sourceLookup)
	{
		return new JoinDescription(sourceLookup[ExtractSourceName(joinOperator.FirstSourceKey)], joinOperator.FirstSourceKey, sourceLookup[ExtractSourceName(joinOperator.SecondSourceKey)], joinOperator.SecondSourceKey, joinOperator.WriteSecondSourceFirst);
	}

	private static string ExtractSourceName(string qualifiedFieldName)
	{
		if (!QueryUtilities.ParseField(qualifiedFieldName, out var sourceName, out var _))
		{
			throw new InvalidOperationException();
		}
		return sourceName;
	}

	private static void AddJoinEdge(IDictionary<BaseOperator, JoinGraphNode> nodes, JoinDescription joinDescription, ref int nextJoinNodeId)
	{
		BaseOperator leftSource = joinDescription.LeftSource;
		if (!nodes.TryGetValue(leftSource, out var value))
		{
			value = new JoinGraphNode(leftSource, nextJoinNodeId++);
			nodes.Add(leftSource, value);
		}
		BaseOperator rightSource = joinDescription.RightSource;
		if (!nodes.TryGetValue(rightSource, out var value2))
		{
			value2 = new JoinGraphNode(rightSource, nextJoinNodeId++);
			nodes.Add(rightSource, value2);
		}
		value.Edges.Add(new JoinGraphEdge(joinDescription, value2));
		value2.Edges.Add(new JoinGraphEdge(joinDescription.Reverse(), value));
	}

	private static BaseOperator BuildJoinOperatorFromJoinDescription(BaseOperator firstFetchSource, BaseOperator secondFetchSource, JoinDescription joinDescription)
	{
		string leftSourceKey = joinDescription.LeftSourceKey;
		string rightSourceKey = joinDescription.RightSourceKey;
		return new InnerJoinOperator(firstFetchSource, leftSourceKey, secondFetchSource, rightSourceKey, joinDescription.Reversed);
	}

	private static double GetNodeScalingFactor(JoinGraphNode node)
	{
		double num = Math.Max(1.0, node.EstimatedRowCount);
		return node.RestrictionQuality switch
		{
			RestrictionQuality.UniqueRestriction => 1.0 / num, 
			RestrictionQuality.GeneralRestriction => 1.0 / Math.Sqrt(num), 
			RestrictionQuality.Unrestricted => 1.0, 
			_ => throw new InvalidOperationException(), 
		};
	}

	private static double GetEdgeScalingFactor(double lastNodeScalingFactor, JoinGraphEdge edge)
	{
		return edge.JoinQuality switch
		{
			JoinQuality.Other => Math.Sqrt(lastNodeScalingFactor), 
			JoinQuality.None => 1.0, 
			_ => throw new InvalidOperationException(), 
		};
	}

	private static JoinTreeBaseNode BuildOptimizedJoinTreeFromFetchOrder(IEnumerable<JoinGraphNode> optimalFetchOrder)
	{
		LinkedList<JoinTreeBaseNode> linkedList = new LinkedList<JoinTreeBaseNode>();
		foreach (JoinGraphNode item in optimalFetchOrder.Reverse())
		{
			JoinTreeBaseNode joinTreeBaseNode = new JoinTreeLeaf(item);
			foreach (JoinGraphEdge edge in item.Edges)
			{
				for (LinkedListNode<JoinTreeBaseNode> linkedListNode = linkedList.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
				{
					JoinTreeBaseNode joinTreeBaseNode2 = null;
					foreach (JoinGraphNode containedNode in linkedListNode.Value.ContainedNodes)
					{
						if (containedNode == edge.Destination)
						{
							joinTreeBaseNode2 = linkedListNode.Value;
							break;
						}
					}
					if (joinTreeBaseNode2 != null)
					{
						joinTreeBaseNode = new JoinTreeNonLeaf(joinTreeBaseNode, joinTreeBaseNode2, edge.JoinDescription);
						linkedList.Remove(linkedListNode);
						break;
					}
				}
			}
			linkedList.AddFirst(joinTreeBaseNode);
		}
		if (linkedList.Count != 1)
		{
			ULS.ShipAssertTag(1681274985u, ULSCat.msoulscat_ACCSRV14_Query, false, "InnerJoinOptimizer: Inner joins did not coalesce to a single tree as expected. Resulting join tree count: {0}", linkedList.Count);
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
		}
		JoinTreeBaseNode value = linkedList.First.Value;
		ULS.SendTraceTag(1681274986u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "InnerJoinOptimizer: Determined optimal join tree: {0}", value);
		return value;
	}

	private void BuildFromJoinTree(BaseOperator childOperator)
	{
		BuildFromJoinTreeCore(childOperator, new Dictionary<string, BaseOperator>());
	}

	private void BuildFromJoinTreeCore(BaseOperator childOperator, IDictionary<string, BaseOperator> sourceLookup)
	{
		if (childOperator is InnerJoinOperator innerJoinOperator)
		{
			BuildFromJoinTreeCore(innerJoinOperator.FirstSource, sourceLookup);
			BuildFromJoinTreeCore(innerJoinOperator.SecondSource, sourceLookup);
			m_joins.Add(BuildJoinDescription(innerJoinOperator, sourceLookup));
			return;
		}
		m_sources.Add(childOperator);
		foreach (string providedSourceName in childOperator.ProvidedSourceNames)
		{
			sourceLookup.Add(providedSourceName, childOperator);
		}
	}

	private IEnumerable<JoinGraphNode> ConstructJoinGraph()
	{
		IDictionary<BaseOperator, JoinGraphNode> dictionary = new Dictionary<BaseOperator, JoinGraphNode>(m_sources.Count);
		int nextJoinNodeId = 0;
		foreach (JoinDescription join in m_joins)
		{
			AddJoinEdge(dictionary, join, ref nextJoinNodeId);
		}
		foreach (JoinGraphNode value in dictionary.Values)
		{
			value.SortEdges();
		}
		return dictionary.Values.OrderBy((JoinGraphNode node) => node, new JoinGraphNodeComparer());
	}

	private IEnumerable<JoinGraphNode> ComputeFetchOrder(IEnumerable<JoinGraphNode> joinGraphNodes)
	{
		Queue<JoinGraphNode> followList = new Queue<JoinGraphNode>();
		foreach (JoinGraphNode joinGraphNode in joinGraphNodes)
		{
			followList.Enqueue(joinGraphNode);
		}
		JoinGraphNode headNode = new HeadJoinGraphNode();
		FindCheapestFetchOrder(headNode, 1.0, followList, out var cheapestPath);
		ULS.SendTraceTag(1681274988u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "InnerJoinOptimizer: Determined optimal fetch order: {0}", cheapestPath.Next);
		for (JoinGraphPathNode pathNode = cheapestPath.Next; pathNode != null; pathNode = pathNode.Next)
		{
			yield return pathNode.Node;
		}
	}

	private double FindCheapestFetchOrder(JoinGraphNode currentNode, double edgeScalingFactor, Queue<JoinGraphNode> followList, out JoinGraphPathNode cheapestPath)
	{
		double nodeScalingFactor = GetNodeScalingFactor(currentNode);
		double num = (double)currentNode.EstimatedRowCount * nodeScalingFactor * edgeScalingFactor;
		TestableEnumerator<JoinGraphEdge> testableEnumerator = new TestableEnumerator<JoinGraphEdge>(currentNode.Edges.GetEnumerator());
		IComparer<JoinGraphNode> comparer = new JoinGraphNodeComparer();
		testableEnumerator.MoveNext();
		cheapestPath = new JoinGraphPathNode();
		cheapestPath.Node = currentNode;
		cheapestPath.Next = null;
		double num2 = 0.0;
		if (followList.Count > 0)
		{
			JoinGraphPathNode next = null;
			double num3 = double.PositiveInfinity;
			JoinGraphNode joinGraphNode = followList.Peek();
			do
			{
				double edgeScalingFactor2 = 1.0;
				JoinGraphNode joinGraphNode2 = followList.Dequeue();
				while (!testableEnumerator.IsFinished)
				{
					JoinGraphEdge current = testableEnumerator.Current;
					int num4 = comparer.Compare(joinGraphNode2, current.Destination);
					if (num4 < 0)
					{
						break;
					}
					if (num4 == 0)
					{
						edgeScalingFactor2 = GetEdgeScalingFactor(nodeScalingFactor, current);
						testableEnumerator.MoveNext();
						break;
					}
					testableEnumerator.MoveNext();
				}
				JoinGraphPathNode cheapestPath2;
				double num5 = FindCheapestFetchOrder(joinGraphNode2, edgeScalingFactor2, followList, out cheapestPath2);
				if (num5 < num3)
				{
					num3 = num5;
					next = cheapestPath2;
				}
				followList.Enqueue(joinGraphNode2);
			}
			while (followList.Peek() != joinGraphNode);
			cheapestPath.Next = next;
			num2 = num3;
		}
		return num + num2;
	}

	private BaseOperator BuildJoinOperatorTreeFromJoinTree(JoinTreeBaseNode treeNode)
	{
		if (treeNode is JoinTreeLeaf joinTreeLeaf)
		{
			return joinTreeLeaf.Node.Source;
		}
		JoinTreeNonLeaf joinTreeNonLeaf = (JoinTreeNonLeaf)treeNode;
		BaseOperator firstFetchSource = BuildJoinOperatorTreeFromJoinTree(joinTreeNonLeaf.First);
		BaseOperator secondFetchSource = BuildJoinOperatorTreeFromJoinTree(joinTreeNonLeaf.Second);
		return BuildJoinOperatorFromJoinDescription(firstFetchSource, secondFetchSource, joinTreeNonLeaf.JoinDescription);
	}
}
