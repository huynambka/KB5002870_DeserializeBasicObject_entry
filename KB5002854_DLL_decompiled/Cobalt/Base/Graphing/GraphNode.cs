using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Cobalt.Base.Collections;

namespace Cobalt.Base.Graphing;

public abstract class GraphNode
{
	public abstract IList<GraphNode> GenericChildren { get; }
}
public abstract class GraphNode<TNode, TDerivedGraph> : GraphNode where TNode : GraphNode<TNode, TDerivedGraph> where TDerivedGraph : Graph<TNode, TDerivedGraph>
{
	public struct ParentList
	{
		private static readonly NodeParent[] EmptyNodeParentList = new NodeParent[0];

		private readonly object _nodeParentOrList;

		public bool IsEmpty => _nodeParentOrList == null;

		public ParentList Add(NodeParent add)
		{
			if (!IsEmpty)
			{
				return new ParentList(GetList().Concat(add.AsEnumerable()).ToArray());
			}
			return new ParentList(add.ParentAsObject);
		}

		public ParentList Remove(NodeParent remove)
		{
			if (_nodeParentOrList == null)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (object.ReferenceEquals(_nodeParentOrList, remove.ParentAsObject))
			{
				return default(ParentList);
			}
			NodeParent[] array = (NodeParent[])_nodeParentOrList;
			if (array.Length == 0 || (array.Length == 1 && array[0] != remove))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (array.Length == 1)
			{
				return default(ParentList);
			}
			bool flag = false;
			checked
			{
				NodeParent[] array2 = new NodeParent[array.Length - 1];
				int num = 0;
				for (int i = 0; i < array.Length; i++)
				{
					if (flag || array[i] != remove)
					{
						if (num >= array2.Length)
						{
							throw new ArgumentOutOfRangeException();
						}
						ref NodeParent reference = ref array2[num++];
						reference = array[i];
					}
					else
					{
						flag = true;
					}
				}
				return new ParentList(array2);
			}
		}

		public IList<NodeParent> GetList()
		{
			if (_nodeParentOrList == null)
			{
				return EmptyNodeParentList;
			}
			if (_nodeParentOrList is TNode node)
			{
				return new NodeParent[1]
				{
					new NodeParent(node)
				};
			}
			if (_nodeParentOrList is TDerivedGraph graph)
			{
				return new NodeParent[1]
				{
					new NodeParent(graph)
				};
			}
			return (NodeParent[])_nodeParentOrList;
		}

		public IList<TNode> GetNodes()
		{
			return (from x in GetList()
				where x.TheKind == NodeParent.Kind.Node
				select x.Node).ToArray();
		}

		private ParentList(object nodeParentOrList)
		{
			_nodeParentOrList = nodeParentOrList;
		}
	}

	public struct NodeParent : IEquatable<NodeParent>
	{
		public enum Kind
		{
			Node,
			Graph
		}

		private readonly object _parent;

		public Kind TheKind
		{
			get
			{
				if (_parent is TNode)
				{
					return Kind.Node;
				}
				if (_parent is TDerivedGraph)
				{
					return Kind.Graph;
				}
				throw new MissingCodeException();
			}
		}

		public TNode Node
		{
			get
			{
				if (!(_parent is TNode result))
				{
					throw new InvalidOperationException();
				}
				return result;
			}
		}

		public TDerivedGraph Graph
		{
			get
			{
				if (!(_parent is TDerivedGraph result))
				{
					throw new InvalidOperationException();
				}
				return result;
			}
		}

		public TDerivedGraph ParentGraph
		{
			get
			{
				if (_parent is TDerivedGraph result)
				{
					return result;
				}
				TNode val = (TNode)_parent;
				return val.TheGraph;
			}
		}

		public object ParentAsObject => _parent;

		public NodeParent(TNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException();
			}
			_parent = node;
		}

		public NodeParent(TDerivedGraph graph)
		{
			if (graph == null)
			{
				throw new ArgumentNullException();
			}
			_parent = graph;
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
			return Equals((NodeParent)right);
		}

		public override int GetHashCode()
		{
			return _parent.GetHashCode();
		}

