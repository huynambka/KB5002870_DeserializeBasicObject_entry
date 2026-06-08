using System;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt.Base.Graphing;

public class GraphWithRoots<TNode, TDerivedGraph, TRootData> : Graph<TNode, TDerivedGraph> where TNode : GraphNode<TNode, TDerivedGraph> where TDerivedGraph : GraphWithRoots<TNode, TDerivedGraph, TRootData>
{
	private readonly List<Tuple<TNode, TRootData>> _roots = new List<Tuple<TNode, TRootData>>();

	public sealed override IEnumerable<TNode> Roots => _roots.Select((Tuple<TNode, TRootData> x) => x.Item1);

	public IEnumerable<Tuple<TNode, TRootData>> RootsAndData => _roots;

	public void AddRoot(TNode node, TRootData rootData)
	{
		if (node == null)
		{
			throw new ArgumentNullException("node");
		}
		OnDerivedBeforeConnectRoot(node);
		_roots.Add(new Tuple<TNode, TRootData>(node, rootData));
		OnDerivedAfterConnectRoot(node);
	}

	public IEnumerable<TNode> GetRoots(TRootData rootData)
	{
		return from x in _roots
			where EqualityComparer<TRootData>.Default.Equals(x.Item2, rootData)
			select x.Item1;
	}
}
