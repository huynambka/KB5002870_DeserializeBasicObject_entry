using System;
using System.Collections;
using System.IO;
using System.Web.Caching;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class RenderedImageCacheManager
{
	internal static RenderedImageCacheItem Get(DiagramRequest request)
	{
		string renderedImageFileKey = CacheManager.GetRenderedImageFileKey(request);
		try
		{
			RenderedImageCacheItem renderedImageCacheItem = (RenderedImageCacheItem)CacheManager.VisioCache[renderedImageFileKey];
			if (renderedImageCacheItem == null)
			{
				ULS.SendTraceTag(1634891058u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Rendered Image File Cache Miss : {0}", renderedImageFileKey);
			}
			else
			{
				ULS.SendTraceTag(1634891059u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Rendered Image File Cache Hit : {0}", renderedImageFileKey);
			}
			return renderedImageCacheItem;
		}
		catch (InvalidCastException ex)
		{
			ULSEvent.eventVsrvInvalidDataTypeInRenderedCache.Send(((BaseRequestContract)request).FileUri.ToString(), ex.ToString());
			throw new FileNotFoundException();
		}
	}

	internal static void Add(DiagramRequest request, RenderedImageCacheItem item, int cacheAge)
	{
		string renderedImageFileKey = CacheManager.GetRenderedImageFileKey(request);
		try
		{
			CacheManager.VisioCache.Insert(renderedImageFileKey, item, null, DateTime.UtcNow.AddMinutes(cacheAge), Cache.NoSlidingExpiration);
			SetRenderedCollection(request, cacheAge);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1634891061u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Error adding Rendered file {0} to cache {1}", ((BaseRequestContract)request).FileUri, ex);
			throw;
		}
	}

	internal static void RemoveAll(DiagramRequest request)
	{
		string renderedImageCacheKey = CacheManager.GetRenderedImageCacheKey(request);
		try
		{
			Hashtable hashtable = (Hashtable)CacheManager.VisioCache[renderedImageCacheKey];
			if (hashtable == null)
			{
				return;
			}
			foreach (string key in hashtable.Keys)
			{
				CacheManager.VisioCache.Remove(key);
			}
			CacheManager.VisioCache.Remove(renderedImageCacheKey);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1634891062u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Error removing Rendered file {0} from cache {1}", ((BaseRequestContract)request).FileUri, ex);
			throw;
		}
	}

	private static void SetRenderedCollection(DiagramRequest request, int cacheAge)
	{
		string renderedImageFileKey = CacheManager.GetRenderedImageFileKey(request);
		string renderedImageCacheKey = CacheManager.GetRenderedImageCacheKey(request);
		Hashtable hashtable = null;
		hashtable = (Hashtable)CacheManager.VisioCache[renderedImageCacheKey];
		if (hashtable != null)
		{
			CacheManager.VisioCache.Remove(renderedImageCacheKey);
		}
		else
		{
			hashtable = new Hashtable();
		}
		if (!hashtable.ContainsKey(renderedImageFileKey))
		{
			hashtable.Add(renderedImageFileKey, renderedImageFileKey);
		}
		CacheManager.VisioCache.Insert(renderedImageCacheKey, hashtable, null, Cache.NoAbsoluteExpiration, new TimeSpan(0, cacheAge, 0));
	}
}
