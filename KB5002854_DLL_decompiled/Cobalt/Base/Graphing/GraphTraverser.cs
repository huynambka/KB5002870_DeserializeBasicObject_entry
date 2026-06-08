using System;
using System.Collections;
using System.Collections.Generic;

namespace Cobalt.Base.Graphing;

public abstract class GraphTraverser<TNode> : IEnumerable<TNode>, IEnumerable where TNode : class
{
	private bool _pastFirst;

	private bool _skipNextChildren;

	public GraphIterator<TNode> Iterator { get; private set; }

	public TNode CurrentNode => Iterator.CurrentNode;

	public int OriginDepth { get; private set; }

	protected GraphTraverser(GraphIterator<TNode> iterator)
	{
		if (iterator == null)
		{
			throw new ArgumentNullException("iterator");
		}
		Iterator = iterator;
	}

	public TNode Next(bool skipChildren = false)
	{
		if (!_pastFirst)
		{
			_pastFirst = true;
			if (Iterator.CurrentNode != null)
			{
				return Iterator.CurrentNode;
			}
		}
		if (_skipNextChildren)
		{
			skipChildren = true;
			_skipNextChildren = false;
		}
		return OnNext(skipChildren);
	}

	public void SkipChildren()
	{
		_skipNextChildren = true;
	}

	public void DeferCycleDetectionToCurrentNode()
	{
		Iterator.DeferCycleDetectionToCurrentNode();
	}

	public IEnumerator<TNode> GetEnumerator()
	{
		while (true)
		{
			TNode val;
			TNode node = (val = Next());
			if (val != null)
			{
				yield return node;
				continue;
			}
			break;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	protected abstract TNode OnNext(bool skipChildren);
}
