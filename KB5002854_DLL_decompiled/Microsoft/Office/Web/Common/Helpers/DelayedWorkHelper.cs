using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.Helpers;

public class DelayedWorkHelper<T> : IDelayedWorkHelper<T>
{
	private readonly Queue<Action> _delayedWorkItems = new Queue<Action>();

	private readonly HashSet<T> _delayedWorkIds = new HashSet<T>();

	public void EnqueueDelayedWork(Action workItem)
	{
		_delayedWorkItems.Enqueue(workItem);
	}

	public bool TryEnqueueDelayedWork(Action workItem, T workId)
	{
		if (_delayedWorkIds.Contains(workId))
		{
			return false;
		}
		_delayedWorkIds.Add(workId);
		EnqueueDelayedWork(workItem);
		return true;
	}

	public bool ContainsDelayedWorkId(T workId)
	{
		return _delayedWorkIds.Contains(workId);
	}

	public void RunAllDelayedWork()
	{
		while (_delayedWorkItems.Count != 0)
		{
			_delayedWorkItems.Dequeue()();
		}
		_delayedWorkIds.Clear();
	}
}
