using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Cobalt.Base.Graphing;

public abstract class Graph
{
	public abstract IEnumerable<GraphNode> GenericRoots { get; }

	public GraphIterator<GraphNode> GetGenericIterator(bool iterateAllPaths = false)
	{
		return new GraphIterator<GraphNode>((GraphNode node) => node.GenericChildren, null, GenericRoots.Select((GraphNode root) => root), iterateAllPaths);
	}

	public GraphIterator<GraphNode> GetGenereicIterator(GraphNode root, bool iterateAllPaths = false)
	{
		return new GraphIterator<GraphNode>((GraphNode node) => node.GenericChildren, null, root, iterateAllPaths);
	}

	public DepthFirstTraverser<GraphNode> GetGenericDepthFirstTraverser()
	{
		return new DepthFirstTraverser<GraphNode>(GetGenericIterator());
	}
}
public abstract class Graph<TNode, TDerivedGraph> : Graph, IEquatable<Graph<TNode, TDerivedGraph>> where TNode : GraphNode<TNode, TDerivedGraph> where TDerivedGraph : Graph<TNode, TDerivedGraph>
{
	private class EqualityComparer : EqualityComparer<GraphNode<TNode, TDerivedGraph>>
	{
		public override bool Equals(GraphNode<TNode, TDerivedGraph> x, GraphNode<TNode, TDerivedGraph> y)
		{
			return x.TopologyEquals(y);
		}

		public override int GetHashCode(GraphNode<TNode, TDerivedGraph> obj)
		{
			throw new NotImplementedException();
		}
	}

	public class AutoLoadSuspender : IDisposable
	{
		private Graph<TNode, TDerivedGraph> _graph;

		public AutoLoadSuspender(Graph<TNode, TDerivedGraph> graph)
		{
			_graph = graph;
			graph?.SuspendAutoLoad();
		}

		public void Dispose()
		{
			if (_graph != null)
			{
				_graph.ResumeAutoLoad();
				_graph = null;
			}
		}
	}

	private readonly Error _schemaError;

	private int _suspendAutoLoadCount;

	public abstract IEnumerable<TNode> Roots { get; }

	public Error SchemaError => _schemaError;

	public override IEnumerable<GraphNode> GenericRoots => Roots.Cast<GraphNode>();

	public bool IsAutoLoadSuspended => _suspendAutoLoadCount > 0;

	protected Graph()
	{
	}

	protected Graph(Error schemaError)
	{
		_schemaError = schemaError;
	}

	public GraphIterator<TNode> GetIterator(bool iterateAllPaths = false, bool includeFirstCycleNode = false)
	{
		return new GraphIterator<TNode>((TNode node) => node.Children, delegate(TNode parent, TNode child)
		{
			parent.ChildList.Remove(child);
		}, Roots.Select((TNode root) => root), iterateAllPaths, includeFirstCycleNode);
	}

	public GraphIterator<TNode> GetIterator(TNode root, bool iterateAllPaths = false, bool includeFirstCycleNode = false)
	{
		return new GraphIterator<TNode>((TNode node) => node.Children, delegate(TNode parent, TNode child)
		{
			parent.ChildList.Remove(child);
		}, root, iterateAllPaths, includeFirstCycleNode);
	}

	public DepthFirstTraverser<TNode> GetDepthFirstTraverser()
	{
		return new DepthFirstTraverser<TNode>(GetIterator());
	}

	public virtual void OnBeforeRootConnected(TNode node)
	{
	}

	public virtual void OnAfterRootConnected(TNode node)
	{
	}

	public virtual void OnBeforeRootDisconnected(TNode node)
	{
	}

	public virtual void OnAfterRootDisconnected(TNode node)
	{
	}

	public virtual void OnBeforeSubgraphConnected(GraphNode<TNode, TDerivedGraph>.NodeParent nodeParent, TNode node)
	{
	}

	public virtual void OnAfterSubgraphConnected(GraphNode<TNode, TDerivedGraph>.NodeParent nodeParent, TNode node)
	{
	}

	public virtual void OnBeforeSubgraphDisconnected(GraphNode<TNode, TDerivedGraph>.NodeParent nodeParent, TNode node)
	{
	}

	public virtual void OnAfterSubgraphDisconnected(GraphNode<TNode, TDerivedGraph>.NodeParent nodeParent, TNode node)
	{
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		return Equals((Graph<TNode, TDerivedGraph>)right);
	}

