using System;
using System.Collections.Concurrent;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class ResourcePool<T>
{
	private readonly ConcurrentBag<T> pool = new ConcurrentBag<T>();

	private readonly int poolSize;

	private readonly Func<T> factory;

	private readonly Action<T> clean;

	private readonly Action<T> dispose;

	public ResourcePool(int poolSize, Func<T> factory, Action<T> clean, Action<T> dispose)
	{
		this.poolSize = poolSize;
		this.factory = factory;
		this.clean = clean;
		this.dispose = dispose;
	}

	public T Get()
	{
		if (!pool.TryTake(out var result))
		{
			return factory();
		}
		return result;
	}

	public void Return(T item)
	{
		if (clean != null)
		{
			clean(item);
		}
		if (pool.Count < poolSize)
		{
			pool.Add(item);
		}
		else if (dispose != null)
		{
			dispose(item);
		}
	}

	internal int CurrentPoolSize()
	{
		return pool.Count;
	}
}
