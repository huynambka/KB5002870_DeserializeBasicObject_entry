using System;
using System.Globalization;
using System.Web;
using System.Web.Caching;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal static class DocumentCache
{
	private const string KeyFormat = "VisioDocumentCache?File={0}";

	public static readonly TimeSpan SlidingExpiration = TimeSpan.FromHours(1.0);

	private static Cache MemoryCache => HttpRuntime.Cache;

	public static string CreateKey(Uri fileUrl)
	{
		return string.Format(CultureInfo.InvariantCulture, "VisioDocumentCache?File={0}", new object[1] { fileUrl.AbsoluteUri });
	}

	public static DocumentCacheItem AddOrGetExisting(string key)
	{
		DocumentCacheItem documentCacheItem = new DocumentCacheItem(key);
		DocumentCacheItem documentCacheItem2;
		try
		{
			documentCacheItem2 = (DocumentCacheItem)MemoryCache.Add(key, documentCacheItem, null, Cache.NoAbsoluteExpiration, SlidingExpiration, CacheItemPriority.Normal, OnCacheItemRemoved);
			if (documentCacheItem2 != null)
			{
				ULS.SendTraceTag(1443590u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentCache.AddOrGetExisting(Key={0}): Item ETag={1} existing.", key, documentCacheItem2.ETag);
			}
			else
			{
				documentCacheItem2 = documentCacheItem;
				documentCacheItem = null;
				ULS.SendTraceTag(1443591u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentCache.AddOrGetExisting(Key={0}): Item ETag={1} created and added.", key, documentCacheItem2.ETag);
			}
		}
		finally
		{
			documentCacheItem?.Dispose();
		}
		return documentCacheItem2;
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
		DocumentCacheItem documentCacheItem = (DocumentCacheItem)value;
		ULS.SendTraceTag(811072u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DocumentCache.OnCacheItemRemoved(Key={0}, ETag={1}, Reason={2})", key, documentCacheItem.ETag, reason);
	}
}
