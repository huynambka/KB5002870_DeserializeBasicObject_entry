using System;
using System.Collections;
using System.IO;
using System.Web.Caching;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class RenderedCacheManager
{
	internal static RenderedCacheItem Get(DiagramRequest request)
	{
		string renderedFileKey = CacheManager.GetRenderedFileKey(request);
		try
		{
			RenderedCacheItem renderedCacheItem = (RenderedCacheItem)CacheManager.VisioCache[renderedFileKey];
			if (renderedCacheItem == null)
			{
				ULS.SendTraceTag(930689335u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Rendered File Cache Miss : {0}", renderedFileKey);
			}
			else
			{
				ULS.SendTraceTag(930689387u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Rendered File Cache Hit : {0}", renderedFileKey);
			}
			return renderedCacheItem;
		}
		catch (InvalidCastException ex)
		{
			ULSEvent.eventVsrvInvalidDataTypeInRenderedCache.Send(((BaseRequestContract)request).FileUri.ToString(), ex.ToString());
			throw new FileNotFoundException();
		}
	}

	internal static void Add(DiagramRequest request, RenderedCacheItem item, int cacheAge)
	{
		string renderedFileKey = CacheManager.GetRenderedFileKey(request);
		try
		{
			CacheManager.VisioCache.Insert(renderedFileKey, item, null, DateTime.UtcNow.AddMinutes(cacheAge), Cache.NoSlidingExpiration);
			SetRenderedCollection(request, cacheAge);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(930689395u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Error adding Rendered file {0} to cache {1}", ((BaseRequestContract)request).FileUri, ex);
			throw;
		}
	}

	internal static void RemoveAll(DiagramRequest request)
	{
		string renderedCacheKey = CacheManager.GetRenderedCacheKey(request);
		try
		{
			Hashtable hashtable = (Hashtable)CacheManager.VisioCache[renderedCacheKey];
			if (hashtable == null)
			{
				return;
			}
			foreach (string key in hashtable.Keys)
			{
				CacheManager.VisioCache.Remove(key);
			}
			CacheManager.VisioCache.Remove(renderedCacheKey);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(930689654u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Error removing Rendered file {0} from cache {1}", ((BaseRequestContract)request).FileUri, ex);
			throw;
		}
	}

	private static void SetRenderedCollection(DiagramRequest request, int cacheAge)
	{
		string renderedFileKey = CacheManager.GetRenderedFileKey(request);
		string renderedCacheKey = CacheManager.GetRenderedCacheKey(request);
		Hashtable hashtable = null;
		hashtable = (Hashtable)CacheManager.VisioCache[renderedCacheKey];
		if (hashtable != null)
		{
			CacheManager.VisioCache.Remove(renderedCacheKey);
		}
		else
		{
			hashtable = new Hashtable();
		}
		if (!hashtable.ContainsKey(renderedFileKey))
		{
			hashtable.Add(renderedFileKey, renderedFileKey);
		}
		CacheManager.VisioCache.Insert(renderedCacheKey, hashtable, null, Cache.NoAbsoluteExpiration, new TimeSpan(0, cacheAge, 0));
	}
}
