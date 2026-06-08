namespace Cobalt.Base.Graphing;

public class DepthFirstTraverser<TNode> : GraphTraverser<TNode> where TNode : class
{
	public DepthFirstTraverser(GraphIterator<TNode> iterator, bool rootTraversalAtIteratorPosition = false)
		: base(iterator)
	{
	}

	protected override TNode OnNext(bool skipChildren)
	{
		if (skipChildren || base.Iterator.GoFirstChild() == null)
		{
			while (!base.Iterator.AtRoot && base.Iterator.GoNextSiblingOrPop() == null)
			{
			}
			if (base.Iterator.AtRoot)
			{
				return null;
			}
		}
		return base.Iterator.CurrentNode;
	}
}