	public bool Equals(Graph<TNode, TDerivedGraph> other)
	{
		if (other == null)
		{
			return false;
		}
		if (GetType() != other.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return Roots.SequenceEqual(other.Roots, new EqualityComparer());
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public IList<TNode> TopologicalSort()
	{
		List<TNode> list = new List<TNode>();
		Queue<TNode> queue = new Queue<TNode>(Roots);
		while (queue.Count > 0)
		{
			TNode item = queue.Dequeue();
			list.Add(item);
			foreach (TNode item2 in new List<TNode>(item.Children))
			{
				TNode current = item2;
				TNode node = current;
				item.DisconnectChild(node);
				if (current.Parents.Count == 0)
				{
					queue.Enqueue(current);
				}
			}
		}
		return list;
	}

	public void SuspendAutoLoad()
	{
		checked
		{
			_suspendAutoLoadCount++;
		}
	}

	public void ResumeAutoLoad()
	{
		checked
		{
			_suspendAutoLoadCount--;
		}
	}

	public static IList<TNode> FindRoots(IEnumerable<TNode> nodes, bool detectCycles, bool findCircularCycles, out bool cyclesDetected)
	{
		List<TNode> list = new List<TNode>();
		HashSet<TNode> rootedNodes = new HashSet<TNode>();
		bool localCyclesDetected = false;
		foreach (TNode node3 in nodes)
		{
			TNode current = node3;
			if (current.Parents.Count != 0)
			{
				continue;
			}
			list.Add(current);
			if (!detectCycles && !findCircularCycles)
			{
				continue;
			}
			GraphIterator<TNode> allPathsIterator = current.GetAllPathsIterator();
			allPathsIterator.SetOnCycleDetected(delegate
			{
				localCyclesDetected = true;
			});
			foreach (TNode item in new DepthFirstTraverser<TNode>(allPathsIterator))
			{
				rootedNodes.Add(item);
			}
		}
		if (findCircularCycles)
		{
			List<HashSet<TNode>> list2 = new List<HashSet<TNode>>();
			foreach (TNode item2 in nodes.Where((TNode n) => !rootedNodes.Contains(n)))
			{
				TNode current3 = item2;
				localCyclesDetected = true;
				HashSet<TNode> hashSet = null;
				List<TNode> list3 = new List<TNode>();
				foreach (TNode node2 in current3.GetDepthFirstTraverser())
				{
					list3.Add(node2);
					if (hashSet == null)
					{
						hashSet = list2.FirstOrDefault((HashSet<TNode> x) => x.Contains(node2));
					}
				}
				if (hashSet == null)
				{
					hashSet = new HashSet<TNode>();
					list2.Add(hashSet);
				}
				foreach (TNode item3 in list3)
				{
					hashSet.Add(item3);
				}
			}
			list.AddRange(list2.Select((HashSet<TNode> subgraph) => subgraph.First()));
		}
		cyclesDetected = localCyclesDetected;
		return list;
	}

	public virtual string ToText(Func<TNode, string> nodeToText = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		GraphIterator<TNode> iterator = GetIterator(iterateAllPaths: true);
		if (iterator.CurrentNode == null)
		{
			return "Empty Graph";
		}
		while (flag || !iterator.AtRoot)
		{
			flag = false;
			string value;
			if (nodeToText == null)
			{
				TNode currentNode = iterator.CurrentNode;
				value = currentNode.ToString();
			}
			else
			{
				value = nodeToText(iterator.CurrentNode);
			}
			stringBuilder.Append(value);
			if (iterator.GoFirstChild() != null)
			{
				stringBuilder.Append("[");
				continue;
			}
			while (!iterator.AtRoot && iterator.GoNextSiblingOrPop() == null)
			{
				stringBuilder.Append("]");
			}
			if (iterator.AtRoot)
			{
				break;
			}
			stringBuilder.Append(",");
		}
		return stringBuilder.ToString();
	}

	public virtual string ToTextDump(Func<TNode, string> nodeToText = null)
	{
		nodeToText = nodeToText ?? ((Func<TNode, string>)((TNode n) => n.ToString()));
		Dictionary<TNode, int> dictionary = new Dictionary<TNode, int>();
		int num = 1;
		foreach (TNode item in GetDepthFirstTraverser())
		{
			if (!dictionary.TryGetValue(item, out var value))
			{
				value = checked(num++);
				dictionary.Add(item, value);
			}
		}
		SortedList<int, string> sortedList = new SortedList<int, string>();
		foreach (TNode item2 in GetDepthFirstTraverser())
		{
			TNode current2 = item2;
			if (!dictionary.TryGetValue(current2, out var value2))
			{
				throw new ShipAssertFailedException();
			}
			List<int> list = new List<int>();
			foreach (TNode child in current2.Children)
			{
				if (!dictionary.TryGetValue(child, out var value3))
				{
					throw new ShipAssertFailedException();
				}
				list.Add(value3);
			}
			sortedList.Add(value2, string.Format("[Id:{0}, Children:{{{1}}}, Content:{{{2}}}]", value2, (list.Count > 0) ? string.Join(",", list) : "none", nodeToText(current2)));
		}
		return string.Join("", sortedList.Values);
	}

	protected void OnDerivedBeforeConnectRoot(TNode root)
	{
		root.OnInternalBeforeConnect(new GraphNode<TNode, TDerivedGraph>.NodeParent((TDerivedGraph)this));
	}

	protected void OnDerivedAfterConnectRoot(TNode root)
	{
		using (GraphLogging.IsLoggingVerboseEx ? new LogScope(ComponentId.Graph, Log.Level.VerboseEx, "Connected Root: {0}", root.DiagnosticId) : null)
		{
			GraphNode<TNode, TDerivedGraph>.NodeParent nodeParent = new GraphNode<TNode, TDerivedGraph>.NodeParent((TDerivedGraph)this);
			root.OnInternalAfterConnect(nodeParent);
		}
	}

	protected void OnDerivedBeforeDisconnectRoot(TNode root)
	{
		root.OnInternalBeforeDisconnect(new GraphNode<TNode, TDerivedGraph>.NodeParent((TDerivedGraph)this));
	}

	protected void OnDerivedAfterDisconnectRoot(TNode root)
	{
		using (GraphLogging.IsLoggingVerboseEx ? new LogScope(ComponentId.Graph, Log.Level.VerboseEx, "Disconnected Root: {0}", root.DiagnosticId) : null)
		{
			GraphNode<TNode, TDerivedGraph>.NodeParent nodeParent = new GraphNode<TNode, TDerivedGraph>.NodeParent((TDerivedGraph)this);
			root.OnInternalAfterDisconnect(nodeParent);
		}
	}
}
