using System;
using System.IO;
using System.Web.Caching;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class PublishedFileCacheManager
{
	internal static PublishedFileCacheItem Get(DiagramRequest request)
	{
		string publishedFileKey = CacheManager.GetPublishedFileKey(request);
		try
		{
			PublishedFileCacheItem publishedFileCacheItem = (PublishedFileCacheItem)CacheManager.VisioCache[publishedFileKey];
			if (publishedFileCacheItem == null)
			{
				ULS.SendTraceTag(930642543u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Published File Cache Miss : {0}", publishedFileKey);
			}
			else
			{
				ULS.SendTraceTag(930689073u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Published File Cache Hit : {0}", publishedFileKey);
			}
			return publishedFileCacheItem;
		}
		catch (InvalidCastException ex)
		{
			ULSEvent.eventVsrvInvalidDataTypeInPublishedCache.Send(((BaseRequestContract)request).FileUri.ToString(), ex.ToString());
			throw new FileNotFoundException();
		}
	}

	internal static void Add(DiagramRequest request, PublishedFileCacheItem item)
	{
		string publishedFileKey = CacheManager.GetPublishedFileKey(request);
		try
		{
			CacheManager.VisioCache.Insert(publishedFileKey, item, null, Cache.NoAbsoluteExpiration, new TimeSpan(1, 0, 0));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(930689077u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Error adding Published file {0} to cache {1}", ((BaseRequestContract)request).FileUri, ex);
			throw;
		}
	}

	internal static void Remove(DiagramRequest request)
	{
		string publishedFileKey = CacheManager.GetPublishedFileKey(request);
		try
		{
			CacheManager.VisioCache.Remove(publishedFileKey);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(930689141u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Error removing published file {0} from cache {1}", ((BaseRequestContract)request).FileUri, ex);
			throw;
		}
	}
}
