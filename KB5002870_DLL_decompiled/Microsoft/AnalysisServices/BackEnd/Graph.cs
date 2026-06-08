using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class Graph<TNode, TEdge>
{
	private class Node
	{
		private TNode _data;

		private List<Edge> _inEdges;

		private List<Edge> _outEdges;

		internal TNode NodeData => _data;

		internal List<Edge> InEdges => _inEdges;

		internal List<Edge> OutEdges => _outEdges;

		internal Node(TNode data)
		{
			_data = data;
			_inEdges = new List<Edge>();
			_outEdges = new List<Edge>();
		}
	}

	private class Edge
	{
		private TEdge _data;

		private Node _fromNode;

		private Node _toNode;

		internal Node FromNode => _fromNode;

		internal Node ToNode => _toNode;

		internal TEdge EdgeData => _data;

		internal Edge(Node fromNode, Node toNode, TEdge edgeData)
		{
			_fromNode = fromNode;
			_toNode = toNode;
			_data = edgeData;
		}
	}

	private enum VisitFlag
	{
		NotYetVisit,
		Visiting,
		Visited
	}

	private struct VisitStackFrame
	{
		private Node _node;

		private int _nextEdgePos;

		public Node Node => _node;

		public int NextEdgePos
		{
			get
			{
				return _nextEdgePos;
			}
			set
			{
				_nextEdgePos = value;
			}
		}

		public VisitStackFrame(Node node)
		{
			_node = node;
			_nextEdgePos = 0;
		}
	}

	private sealed class ReachableNodesCollectorVisitor : DfsVisitorBase<TNode, TEdge>
	{
		private List<TNode> _reachableNodes = new List<TNode>();

		public List<TNode> ReachableNodes => _reachableNodes;

		public override VisitResult Visited(TNode node)
		{
			_reachableNodes.Add(node);
			return VisitResult.Continue;
		}
	}

	private sealed class FindPathVisitor : DfsVisitorBase<TNode, TEdge>
	{
		private Stack<TEdge> _path;

		private TNode _start;

		private TNode _end;

		private IEqualityComparer<TNode> _nodeComparer;

		public FindPathVisitor(TNode start, TNode end, IEqualityComparer<TNode> comparer)
		{
			_start = start;
			_end = end;
			_nodeComparer = comparer;
			_path = new Stack<TEdge>();
		}

		public override VisitResult Visit(TNode node)
		{
			if (!_nodeComparer.Equals(node, _end))
			{
				return VisitResult.Continue;
			}
			return VisitResult.Stop;
		}

		public override VisitResult Visited(TNode node)
		{
			if (_path.Count > 0)
			{
				_path.Pop();
			}
			return VisitResult.Continue;
		}

		public override VisitResult Visit(TEdge edge, TNode from, TNode to, DfsEdgeType edgeType)
		{
			if (edgeType == DfsEdgeType.TreeEdge)
			{
				_path.Push(edge);
			}
			return VisitResult.Continue;
		}

		internal TEdge[] GetPath()
		{
			if (_path.Count == 0)
			{
				return null;
			}
			TEdge[] array = new TEdge[_path.Count];
			_path.CopyTo(array, 0);
			return array;
		}
	}

	internal sealed class SpanningTreeEnumerator
	{
		private class EnumSpanningTreeVisitor : DfsVisitorBase<TNode, TEdge>
		{
			private List<TEdge> _treeEdges;

			private List<TEdge> _forwardCrossEdges;

			private List<TEdge> _backEdges;

			private HashSet<TNode> _upstreamNodes;

			internal List<TEdge> TreeEdges => _treeEdges;

			internal List<TEdge> ForwardCrossEdges => _forwardCrossEdges;

			internal List<TEdge> BackEdges => _backEdges;

			internal EnumSpanningTreeVisitor(Graph<TNode, TEdge> g, Node[] leafNodes)
			{
				_treeEdges = new List<TEdge>();
				_forwardCrossEdges = new List<TEdge>();
				_backEdges = new List<TEdge>();
				_upstreamNodes = new HashSet<TNode>(g.NodeComparer);
				foreach (Node node in leafNodes)
				{
					TNode[] nodesThatCanReachThis = g.GetNodesThatCanReachThis(node.NodeData);
					_upstreamNodes.UnionWith(nodesThatCanReachThis);
				}
			}

			public override VisitResult Visit(TEdge edge, TNode from, TNode to, DfsEdgeType edgeType)
			{
				if (_upstreamNodes.Contains(from) && _upstreamNodes.Contains(to))
				{
					switch (edgeType)
					{
					case DfsEdgeType.TreeEdge:
						_treeEdges.Add(edge);
						break;
					case DfsEdgeType.ForwardOrCrossEdge:
						_forwardCrossEdges.Add(edge);
						break;
					case DfsEdgeType.BackwardEdge:
						_backEdges.Add(edge);
						break;
					}
					return VisitResult.Continue;
				}
				return VisitResult.ShortCut;
			}
		}

		private Graph<TNode, TEdge> _graph;

		private Node _rootNode;

		private Node[] _leafNodes;

		internal SpanningTreeEnumerator(Graph<TNode, TEdge> g, TNode root, IEnumerable<TNode> leaves)
		{
			_graph = g;
			_rootNode = _graph.GetNode(root);
			if (_rootNode == null)
			{
				return;
			}
			if (leaves == null)
			{
				throw new ArgumentNullException("leaves");
			}
			List<Node> list = new List<Node>();
			foreach (TNode leaf in leaves)
			{
				Node node = _graph.GetNode(leaf);
				if (node != _rootNode && node != null)
				{
					TNode[] nodesThatCanReachThis = g.GetNodesThatCanReachThis(node.NodeData);
					if (nodesThatCanReachThis != null && Array.IndexOf(nodesThatCanReachThis, root) >= 0 && !list.Contains(node))
					{
						list.Add(node);
					}
				}
			}
			_leafNodes = list.ToArray();
		}

		internal IEnumerable<TEdge[]> EnumSpanningTrees()
		{
			if (_rootNode == null || _leafNodes == null || _leafNodes.Length == 0)
			{
				yield break;
			}
			EnumSpanningTreeVisitor visitor = new EnumSpanningTreeVisitor(_graph, _leafNodes);
			_graph.DepthFirstSearch(_rootNode.NodeData, useOutEdge: true, visitor);
			List<Edge> backEdges = new List<Edge>();
			foreach (TEdge backEdge2 in visitor.BackEdges)
			{
				Edge edge = _graph.GetEdge(backEdge2);
				if (edge != null && _rootNode != edge.ToNode)
				{
					backEdges.Add(edge);
				}
			}
			Dictionary<Node, List<Edge>> edgeParts = new Dictionary<Node, List<Edge>>();
			PartitionEdgesByToNode(edgeParts, visitor.TreeEdges);
			PartitionEdgesByToNode(edgeParts, visitor.ForwardCrossEdges);
			List<List<Edge>> partitions = new List<List<Edge>>();
			partitions.AddRange(edgeParts.Values);
			int numPartitions = partitions.Count;
			if (numPartitions == 0)
			{
				yield break;
			}
			int[] lengths = new int[numPartitions];
			for (int i = 0; i < numPartitions; i++)
			{
				lengths[i] = partitions[i].Count;
			}
			Edge[] edges = new Edge[numPartitions];
			bool[] used = new bool[numPartitions];
			bool[] backEdgeTreeUsed = new bool[numPartitions];
			foreach (int[] indices in Util.CrossProductEnum(lengths))
			{
				for (int j = 0; j < numPartitions; j++)
				{
					edges[j] = partitions[j][indices[j]];
					used[j] = false;
				}
				Dictionary<Node, int> parentLookup = new Dictionary<Node, int>();
				for (int k = 0; k < numPartitions; k++)
				{
					Edge edge2 = edges[k];
					parentLookup.Add(edge2.ToNode, k);
				}
				MarkTreeEdges(edges, parentLookup, used);
				if (!CheckDuplicate(used, indices))
				{
					yield return BuildTree(edges, used);
				}
				for (int l = 0; l < backEdges.Count; l++)
				{
					Edge backEdge = backEdges[l];
					int backEdgeIndex = parentLookup[backEdge.ToNode];
					if (!used[backEdgeIndex] || indices[backEdgeIndex] > 0)
					{
						continue;
					}
					Node n = backEdge.FromNode;
					while (n != backEdge.ToNode && n != _rootNode)
					{
						int num = parentLookup[n];
						n = edges[num].FromNode;
					}
					if (n != backEdge.ToNode)
					{
						Edge temp = edges[backEdgeIndex];
						edges[backEdgeIndex] = backEdge;
						MarkTreeEdges(edges, parentLookup, backEdgeTreeUsed);
						if (!CheckDuplicate(backEdgeTreeUsed, indices))
						{
							yield return BuildTree(edges, backEdgeTreeUsed);
						}
						edges[backEdgeIndex] = temp;
					}
				}
			}
		}

		private void MarkTreeEdges(Edge[] edges, Dictionary<Node, int> parentLookup, bool[] used)
		{
			for (int i = 0; i < used.Length; i++)
			{
				used[i] = false;
			}
			for (int j = 0; j < _leafNodes.Length; j++)
			{
				Node node = _leafNodes[j];
				while (node != _rootNode)
				{
					int num = parentLookup[node];
					if (used[num])
					{
						break;
					}
					used[num] = true;
					node = edges[num].FromNode;
				}
			}
		}

		private void PartitionEdgesByToNode(Dictionary<Node, List<Edge>> edgeParts, IEnumerable<TEdge> edges)
		{
			foreach (TEdge edge2 in edges)
			{
				Edge edge = _graph.GetEdge(edge2);
				if (edge != null)
				{
					Node toNode = edge.ToNode;
					if (edgeParts.TryGetValue(toNode, out var value))
					{
						value.Add(edge);
						continue;
					}
					value = new List<Edge>();
					value.Add(edge);
					edgeParts.Add(toNode, value);
				}
			}
		}

		private static bool CheckDuplicate(bool[] used, int[] indices)
		{
			int num = used.Length;
			for (int i = 0; i < num; i++)
			{
				if (!used[i] && indices[i] > 0)
				{
					return true;
				}
			}
			return false;
		}

		private static TEdge[] BuildTree(Edge[] edges, bool[] used)
		{
			List<TEdge> list = new List<TEdge>();
			for (int i = 0; i < edges.Length; i++)
			{
				if (used[i])
				{
					list.Add(edges[i].EdgeData);
				}
			}
			return list.ToArray();
		}
	}

	private Dictionary<TNode, Node> _nodeMap;

	private Dictionary<TEdge, Edge> _edgeMap;

	private IEqualityComparer<TNode> _nodeComparer;

	internal IEqualityComparer<TNode> NodeComparer => _nodeComparer;

	internal IEnumerable<TNode> Nodes => _nodeMap.Keys;

	internal IEnumerable<TEdge> Edges => _edgeMap.Keys;

	internal Graph()
		: this((IEqualityComparer<TNode>)EqualityComparer<TNode>.Default, (IEqualityComparer<TEdge>)EqualityComparer<TEdge>.Default)
	{
	}

	internal Graph(IEqualityComparer<TNode> nodeComparer, IEqualityComparer<TEdge> edgeComparer)
	{
		if (nodeComparer == null)
		{
			throw new ArgumentNullException("nodeComparer");
		}
		if (edgeComparer == null)
		{
			throw new ArgumentNullException("edgeComparer");
		}
		_nodeComparer = nodeComparer;
		_nodeMap = new Dictionary<TNode, Node>(nodeComparer);
		_edgeMap = new Dictionary<TEdge, Edge>(edgeComparer);
	}

	internal bool AddNode(TNode node)
	{
		if (!_nodeMap.ContainsKey(node))
		{
			Node value = new Node(node);
			_nodeMap.Add(node, value);
			return true;
		}
		return false;
	}

	internal bool ContainsNode(TNode node)
	{
		return _nodeMap.ContainsKey(node);
	}

	internal bool AddEdge(TNode fromNode, TNode toNode, TEdge edge)
	{
		if (!_edgeMap.ContainsKey(edge))
		{
			Node node = _nodeMap[fromNode];
			Node node2 = _nodeMap[toNode];
			Edge edge2 = new Edge(node, node2, edge);
			_edgeMap.Add(edge, edge2);
			node.OutEdges.Add(edge2);
			node2.InEdges.Add(edge2);
			return true;
		}
		return false;
	}

	internal void AddEdgeSafe(TNode fromNode, TNode toNode, TEdge edge)
	{
		AddNode(fromNode);
		AddNode(toNode);
		AddEdge(fromNode, toNode, edge);
	}

	internal IEnumerable<TEdge> GetOutEdges(TNode node)
	{
		Node n = _nodeMap[node];
		foreach (Edge e in n.OutEdges)
		{
			yield return e.EdgeData;
		}
	}

	internal IEnumerable<TEdge> GetInEdges(TNode node)
	{
		Node n = _nodeMap[node];
		foreach (Edge e in n.InEdges)
		{
			yield return e.EdgeData;
		}
	}

	private Node GetNode(TNode n)
	{
		if (_nodeMap.TryGetValue(n, out var value))
		{
			return value;
		}
		return null;
	}

	private Edge GetEdge(TEdge e)
	{
		if (_edgeMap.TryGetValue(e, out var value))
		{
			return value;
		}
		return null;
	}

	internal void DepthFirstSearch(TNode start, bool useOutEdge, IDfsVisitor<TNode, TEdge> visitor)
	{
		if (visitor == null)
		{
			throw new ArgumentNullException("visitor");
		}
		Node node = GetNode(start);
		if (node == null)
		{
			throw new ArgumentOutOfRangeException("start");
		}
		if (visitor.Visit(start) != VisitResult.Continue)
		{
			return;
		}
		Dictionary<Node, VisitFlag> dictionary = new Dictionary<Node, VisitFlag>();
		Stack<VisitStackFrame> stack = new Stack<VisitStackFrame>();
		VisitStackFrame item = new VisitStackFrame(node);
		stack.Push(item);
		dictionary.Add(node, VisitFlag.Visiting);
		while (stack.Count > 0)
		{
			VisitStackFrame visitStackFrame = stack.Pop();
			Node node2 = visitStackFrame.Node;
			int i = visitStackFrame.NextEdgePos;
			List<Edge> list;
			for (list = (useOutEdge ? node2.OutEdges : node2.InEdges); i < list.Count; i++)
			{
				Edge edge = list[i];
				Node node3 = (useOutEdge ? edge.ToNode : edge.FromNode);
				if (!dictionary.TryGetValue(node3, out var value))
				{
					value = VisitFlag.NotYetVisit;
				}
				DfsEdgeType edgeType = DfsEdgeType.TreeEdge;
				switch (value)
				{
				case VisitFlag.Visiting:
					edgeType = DfsEdgeType.BackwardEdge;
					break;
				case VisitFlag.Visited:
					edgeType = DfsEdgeType.ForwardOrCrossEdge;
					break;
				}
				switch (visitor.Visit(edge.EdgeData, edge.FromNode.NodeData, edge.ToNode.NodeData, edgeType))
				{
				case VisitResult.Stop:
					return;
				default:
				{
					if (value != VisitFlag.NotYetVisit)
					{
						continue;
					}
					VisitStackFrame item2 = new VisitStackFrame(node2);
					item2.NextEdgePos = i + 1;
					stack.Push(item2);
					VisitResult visitResult = visitor.Visit(node3.NodeData);
					dictionary.Add(node3, VisitFlag.Visiting);
					switch (visitResult)
					{
					case VisitResult.Stop:
						return;
					case VisitResult.ShortCut:
						dictionary[node3] = VisitFlag.Visited;
						continue;
					}
					break;
				}
				case VisitResult.ShortCut:
					continue;
				}
				VisitStackFrame item3 = new VisitStackFrame(node3);
				stack.Push(item3);
				break;
			}
			if (i >= list.Count)
			{
				if (visitor.Visited(node2.NodeData) == VisitResult.Stop)
				{
					break;
				}
				dictionary[node2] = VisitFlag.Visited;
			}
		}
	}

	internal TNode[] GetNodesThisCanReach(TNode thisNode)
	{
		Node node = _nodeMap[thisNode];
		if (node.OutEdges.Count == 0)
		{
			return new TNode[1] { thisNode };
		}
		ReachableNodesCollectorVisitor reachableNodesCollectorVisitor = new ReachableNodesCollectorVisitor();
		DepthFirstSearch(thisNode, useOutEdge: true, reachableNodesCollectorVisitor);
		return reachableNodesCollectorVisitor.ReachableNodes.ToArray();
	}

	internal TNode[] GetNodesThatCanReachThis(TNode thisNode)
	{
		Node node = _nodeMap[thisNode];
		if (node.InEdges.Count == 0)
		{
			return new TNode[1] { thisNode };
		}
		ReachableNodesCollectorVisitor reachableNodesCollectorVisitor = new ReachableNodesCollectorVisitor();
		DepthFirstSearch(thisNode, useOutEdge: false, reachableNodesCollectorVisitor);
		return reachableNodesCollectorVisitor.ReachableNodes.ToArray();
	}

	internal TEdge[] FindPath(TNode startNode, TNode endNode)
	{
		FindPathVisitor findPathVisitor = new FindPathVisitor(startNode, endNode, NodeComparer);
		DepthFirstSearch(startNode, useOutEdge: true, findPathVisitor);
		return findPathVisitor.GetPath();
	}

	internal IEnumerable<TEdge[]> EnumSpanningTrees(TNode root, TNode[] leaves)
	{
		SpanningTreeEnumerator spanningTreeEnumerator = new SpanningTreeEnumerator(this, root, leaves);
		return spanningTreeEnumerator.EnumSpanningTrees();
	}
}
