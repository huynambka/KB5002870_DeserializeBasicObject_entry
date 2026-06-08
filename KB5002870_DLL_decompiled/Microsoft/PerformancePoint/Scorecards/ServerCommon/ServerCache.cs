using System;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Caching;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

[Serializable]
public class ServerCache : ICache
{
	private class Entry
	{
		public int hitcount;

		public object value;

		private DateTime expiration;

		public Entry(object value, DateTime absoluteExpiration)
		{
			this.value = value;
			expiration = absoluteExpiration;
			hitcount = 1;
		}

		public bool isExpired()
		{
			return DateTime.UtcNow >= expiration;
		}
	}

	private static readonly object PendingMarker = new object();

	private static readonly object NullMarker = new object();

	public object Get(string key)
	{
		int hitcount;
		return Get(key, out hitcount);
	}

	public object Get(string key, out int hitcount)
	{
		hitcount = 1;
		if (!(HttpRuntime.Cache.Get(key) is Entry entry))
		{
			return null;
		}
		hitcount = ++entry.hitcount;
		if (entry.value == PendingMarker)
		{
			return null;
		}
		if (entry.value == NullMarker)
		{
			return null;
		}
		if (entry.isExpired())
		{
			entry.value = NullMarker;
			return null;
		}
		return entry.value;
	}

	public object GetWaitPending(string key)
	{
		int hitcount;
		return GetWaitPending(key, out hitcount);
	}

	public object GetWaitPending(string key, out int hitcount)
	{
		hitcount = 1;
		Entry entry = HttpRuntime.Cache.Get(key) as Entry;
		if (entry == null)
		{
			return null;
		}
		hitcount = ++entry.hitcount;
		while (entry != null && entry.value == PendingMarker)
		{
			Thread.Sleep(1000);
			entry = HttpRuntime.Cache.Get(key) as Entry;
		}
		if (entry == null)
		{
			return null;
		}
		if (entry.value == NullMarker)
		{
			return null;
		}
		if (entry.isExpired())
		{
			entry.value = NullMarker;
			return null;
		}
		return entry.value;
	}

	public static string HashCacheKey(string rawCacheKey)
	{
		return rawCacheKey?.GetHashCode().ToString("X", CultureInfo.InvariantCulture);
	}

	public void SetPending(string key)
	{
		if (key == null || key.Trim().Length == 0)
		{
			throw new ArgumentException(ClientResources.GetString("ErrorCode_InvalidCacheKey"));
		}
		Entry entry = HttpRuntime.Cache.Get(key) as Entry;
		if (entry == null || entry.isExpired() || entry.value == NullMarker)
		{
			DateTime absoluteExpiration = DateTime.UtcNow + TimeSpan.FromSeconds(30.0);
			Entry entry2 = new Entry(PendingMarker, DateTime.MinValue);
			if (entry != null)
			{
				entry2.hitcount = entry.hitcount;
			}
			HttpRuntime.Cache.Insert(key, entry2, null, absoluteExpiration, Cache.NoSlidingExpiration);
		}
	}

	public void KillPending(string key)
	{
		if (key != null && HttpRuntime.Cache.Get(key) is Entry entry && entry.value == PendingMarker)
		{
			Remove(key);
		}
	}

	public void Set(string key, object obj, TimeSpan timeSpan)
	{
		if (timeSpan <= TimeSpan.Zero)
		{
			Set(key, obj, DateTime.MinValue, 0);
		}
		else
		{
			Set(key, obj, DateTime.UtcNow + timeSpan, 0);
		}
	}

	public void Set(string key, object obj, DateTime expiration)
	{
		Set(key, obj, expiration, 0);
	}

	public void Set(string key, object obj, DateTime expiration, int storageThreshold)
	{
		if (key == null || key.Trim().Length == 0)
		{
			throw new ArgumentException(ClientResources.GetString("ErrorCode_InvalidCacheKey"));
		}
		if (expiration == DateTime.MinValue)
		{
			HttpRuntime.Cache.Remove(key);
			return;
		}
		if (obj == null)
		{
			obj = NullMarker;
		}
		Entry entry = new Entry(obj, expiration);
		if (HttpRuntime.Cache.Get(key) is Entry entry2)
		{
			entry.hitcount = entry2.hitcount;
		}
		if (entry.hitcount < storageThreshold)
		{
			entry.value = NullMarker;
		}
		HttpRuntime.Cache.Insert(key, entry, null, expiration, Cache.NoSlidingExpiration);
	}

	public void Remove(string key)
	{
		HttpRuntime.Cache.Remove(key);
	}

	public string CreateCacheKey(ServerCacheObjectType objectType, string objectName, string objectVersion, string userName, string dataTimestamp, string customKey)
	{
		StringBuilder stringBuilder = new StringBuilder(objectType.ToString());
		stringBuilder.Append('_');
		if (!string.IsNullOrEmpty(objectName))
		{
			stringBuilder.Append(objectName);
		}
		stringBuilder.Append('_');
		if (!string.IsNullOrEmpty(objectVersion))
		{
			stringBuilder.Append(objectVersion);
		}
		stringBuilder.Append('_');
		if (!string.IsNullOrEmpty(userName))
		{
			stringBuilder.Append(userName);
		}
		stringBuilder.Append('_');
		if (!string.IsNullOrEmpty(dataTimestamp))
		{
			stringBuilder.Append(dataTimestamp);
		}
		stringBuilder.Append('_');
		switch (objectType)
		{
		case ServerCacheObjectType.FirstClassObject:
		case ServerCacheObjectType.DataResult:
		case ServerCacheObjectType.MetaDataResult:
		case ServerCacheObjectType.RenderedResult:
			stringBuilder.Append(Thread.CurrentThread.CurrentUICulture.LCID);
			stringBuilder.Append('_');
			stringBuilder.Append(Thread.CurrentThread.CurrentCulture.LCID);
			break;
		}
		stringBuilder.Append('_');
		if (!string.IsNullOrEmpty(customKey))
		{
			stringBuilder.Append(customKey);
		}
		string rawCacheKey = stringBuilder.ToString();
		return HashCacheKey(rawCacheKey);
	}

	public string CreateCacheKey(ServerCacheObjectType objectType, RepositoryLocation elementLoc, ElementVersion elementVersion, string userName, string dataTimestamp, string customKey)
	{
		string objectName = ((elementLoc == null) ? "" : ((object)elementLoc).ToString());
		string objectVersion = ((elementVersion == null) ? "" : ((object)elementVersion).ToString());
		return CreateCacheKey(objectType, objectName, objectVersion, userName, dataTimestamp, customKey);
	}
}
