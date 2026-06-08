using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Cobalt.Base.Collections;

namespace Cobalt.Base.Graphing;

public class GraphIterator<TNode> where TNode : class
{
	public abstract class PathNode
	{
		public abstract TNode TheNode { get; }
	}

	protected abstract class PathNodeInternal : PathNode
	{
		public abstract TNode CurrentChild { get; }

		public bool IsDeferCycleDetectionStartRoot { get; set; }

		public bool HaveNotified { get; set; }

		public abstract TNode GetNextChild(Func<TNode, IEnumerable<TNode>> getChildrenOfNode);

		public abstract void ResetChildIteration(Func<TNode, IEnumerable<TNode>> getChildrenOfNode);

		public abstract void DisconnectCurrentChild(Action<TNode, TNode> disconnectChild);

		public void GoChild(Func<TNode, IEnumerable<TNode>> getChildrenOfNode, TNode child)
		{
			ResetChildIteration(getChildrenOfNode);
			TNode nextChild;
			while ((nextChild = GetNextChild(getChildrenOfNode)) != null)
			{
				if (nextChild == child)
				{
					return;
				}
			}
			throw new InvalidOperationException("Child not found");
		}
	}

	private class PathNodeRoot : PathNodeInternal
	{
		private readonly List<TNode> _roots;

		private int _currentChild;

		public override TNode TheNode => null;

		public override TNode CurrentChild
		{
			get
			{
				if (_currentChild >= 0 && _currentChild < _roots.Count)
				{
					return _roots[_currentChild];
				}
				return null;
			}
		}

		public PathNodeRoot(IEnumerable<TNode> roots)
		{
			_roots = new List<TNode>(roots);
			_currentChild = -1;
		}

		public override TNode GetNextChild(Func<TNode, IEnumerable<TNode>> getChildrenOfNode)
		{
			checked
			{
				if (_currentChild + 1 >= _roots.Count)
				{
					return null;
				}
				_currentChild++;
				return _roots[_currentChild];
			}
		}

		public override void ResetChildIteration(Func<TNode, IEnumerable<TNode>> getChildrenOfNode)
		{
			_currentChild = -1;
		}

		public override void DisconnectCurrentChild(Action<TNode, TNode> disconnectChild)
		{
			if (_currentChild < 0 || _currentChild >= _roots.Count)
			{
				throw new InvalidOperationException("No current child");
			}
			_roots.RemoveAt(_currentChild);
		}
	}

	private class PathNodeNonRoot : PathNodeInternal
	{
		private readonly TNode _node;

		private IEnumerator<TNode> _enumerator;

		public override TNode TheNode => _node;

		public override TNode CurrentChild
		{
			get
			{
				if (_enumerator == null)
				{
					return null;
				}
				return _enumerator.Current;
			}
		}

		public PathNodeNonRoot(TNode node)
		{
			_node = node;
		}

		public override TNode GetNextChild(Func<TNode, IEnumerable<TNode>> getChildrenOfNode)
		{
			if (_enumerator == null)
			{
				_enumerator = getChildrenOfNode(_node).GetEnumerator();
			}
			if (!_enumerator.MoveNext())
			{
				return null;
			}
			return _enumerator.Current;
		}

		public override void ResetChildIteration(Func<TNode, IEnumerable<TNode>> getChildrenOfNode)
		{
			_enumerator = getChildrenOfNode(_node).GetEnumerator();
		}

		public override void DisconnectCurrentChild(Action<TNode, TNode> disconnectChild)
		{
			if (CurrentChild == null)
			{
				throw new InvalidOperationException("No current child");
			}
			disconnectChild(_node, CurrentChild);
			_enumerator = null;
		}
	}

	public class IteratorPath
	{
		private readonly List<TNode> _path;

		public IEnumerable<TNode> Nodes => _path;

		public IteratorPath(GraphIterator<TNode> iterator)
		{
			_path = iterator.Path.ToList();
		}
	}

	private Func<TNode, IEnumerable<TNode>> _getChildrenOfNode;

	private readonly Action<TNode, TNode> _disconnectChild;

	private readonly StackWithFastContains<PathNodeInternal, TNode> _stack;

	private bool _cycleBelowThisNode;

	private readonly HashSet<TNode> _cycleDetectionSet;

