using System;
using System.Globalization;
using System.Runtime.Caching;

namespace Microsoft.Office.Project.Server.Library;

public class PSMemoryCacheContainer : IPSCacheContainer
{
	private MemoryCache _cache;

	private string _name;

	public string Name => _name;

	public double ExpirationSeconds { get; set; }

	public PSMemoryCacheContainer(string name = null)
	{
		if (string.IsNullOrEmpty(name))
		{
			_cache = PSMemoryCache.Default;
			_name = "PSMemoryCacheContainer";
		}
		else
		{
			_cache = PSMemoryCache.GetNamedInstance(name);
			_name = string.Format(CultureInfo.InvariantCulture, "PSMemoryCacheContainer:{0}", new object[1] { name });
		}
		ExpirationSeconds = 10.0;
	}

	public void Set<T>(string key, T value)
	{
		_cache.Set(key, value, new CacheItemPolicy
		{
			AbsoluteExpiration = DateTime.UtcNow.AddSeconds(ExpirationSeconds)
		});
	}

	public bool TryGet<T>(string key, out T value)
	{
		object obj = _cache.Get(key);
		if (obj == null)
		{
			value = default(T);
			return _cache.Contains(key);
		}
		value = (T)obj;
		return true;
	}

	public void Invalidate(string key)
	{
		_cache.Remove(key);
	}
}
