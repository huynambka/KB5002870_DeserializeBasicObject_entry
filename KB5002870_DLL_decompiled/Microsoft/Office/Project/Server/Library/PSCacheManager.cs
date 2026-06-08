using System;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library;

public abstract class PSCacheManager<T>
{
	protected IPSCacheContainer Container { get; set; }

	public abstract string Name { get; }

	protected abstract string Key { get; }

	protected virtual bool PreventCrossRequestCaching => true;

	public T Value
	{
		get
		{
			DateTime utcNow = DateTime.UtcNow;
			string cachingKey = GetCachingKey();
			if (Container.TryGet<T>(cachingKey, out var value))
			{
				LogCacheEvent(CacheEventType.Hit, (int)(DateTime.UtcNow - utcNow).TotalMilliseconds);
				return value;
			}
			value = PopulateValue();
			Container.Set(cachingKey, value);
			LogCacheEvent(CacheEventType.Miss, (int)(DateTime.UtcNow - utcNow).TotalMilliseconds);
			return value;
		}
	}

	protected abstract T PopulateValue();

	protected virtual void LogCacheEvent(CacheEventType eventType, int durationMilliseconds)
	{
		try
		{
			PSCacheLog.WriteLog(Name, Container.Name, eventType == CacheEventType.Hit, durationMilliseconds);
		}
		catch (NullReferenceException)
		{
		}
	}

	public void Invalidate()
	{
		Container.Invalidate(GetCachingKey());
	}

	protected string GetCachingKey()
	{
		if (PreventCrossRequestCaching)
		{
			return $"{Name}:{Key}:{ULS.CorrelationGetVisibleID()}";
		}
		return $"{Name}:{Key}";
	}
}
