using System;
using System.Globalization;
using System.Web;
using System.Web.Caching;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal static class ResponseCache
{
	private const string KeyFormat = "VisioResponseCache?SequenceId={0}";

	private static readonly TimeSpan cacheAge = TimeSpan.FromMinutes(1.0);

	private static Cache MemoryCache => HttpRuntime.Cache;

	public static string CreateKey(string sequenceId)
	{
		if (string.IsNullOrEmpty(sequenceId))
		{
			throw new ArgumentException(null, "sequenceId");
		}
		return string.Format(CultureInfo.InvariantCulture, "VisioResponseCache?SequenceId={0}", new object[1] { sequenceId });
	}

	public static ResponseCacheItem Get(string key)
	{
		ResponseCacheItem responseCacheItem = (ResponseCacheItem)MemoryCache.Get(key);
		if (responseCacheItem != null)
		{
			ULS.SendTraceTag(1590553u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ResponseCache.Get(Key={0}): Cache hit.", key);
		}
		else
		{
			ULS.SendTraceTag(1590554u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ResponseCache.Get(Key={0}): Cache miss.", key);
		}
		return responseCacheItem;
	}

	public static void Insert(string key, ResponseCacheItem rci)
	{
		rci.Bundle?.AddRef();
		MemoryCache.Insert(key, rci, null, DateTime.UtcNow.Add(cacheAge), Cache.NoSlidingExpiration, CacheItemPriority.AboveNormal, OnCacheItemRemoved);
		ULS.SendTraceTag(1590555u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ResponseCache.Insert(Key={0})", key);
	}

	public static void Remove(string key)
	{
		if (key != null)
		{
			MemoryCache.Remove(key);
		}
	}

	private static void OnCacheItemRemoved(string key, object value, CacheItemRemovedReason reason)
	{
		ResponseCacheItem responseCacheItem = (ResponseCacheItem)value;
		responseCacheItem.Bundle?.Release();
		ULS.SendTraceTag(1590556u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ResponseCache.OnCacheItemRemoved(Key={0}, Reason={1})", key, reason);
	}
}
