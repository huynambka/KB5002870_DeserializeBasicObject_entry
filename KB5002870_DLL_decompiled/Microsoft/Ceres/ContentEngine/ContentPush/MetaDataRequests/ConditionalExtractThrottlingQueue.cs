using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Ceres.Common.Utils.Concurrent;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MetaDataRequests;

internal sealed class ConditionalExtractThrottlingQueue<TElement>
{
	private class Mutex
	{
	}

	private readonly TimeSpan threadCancellationPollTime = TimeSpan.FromMilliseconds(1000.0);

	private readonly Mutex mutex = new Mutex();

	private readonly CancellationToken token;

	private readonly int maxQueueSize;

	private readonly Queue<TElement> queue = new Queue<TElement>();

	internal int Count
	{
		get
		{
			lock (mutex)
			{
				return queue.Count;
			}
		}
	}

	internal ConditionalExtractThrottlingQueue(CancellationToken token, int maxQueueSize)
	{
		this.token = token;
		this.maxQueueSize = maxQueueSize;
	}

	internal bool TryAdd(TElement element)
	{
		lock (mutex)
		{
			if (queue.Count < maxQueueSize)
			{
				queue.Enqueue(element);
				Monitor.Pulse(mutex);
				return true;
			}
			return false;
		}
	}

	internal IEnumerable<TElement> Take(Func<TElement, bool> selector, int maxToGrab, int waitForCount)
	{
		List<TElement> list = new List<TElement>();
		lock (mutex)
		{
			while (queue.Count < waitForCount)
			{
				WorkerMonitor.Wait((object)mutex, threadCancellationPollTime);
				token.ThrowIfCancellationRequested();
			}
			while (queue.Count > 0 && selector(queue.Peek()) && list.Count < maxToGrab)
			{
				list.Add(queue.Dequeue());
			}
		}
		return list;
	}
}
