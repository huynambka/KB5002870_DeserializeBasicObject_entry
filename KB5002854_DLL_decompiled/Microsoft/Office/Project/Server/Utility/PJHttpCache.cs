using System;
using System.Collections;
using System.Web;
using System.Web.Caching;

namespace Microsoft.Office.Project.Server.Utility;

internal sealed class PJHttpCache : IPJCache
{
	private readonly Cache _cache;

	public object this[string key] => _cache[key];

	public static IPJCache GetInstance()
	{
		Cache cache = HttpRuntime.Cache;
		if (cache == null)
		{
			return null;
		}
		return new PJHttpCache(cache);
	}

	private PJHttpCache(Cache cache)
	{
		_cache = cache;
	}

	public void Clear()
	{
		IDictionaryEnumerator enumerator = _cache.GetEnumerator();
		while (enumerator.MoveNext())
		{
			_cache.Remove((string)enumerator.Key);
		}
	}

	public void Insert(string key, object value, CacheDependency dependencies, DateTime absoluteExpiration, TimeSpan slidingExpiration, CacheItemPriority priority, CacheItemRemovedCallback onRemoveCallback)
	{
		_cache.Insert(key, value, dependencies, absoluteExpiration, slidingExpiration, priority, onRemoveCallback);
	}

	public object Remove(string key)
	{
		return _cache.Remove(key);
	}
}
