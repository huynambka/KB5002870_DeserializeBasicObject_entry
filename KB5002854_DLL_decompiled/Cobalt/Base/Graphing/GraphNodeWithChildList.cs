using System.Collections.Generic;

namespace Cobalt.Base.Graphing;

public abstract class GraphNodeWithChildList<TNode, TDerivedGraph> : GraphNode<TNode, TDerivedGraph> where TNode : GraphNode<TNode, TDerivedGraph> where TDerivedGraph : Graph<TNode, TDerivedGraph>
{
	private readonly List<TNode> _children = new List<TNode>();

	public override IList<TNode> ChildList => _children;

	public void AddChild(TNode child)
	{
		OnDerivedBeforeAddChild(child);
		_children.Add(child);
		OnDerivedAfterAddChild(child);
	}

	public void ReplaceChild(int index, TNode newChild)
	{
		TNode child = _children[index];
		OnDerivedBeforeRemoveChild(child);
		_children[index] = null;
		OnDerivedAfterRemoveChild(child);
		OnDerivedBeforeAddChild(newChild);
		_children[index] = newChild;
		OnDerivedAfterAddChild(newChild);
	}

	public override void DisconnectChild(TNode node)
	{
		if (_children.Contains(node))
		{
			OnDerivedBeforeRemoveChild(node);
			_children.Remove(node);
			OnDerivedAfterRemoveChild(node);
		}
	}
}
