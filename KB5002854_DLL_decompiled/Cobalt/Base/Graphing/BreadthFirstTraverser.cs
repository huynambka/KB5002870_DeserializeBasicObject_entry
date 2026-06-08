using System.Collections.Generic;
using System.Linq;

namespace Cobalt.Base.Graphing;

public class BreadthFirstTraverser<TNode> : GraphTraverser<TNode> where TNode : class
{
	private readonly Queue<GraphIterator<TNode>.IteratorPath> _queue = new Queue<GraphIterator<TNode>.IteratorPath>();

	private readonly HashSet<TNode> _visited = new HashSet<TNode>();

	public BreadthFirstTraverser(GraphIterator<TNode> iterator, bool rootTraversalAtIteratorPosition = false)
		: base(iterator)
	{
		_visited.Add(base.Iterator.CurrentNode);
		if (base.Iterator.GoFirstChild() != null)
		{
			do
			{
				_queue.Enqueue(new GraphIterator<TNode>.IteratorPath(base.Iterator));
			}
			while (base.Iterator.GoNextSiblingOrPop() != null);
		}
	}

	protected override TNode OnNext(bool skipChildren)
	{
		if (!_queue.Any())
		{
			return null;
		}
		GraphIterator<TNode>.IteratorPath path = _queue.Dequeue();
		base.Iterator.SetPath(path);
		TNode currentNode = base.Iterator.CurrentNode;
		_visited.Add(currentNode);
		if (base.Iterator.GoFirstChild() != null)
		{
			do
			{
				_queue.Enqueue(new GraphIterator<TNode>.IteratorPath(base.Iterator));
			}
			while (base.Iterator.GoNextSiblingOrPop() != null);
		}
		return currentNode;
	}
}