		public static bool operator ==(NodeParent compare1, NodeParent compare2)
		{
			return object.ReferenceEquals(compare1._parent, compare2._parent);
		}

		public static bool operator !=(NodeParent compare1, NodeParent compare2)
		{
			return !object.ReferenceEquals(compare1._parent, compare2._parent);
		}

		public bool Equals(NodeParent other)
		{
			return object.ReferenceEquals(_parent, other._parent);
		}
	}

	protected TDerivedGraph _theGraph;

	private ParentList _parents;

	public virtual object DiagnosticId => "Get Object Handle Here";

	public virtual int CountOfChildren => Children.Count;

	public abstract IList<TNode> ChildList { get; }

	public ICollection<TNode> Children => ChildList;

	public virtual IEnumerable<TNode> LoadedChildren
	{
		get
		{
			for (int i = 0; i < CountOfChildren; i = checked(i + 1))
			{
				TNode child = GetChild(i, onlyIfLoaded: true);
				if (child != null)
				{
					yield return child;
				}
			}
		}
	}

	public ParentList TheParentList => _parents;

	public IList<TNode> Parents => _parents.GetNodes();

	public override IList<GraphNode> GenericChildren => ChildList.CastList<TNode, GraphNode>();

	public bool IsConnectedToGraph => TheGraph != null;

	public TDerivedGraph TheGraph
	{
		get
		{
			if (_theGraph != null)
			{
				return _theGraph;
			}
			_theGraph = WalkParentsToFindGraph();
			return _theGraph;
		}
	}

	public virtual TNode GetChild(int index, bool onlyIfLoaded = false)
	{
		return ChildList[index];
	}

	public virtual void DisconnectChild(TNode node)
	{
		throw new NotSupportedException();
	}

	public void DisconnectChildren()
	{
		TNode[] array = Children.ToArray();
		foreach (TNode node in array)
		{
			DisconnectChild(node);
		}
	}

	public void DisconnectChildrenOfType(Type type)
	{
		TNode[] array = Children.Where((TNode c) => c.GetType() == type).ToArray();
		foreach (TNode node in array)
		{
			DisconnectChild(node);
		}
	}

	public GraphIterator<TNode> GetIterator(bool iterateAllPaths = false, bool reverseChildOrdering = false)
	{
		if (reverseChildOrdering)
		{
			return new GraphIterator<TNode>((TNode node) => node.ChildList.Reverse(), delegate(TNode parent, TNode child)
			{
				parent.ChildList.Remove(child);
			}, (TNode)this, iterateAllPaths);
		}
		return new GraphIterator<TNode>((TNode node) => node.Children, delegate(TNode parent, TNode child)
		{
			parent.ChildList.Remove(child);
		}, (TNode)this, iterateAllPaths);
	}

	public GraphIterator<TNode> GetLoadedOnlyIterator()
	{
		return new GraphIterator<TNode>((TNode node) => node.LoadedChildren, delegate(TNode parent, TNode child)
		{
			parent.ChildList.Remove(child);
		}, (TNode)this);
	}

	public GraphIterator<TNode> GetAllPathsIterator()
	{
		return new GraphIterator<TNode>((TNode node) => node.Children, delegate(TNode parent, TNode child)
		{
			parent.ChildList.Remove(child);
		}, (TNode)this, iterateAllPaths: true);
	}

	public DepthFirstTraverser<TNode> GetDepthFirstTraverser(bool loadedOnly = false)
	{
		if (!loadedOnly)
		{
			return new DepthFirstTraverser<TNode>(GetIterator());
		}
		return new DepthFirstTraverser<TNode>(GetLoadedOnlyIterator());
	}

	public BreadthFirstTraverser<TNode> GetBreadthFirstTraverser(bool loadedOnly = false)
	{
		if (!loadedOnly)
		{
			return new BreadthFirstTraverser<TNode>(GetIterator());
		}
		return new BreadthFirstTraverser<TNode>(GetLoadedOnlyIterator());
	}

	public GraphIterator<TNode> GetIteratorFromRoot()
	{
		List<TNode> list = new List<TNode>();
		for (TNode val = (TNode)this; val != null; val = val.Parents.FirstOrDefault())
		{
			list.Add(val);
		}
		list.Reverse();
		TNode val2 = list[0];
		GraphIterator<TNode> iterator = val2.GetIterator();
		foreach (TNode item in list.Skip(1))
		{
			if (iterator.GoChild(item) == null)
			{
				throw new ShipAssertFailedException();
			}
		}
		return iterator;
	}

	public bool TopologyEquals(GraphNode<TNode, TDerivedGraph> other, Func<GraphNode<TNode, TDerivedGraph>, bool> childPredicate = null)
	{
		DepthFirstTraverser<TNode> depthFirstTraverser = new DepthFirstTraverser<TNode>(GetIterator());
		DepthFirstTraverser<TNode> depthFirstTraverser2 = new DepthFirstTraverser<TNode>(other.GetIterator());
		while (true)
		{
			GraphNode<TNode, TDerivedGraph> graphNode = depthFirstTraverser.Next();
			if (graphNode != null && childPredicate != null && !childPredicate(graphNode))
			{
				depthFirstTraverser.SkipChildren();
				continue;
			}
			GraphNode<TNode, TDerivedGraph> graphNode2;
			while (true)
			{
				graphNode2 = depthFirstTraverser2.Next();
				if (graphNode2 == null || childPredicate == null || childPredicate(graphNode2))
				{
					break;
				}
				depthFirstTraverser2.SkipChildren();
			}
			if (graphNode == null && graphNode2 == null)
			{
				return true;
			}
			if (graphNode == null || graphNode2 == null)
			{
				return false;
			}
			if (!graphNode.NodeEquals(graphNode2))
			{
				break;
			}
		}
		return false;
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

	public virtual bool NodeEquals(GraphNode<TNode, TDerivedGraph> other)
	{
		return Equals(other);
	}

	public TChild SingleChild<TChild>() where TChild : GraphNode<TNode, TDerivedGraph>
	{
		using IEnumerator<TNode> enumerator = Children.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			TDerivedGraph theGraph = TheGraph;
			throw new ErrorExceptionTag(23602834u, theGraph.SchemaError);
		}
		TChild val = enumerator.Current as TChild;
		if (enumerator.MoveNext())
		{
			TDerivedGraph theGraph2 = TheGraph;
			throw new ErrorExceptionTag(36517272u, theGraph2.SchemaError);
		}
		if (val == null)
		{
			TDerivedGraph theGraph3 = TheGraph;
			throw new ErrorExceptionTag(23602835u, theGraph3.SchemaError);
		}
		return val;
	}

	public TChild SingleOrNoChild<TChild>() where TChild : GraphNode<TNode, TDerivedGraph>
	{
		using IEnumerator<TNode> enumerator = Children.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return null;
		}
		TChild val = enumerator.Current as TChild;
		if (enumerator.MoveNext())
		{
			TDerivedGraph theGraph = TheGraph;
			throw new ErrorExceptionTag(23602836u, theGraph.SchemaError);
		}
		if (val == null)
		{
			TDerivedGraph theGraph2 = TheGraph;
			throw new ErrorExceptionTag(23602837u, theGraph2.SchemaError);
		}
		return val;
	}

	public TChild SingleChildOfType<TChild>(bool nullIfNone = false) where TChild : GraphNode<TNode, TDerivedGraph>
	{
		TChild[] array = Children.OfType<TChild>().ToArray();
		if (array.Length > 1)
		{
			TDerivedGraph theGraph = TheGraph;
			throw new ErrorExceptionTag(23602838u, theGraph.SchemaError);
		}
		if (array.Length == 0)
		{
			if (nullIfNone)
			{
				return null;
			}
			TDerivedGraph theGraph2 = TheGraph;
			throw new ErrorExceptionTag(23602839u, theGraph2.SchemaError);
		}
		return array[0];
	}

	public IList<TChild> ChildrenAsType<TChild>() where TChild : GraphNode<TNode, TDerivedGraph>
	{
		if (Children.Any((TNode child) => !(child is TChild)))
		{
			TDerivedGraph theGraph = TheGraph;
			throw new ErrorExceptionTag(23602840u, theGraph.SchemaError);
		}
		return ChildList.SelectList((TNode child) => (TChild)(GraphNode<TNode, TDerivedGraph>)child);
	}

	public IList<TChild> ChildrenAsTypes<TChild1, TChild2, TChild>() where TChild1 : GraphNode<TNode, TDerivedGraph> where TChild2 : GraphNode<TNode, TDerivedGraph> where TChild : GraphNode<TNode, TDerivedGraph>
	{
		if (Children.Any((TNode child) => !(child is TChild1) && !(child is TChild2)))
		{
			TDerivedGraph theGraph = TheGraph;
			throw new ErrorExceptionTag(23602841u, theGraph.SchemaError);
		}
		return ChildList.OfType<TChild>().ToList();
	}

	protected virtual void OnDerivedBeforeAddChild(TNode child)
	{
		child.OnInternalBeforeConnect(new NodeParent((TNode)this));
	}

	protected virtual void OnDerivedAfterAddChild(TNode child)
	{
		using (GraphLogging.IsLoggingVerboseEx ? new LogScope(ComponentId.Graph, Log.Level.VerboseEx, "Child Connected: {0} -> {1}", DiagnosticId, child.DiagnosticId) : null)
		{
			NodeParent nodeParent = new NodeParent((TNode)this);
			child.OnInternalAfterConnect(nodeParent);
		}
	}

	protected virtual void OnDerivedBeforeRemoveChild(TNode child)
	{
		child.OnInternalBeforeDisconnect(new NodeParent((TNode)this));
	}

	protected virtual void OnDerivedAfterRemoveChild(TNode child)
	{
		using (GraphLogging.IsLoggingVerboseEx ? new LogScope(ComponentId.Graph, Log.Level.VerboseEx, "Child Disconnected: {0} -X-> {1}", DiagnosticId, child.DiagnosticId) : null)
		{
			NodeParent nodeParent = new NodeParent((TNode)this);
			child.OnInternalAfterDisconnect(nodeParent);
		}
	}

	internal void OnInternalBeforeConnect(NodeParent nodeParent)
	{
		TDerivedGraph parentGraph = nodeParent.ParentGraph;
		OnBeforeConnect(nodeParent);
		if (nodeParent.TheKind == NodeParent.Kind.Node)
		{
			TNode node = nodeParent.Node;
			node.OnBeforeChildConnect((TNode)this);
		}
		else
		{
			TDerivedGraph graph = nodeParent.Graph;
			graph.OnBeforeRootConnected((TNode)this);
		}
		parentGraph?.OnBeforeSubgraphConnected(nodeParent, (TNode)this);
	}

	internal void OnInternalAfterConnect(NodeParent nodeParent)
	{
		try
		{
			using (new Graph<TNode, TDerivedGraph>.AutoLoadSuspender(TheGraph))
			{
				_parents = _parents.Add(nodeParent);
				TDerivedGraph val;
				if (nodeParent.TheKind != NodeParent.Kind.Graph)
				{
					TNode node = nodeParent.Node;
					val = node.TheGraph;
				}
				else
				{
					val = nodeParent.Graph;
				}
				TDerivedGraph val2 = val;
				OnAfterConnect(nodeParent);
				if (nodeParent.TheKind == NodeParent.Kind.Node)
				{
					TNode node2 = nodeParent.Node;
					node2.OnAfterChildConnect((TNode)this);
				}
				else
				{
					TDerivedGraph graph = nodeParent.Graph;
					graph.OnAfterRootConnected((TNode)this);
				}
				val2?.OnAfterSubgraphConnected(nodeParent, (TNode)this);
				Utils.Implies(val2 != null, TheGraph != null);
			}
		}
		catch (Exception ex)
		{
			Log.WriteTag(25281610u, ComponentId.Graph, ex, Log.Level.Critical, logStackTrace: true, "OnInternalAfterConnect", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\Graph\\Graph.cs", 1205);
			throw new GraphUnstableException("Unhandled exception within OnInternalAfterConnect", ex);
		}
	}

	internal void OnInternalBeforeDisconnect(NodeParent nodeParent)
	{
		TDerivedGraph val;
		if (nodeParent.TheKind != NodeParent.Kind.Graph)
		{
			TNode node = nodeParent.Node;
			val = node.TheGraph;
		}
		else
		{
			val = nodeParent.Graph;
		}
		TDerivedGraph val2 = val;
		OnBeforeDisconnect(nodeParent);
		if (nodeParent.TheKind == NodeParent.Kind.Node)
		{
			TNode node2 = nodeParent.Node;
			node2.OnBeforeChildDisconnect((TNode)this);
		}
		else
		{
			TDerivedGraph graph = nodeParent.Graph;
			graph.OnBeforeRootDisconnected((TNode)this);
		}
		val2?.OnBeforeSubgraphDisconnected(nodeParent, (TNode)this);
	}

	internal void OnInternalAfterDisconnect(NodeParent nodeParent)
	{
		try
		{
			using (new Graph<TNode, TDerivedGraph>.AutoLoadSuspender(TheGraph))
			{
				_parents = _parents.Remove(nodeParent);
				InvalidateCachedGraphReference();
				TDerivedGraph val;
				if (nodeParent.TheKind != NodeParent.Kind.Graph)
				{
					TNode node = nodeParent.Node;
					val = node.TheGraph;
				}
				else
				{
					val = nodeParent.Graph;
				}
				TDerivedGraph val2 = val;
				OnAfterDisconnect(nodeParent);
				if (nodeParent.TheKind == NodeParent.Kind.Node)
				{
					TNode node2 = nodeParent.Node;
					node2.OnAfterChildDisconnect((TNode)this);
				}
				else
				{
					TDerivedGraph graph = nodeParent.Graph;
					graph.OnAfterRootDisconnected((TNode)this);
				}
				val2?.OnAfterSubgraphDisconnected(nodeParent, (TNode)this);
			}
		}
		catch (Exception ex)
		{
			Log.WriteTag(25281611u, ComponentId.Graph, ex, Log.Level.Critical, logStackTrace: true, "OnInternalAfterDisconnect", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\Graph\\Graph.cs", 1271);
			throw new GraphUnstableException("Unhandled exception within OnInternalAfterConnect", ex);
		}
	}

	protected virtual void OnBeforeConnect(NodeParent nodeParent)
	{
	}

	protected virtual void OnAfterConnect(NodeParent nodeParent)
	{
	}

	protected virtual void OnBeforeDisconnect(NodeParent nodeParent)
	{
	}

	protected virtual void OnAfterDisconnect(NodeParent nodeParent)
	{
	}

	protected virtual void OnBeforeChildConnect(TNode child)
	{
	}

	protected virtual void OnAfterChildConnect(TNode child)
	{
	}

	protected virtual void OnBeforeChildDisconnect(TNode child)
	{
	}

	protected virtual void OnAfterChildDisconnect(TNode child)
	{
	}

	protected virtual void InvalidateCachedGraphReference()
	{
		_theGraph = null;
	}

	protected TDerivedGraph WalkParentsToFindGraph()
	{
		HashSet<GraphNode<TNode, TDerivedGraph>> cycleDetector = new HashSet<GraphNode<TNode, TDerivedGraph>>();
		return WalkParentsToFindGraphInternal(cycleDetector);
	}

	private TDerivedGraph WalkParentsToFindGraphInternal(HashSet<GraphNode<TNode, TDerivedGraph>> cycleDetector)
	{
		if (_theGraph != null)
		{
			return _theGraph;
		}
		if (cycleDetector.Contains(this))
		{
			return null;
		}
		cycleDetector.Add(this);
		TDerivedGraph result = null;
		foreach (NodeParent item in _parents.GetList())
		{
			if (item.TheKind == NodeParent.Kind.Graph)
			{
				return item.Graph;
			}
			TNode node = item.Node;
			TDerivedGraph val = node.WalkParentsToFindGraphInternal(cycleDetector);
			if (val != null)
			{
				result = val;
				return result;
			}
		}
		return result;
	}
}
