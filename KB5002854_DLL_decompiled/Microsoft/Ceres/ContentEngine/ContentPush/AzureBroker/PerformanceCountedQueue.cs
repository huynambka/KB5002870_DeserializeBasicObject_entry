using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Ceres.Common.Utils.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal class PerformanceCountedQueue<T>
{
	internal enum QueueDirection
	{
		In,
		Out
	}

	private readonly BlockingCollection<T> queue;

	private readonly PerformanceCounter queueCounter;

	private readonly QueueDirection direction;

	internal int Count => queue.Count;

	internal int Capacity => queue.BoundedCapacity;

	internal bool IsAddingCompleted => queue.IsAddingCompleted;

	internal bool IsCompleted => queue.IsCompleted;

	internal PerformanceCountedQueue(int boundedCapacity, string name, QueueDirection direction)
	{
		queue = new BlockingCollection<T>(new ConcurrentQueue<T>(), boundedCapacity);
		queueCounter = PerformanceCounter.CreateInstance(name, (Category)7);
		this.direction = direction;
	}

	internal void CompleteAdding()
	{
		queue.CompleteAdding();
	}

	internal bool TryAdd(T item, int timeoutMillis, CancellationToken cancellationToken)
	{
		bool flag = queue.TryAdd(item, timeoutMillis, cancellationToken);
		if (flag)
		{
			CountEnqueue();
		}
		return flag;
	}

	internal List<T> TryTake(int maxItems, TimeSpan timeout, CancellationToken cancellationToken, Action<T> callback = null)
	{
		List<T> list = new List<T>(maxItems);
		DateTime dateTime = DateTime.UtcNow + timeout;
		DateTime utcNow = DateTime.UtcNow;
		int num = 0;
		T item;
		while (utcNow < dateTime && num < maxItems && TryTake(out item, (int)dateTime.Subtract(utcNow).TotalMilliseconds, cancellationToken))
		{
			callback?.Invoke(item);
			list.Add(item);
			num++;
			utcNow = DateTime.UtcNow;
		}
		return list;
	}

	internal bool TryTake(out T item, int timeoutMillis, CancellationToken cancellationToken)
	{
		bool flag = queue.TryTake(out item, timeoutMillis, cancellationToken);
		if (flag)
		{
			CountDequeue();
		}
		return flag;
	}

	internal void Add(T item, CancellationToken cancellationToken)
	{
		queue.Add(item, cancellationToken);
		if (!cancellationToken.IsCancellationRequested)
		{
			CountEnqueue();
		}
	}

	internal T Take(CancellationToken cancellationToken)
	{
		T result = queue.Take(cancellationToken);
		if (!cancellationToken.IsCancellationRequested)
		{
			CountDequeue();
		}
		return result;
	}

	private void CountEnqueue()
	{
		SetTotalCount();
		queueCounter.Increment((Counter)((direction == QueueDirection.In) ? 255 : 258), 1L);
	}

	private void CountDequeue()
	{
		SetTotalCount();
		queueCounter.Increment((Counter)((direction == QueueDirection.In) ? 256 : 259), 1L);
	}

	private void SetTotalCount()
	{
		queueCounter.Set((Counter)((direction == QueueDirection.In) ? 254 : 257), (long)Count);
	}
}