	private readonly bool _iterateAllPaths;

	private readonly bool _includeFirstCycleNode;

	private Action<TNode> _onEnter;

	private Action<TNode> _onExit;

	private Action<TNode, GraphIterator<TNode>> _onCycleDetected;

	private Func<TNode, bool> _isNonCycleNode;

	public TNode CurrentNode
	{
		get
		{
			if (_stack.Count <= 0)
			{
				return null;
			}
			return _stack.Peek().TheNode;
		}
	}

	public TNode ParentNode
	{
		get
		{
			PathNodeInternal parentPathNode = ParentPathNode;
			if (parentPathNode == null)
			{
				return null;
			}
			return ParentPathNode.TheNode;
		}
	}

	public PathNode CurrentPathNode
	{
		get
		{
			if (_stack.Count <= 0)
			{
				return null;
			}
			return _stack.Peek();
		}
	}

	public int Depth => _stack.Count;

	public bool AtRoot => _stack.Count <= 1;

	public IEnumerable<TNode> Path => _stack.Select((PathNodeInternal x) => x.TheNode);

	public IEnumerable<PathNode> PathNodes => _stack;

	private PathNodeInternal ParentPathNode
	{
		get
		{
			if (_stack.Count < 2)
			{
				return null;
			}
			PathNodeInternal element = _stack.Pop();
			PathNodeInternal result = _stack.Peek();
			_stack.Push(element);
			return result;
		}
	}

	public GraphIterator(Func<TNode, IEnumerable<TNode>> getChildrenOfNode, Action<TNode, TNode> disconnectChild, TNode root, bool iterateAllPaths = false, bool includeFirstCycleNode = false)
		: this(disconnectChild, iterateAllPaths, includeFirstCycleNode)
	{
		FinishInit(getChildrenOfNode, root, null);
	}

	public GraphIterator(Func<TNode, IEnumerable<TNode>> getChildrenOfNode, Action<TNode, TNode> disconnectChild, IEnumerable<TNode> roots, bool iterateAllPaths = false, bool includeFirstCycleNode = false)
		: this(disconnectChild, iterateAllPaths, includeFirstCycleNode)
	{
		FinishInit(getChildrenOfNode, null, roots);
	}

	protected GraphIterator(Action<TNode, TNode> disconnectChild, bool iterateAllPaths = false, bool includeFirstCycleNode = false)
	{
		_disconnectChild = disconnectChild;
		_stack = new StackWithFastContains<PathNodeInternal, TNode>(iterateAllPaths ? ((Func<PathNodeInternal, TNode>)((PathNodeInternal pathNode) => pathNode.TheNode)) : null);
		_cycleDetectionSet = new HashSet<TNode>(EqualityComparer<object>.Default);
		_iterateAllPaths = iterateAllPaths;
		_includeFirstCycleNode = includeFirstCycleNode;
	}

	protected void FinishInit(Func<TNode, IEnumerable<TNode>> getChildrenOfNode, TNode root, IEnumerable<TNode> roots)
	{
		_getChildrenOfNode = getChildrenOfNode;
		TNode[] array = roots?.ToArray();
		if (array != null && array.Length == 1)
		{
			root = array[0];
			array = null;
		}
		if (root != null)
		{
			PushNode(root);
			EnterNode();
		}
		else if (array != null && array.Any())
		{
			_stack.Push(new PathNodeRoot(array));
		}
	}

	public void SetOnEnter(Action<TNode> action)
	{
		_onEnter = action;
	}

	public void SetOnExit(Action<TNode> action)
	{
		_onExit = action;
	}

	public void SetIsNonCycleNode(Func<TNode, bool> isNonCycleNode)
	{
		_isNonCycleNode = (_iterateAllPaths ? isNonCycleNode : null);
	}

	public void SetOnCycleDetected(Action<TNode, GraphIterator<TNode>> action)
	{
		_onCycleDetected = action;
	}

	public TNode GoFirstChild()
	{
		if (_stack.Count == 0)
		{
			return null;
		}
		_stack.Peek().ResetChildIteration(_getChildrenOfNode);
		TNode nextChild = _stack.Peek().GetNextChild(_getChildrenOfNode);
		if (nextChild == null)
		{
			return null;
		}
		if (_cycleBelowThisNode)
		{
			return null;
		}
		TNode result = PushNode(nextChild);
		if (!_includeFirstCycleNode && _cycleBelowThisNode)
		{
			return GoNextSiblingOrPop();
		}
		EnterNode();
		return result;
	}

