using System.Collections.Generic;

namespace Cobalt.Base.Graphing;

public class GraphWithRootList<TNode, TDerivedGraph> : Graph<TNode, TDerivedGraph> where TNode : GraphNode<TNode, TDerivedGraph> where TDerivedGraph : GraphWithRootList<TNode, TDerivedGraph>
{
	private readonly List<TNode> _roots = new List<TNode>();

	public sealed override IEnumerable<TNode> Roots => _roots;

	public void AddRoot(TNode node)
	{
		OnDerivedBeforeConnectRoot(node);
		_roots.Add(node);
		OnDerivedAfterConnectRoot(node);
	}

	public void RemoveRoot(TNode node)
	{
		if (_roots.Contains(node))
		{
			OnDerivedBeforeDisconnectRoot(node);
			_roots.Remove(node);
			OnDerivedAfterDisconnectRoot(node);
		}
	}
}
