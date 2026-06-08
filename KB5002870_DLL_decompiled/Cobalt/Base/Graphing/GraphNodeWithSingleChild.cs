using System.Collections.Generic;
using System.Collections.Immutable;

namespace Cobalt.Base.Graphing;

public abstract class GraphNodeWithSingleChild<TNode, TDerivedGraph, TChild> : GraphNode<TNode, TDerivedGraph> where TNode : GraphNode<TNode, TDerivedGraph> where TDerivedGraph : Graph<TNode, TDerivedGraph> where TChild : TNode
{
	private TChild _child;

	public TChild Child
	{
		get
		{
			return _child;
		}
		set
		{
			if (_child != value)
			{
				if (_child != null)
				{
					OnDerivedBeforeRemoveChild((TNode)_child);
					TChild child = _child;
					_child = null;
					OnDerivedAfterRemoveChild((TNode)child);
				}
				if (value != null)
				{
					OnDerivedBeforeAddChild((TNode)value);
					_child = value;
					OnDerivedAfterAddChild((TNode)_child);
				}
			}
		}
	}

	public override IList<TNode> ChildList
	{
		get
		{
			if (_child == null)
			{
				return (IList<TNode>)ImmutableList<TNode>.Empty;
			}
			return (IList<TNode>)ImmutableList.Create<TNode>((TNode)_child);
		}
	}

	public override void DisconnectChild(TNode node)
	{
		if (Child == node)
		{
			Child = null;
		}
	}
}