	public TNode GoChild(TNode child)
	{
		TNode val = GoFirstChild();
		while (val != child && val != null)
		{
			val = GoNextSiblingOrPop();
		}
		return val;
	}

	public TNode GoNextSiblingOrPop()
	{
		if (_stack.Count == 1)
		{
			return null;
		}
		TNode result;
		do
		{
			PopToParent();
			_cycleBelowThisNode = false;
			TNode nextChild = _stack.Peek().GetNextChild(_getChildrenOfNode);
			if (nextChild == null)
			{
				return null;
			}
			result = PushNode(nextChild);
		}
		while (!_includeFirstCycleNode && _cycleBelowThisNode);
		EnterNode();
		return result;
	}

	public TNode PopToParent()
	{
		if (_stack.Count == 1)
		{
			return null;
		}
		if (_stack.Peek().HaveNotified)
		{
			OnExit(_stack.Peek().TheNode);
			if (_onExit != null)
			{
				_onExit(_stack.Peek().TheNode);
			}
		}
		_stack.Pop();
		_cycleBelowThisNode = false;
		return CurrentNode;
	}

	public TNode DisconnectAndGoParent()
	{
		if (PopToParent() == null)
		{
			throw new InvalidOperationException("Cannot disconnect root");
		}
		_cycleBelowThisNode = false;
		_stack.Peek().DisconnectCurrentChild(_disconnectChild);
		return CurrentNode;
	}

	public void DeferCycleDetectionToCurrentNode()
	{
		PathNodeInternal pathNodeInternal = _stack.Peek();
		pathNodeInternal.IsDeferCycleDetectionStartRoot = true;
	}

	public void SetPath(IteratorPath path)
	{
		PathNodeInternal pathNodeInternal = _stack.LastOrDefault();
		if (pathNodeInternal == null)
		{
			throw new InvalidOperationException("Iterator must contain a root");
		}
		IEnumerable<TNode> source = path.Nodes.Reverse();
		TNode val = source.FirstOrDefault();
		if (val == null)
		{
			throw new InvalidOperationException("path must contain a root");
		}
		if (pathNodeInternal.TheNode != val)
		{
			throw new InvalidOperationException("Root of path does not match root of iterator");
		}
		_stack.Clear();
		_stack.Push(pathNodeInternal);
		foreach (TNode item in source.Skip(1))
		{
			_stack.Peek().GoChild(_getChildrenOfNode, item);
			_stack.Push(new PathNodeNonRoot(_stack.Peek().CurrentChild));
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Path:");
		foreach (PathNodeInternal item in _stack)
		{
			TNode theNode = item.TheNode;
			stringBuilder.AppendLine(theNode.ToString());
		}
		return stringBuilder.ToString();
	}

	private TNode PushNode(TNode node)
	{
		_cycleBelowThisNode = IsCycleDetected(node);
		_stack.Push(new PathNodeNonRoot(node));
		if (!_iterateAllPaths || (_isNonCycleNode != null && _isNonCycleNode(node)))
		{
			_cycleDetectionSet.Add(node);
		}
		return node;
	}

	private void EnterNode()
	{
		PathNodeInternal pathNodeInternal = _stack.Peek();
		pathNodeInternal.HaveNotified = true;
		OnEnter(pathNodeInternal.TheNode);
		if (_onEnter != null)
		{
			_onEnter(pathNodeInternal.TheNode);
		}
	}

	private bool IsCycleDetected(TNode node)
	{
		bool flag = _cycleDetectionSet.Contains(node);
		if (!flag && _stack.ContainsTag(node))
		{
			foreach (PathNodeInternal item in _stack)
			{
				if (item.TheNode == node)
				{
					flag = true;
					break;
				}
				if (item.IsDeferCycleDetectionStartRoot)
				{
					break;
				}
			}
		}
		if (flag && _onCycleDetected != null)
		{
			_onCycleDetected(node, this);
		}
		return flag;
	}

	protected virtual void OnEnter(TNode node)
	{
	}

	protected virtual void OnExit(TNode node)
	{
	}
}
