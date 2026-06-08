using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Office.Web.Common;

internal static class TemplateServiceCache
{
	private static Dictionary<string, byte[]> Cache;

	private static readonly object CacheLock = new object();

	internal const int DefaultCacheDurationInMinutes = 720;

	private static DateTime CreatedUTC = DateTime.MinValue;

	internal static int DefaultMaxCacheCount = 200;

	internal const int DefaultMaxResponseSizeInKB = 100;

	internal static TimeSpan CacheDuration => TimeSpan.FromMinutes(Config.GetValue("TemplateServiceCacheDurationInMinutes", 720));

	private static bool IsExpired => DateTime.Compare(DateTime.UtcNow, CreatedUTC.Add(CacheDuration)) > 0;

	internal static int MaxCacheCount => Config.GetValue("TemplateServiceMaxCacheCount", DefaultMaxCacheCount);

	internal static int MaxCacheResponseSizeInBytes => checked(1024 * Config.GetValue("TemplateServiceCacheMaxResponseSizeInKB", 100));

	private static bool IsFull
	{
		get
		{
			if (Cache != null)
			{
				return Cache.Count >= MaxCacheCount;
			}
			return false;
		}
	}

	private static void EnsureCache()
	{
		if (IsExpired)
		{
			ResetCache();
		}
		if (Cache == null)
		{
			Cache = new Dictionary<string, byte[]>();
			CreatedUTC = DateTime.UtcNow;
		}
	}

	private static void ResetCache()
	{
		if (Cache != null)
		{
			Log.TraceTag(3974046u, (LogCategory)438, Log.Level.Info, "TemplateServiceCache.ResetCache: Resetting cache. Current count: {0}", Cache.Count);
			Cache = null;
		}
	}

	internal static string CreateCacheKey(string url, string accept)
	{
		return string.Join(",", accept, url);
	}

	internal static MemoryStream Open(string url, string accept)
	{
		lock (CacheLock)
		{
			EnsureCache();
			Log.TraceTag(3974047u, (LogCategory)438, Log.Level.Info, "TemplateServiceCache.Open: Number of items in cache: {0}", Cache.Count);
			string text = CreateCacheKey(url, accept);
			if (Cache.TryGetValue(text, out var value))
			{
				Log.TraceTag(3974048u, (LogCategory)438, Log.Level.Info, "TemplateServiceCache.Open: Response bytes found in cache. Key: {0}", text);
				return new MemoryStream(value, writable: false);
			}
			Log.TraceTag(3974049u, (LogCategory)438, Log.Level.Info, "TemplateServiceCache.Open: Response bytes not found in cache. Key: {0}", text);
			return null;
		}
	}

	internal static void Set(byte[] responseBytes, string url, string accept)
	{
		lock (CacheLock)
		{
			EnsureCache();
			string text = CreateCacheKey(url, accept);
			if (IsFull)
			{
				Log.TraceTag(3974050u, (LogCategory)438, Log.Level.Info, "TemplateServiceCache.Set: Cache has reached maximum capacity of {0} items. Not adding response bytes. Key: {1}", MaxCacheCount, text);
			}
			else if (responseBytes.Length > MaxCacheResponseSizeInBytes)
			{
				Log.TraceTag(3974051u, (LogCategory)438, Log.Level.Info, "TemplateServiceCache.Set: Response length too large: {0} bytes. Not adding response bytes. Key: {1}", responseBytes.Length, text);
			}
			else
			{
				Cache[text] = responseBytes;
				Log.TraceTag(3974080u, (LogCategory)438, Log.Level.Info, "TemplateServiceCache.Set: Added response bytes to cache. Key: {0}", text);
				Log.TraceTag(3974081u, (LogCategory)438, Log.Level.Info, "TemplateServiceCache.Set: Number of items in cache: {0}", Cache.Count);
			}
		}
	}
}
