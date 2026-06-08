using System;
using System.Collections.Specialized;
using System.Runtime.Caching;
using System.Threading;

namespace Microsoft.AnalysisServices.Streaming.Azure;

public sealed class InMemoryCache<T> : IInMemoryCache<T>, IDisposable
{
	private readonly MemoryCache memoryCache;

	public InMemoryCache(string cacheName, NameValueCollection cacheSettings)
	{
		memoryCache = new MemoryCache(cacheName, cacheSettings);
	}

	public T AddOrGetExisting(string key, Func<T> calculateValueToAdd, TimeSpan expirationDuration)
	{
		Lazy<T> lazy = new Lazy<T>(calculateValueToAdd, LazyThreadSafetyMode.ExecutionAndPublication);
		CacheItemPolicy cacheItemPolicy = new CacheItemPolicy();
		cacheItemPolicy.SlidingExpiration = expirationDuration;
		Lazy<T> lazy2 = null;
		try
		{
			lazy2 = memoryCache.AddOrGetExisting(key, lazy, cacheItemPolicy) as Lazy<T>;
		}
		catch (Exception ex)
		{
			ServerPool.Diagnostics.LogWarning("Error when adding to or getting lazy object from memory cache {0} exception {1}", memoryCache.Name, ex.ToString());
		}
		try
		{
			return ((lazy2 == null) ? lazy : lazy2).Value;
		}
		catch
		{
			memoryCache.Remove(key);
			throw;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public void Dispose(bool disposing)
	{
		if (disposing && memoryCache != null)
		{
			memoryCache.Dispose();
		}
	}

	~InMemoryCache()
	{
		Dispose(disposing: false);
	}
}
