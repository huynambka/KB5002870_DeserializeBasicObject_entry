using System;
using System.IO;
using System.Web.Caching;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class ODCCacheManager
{
	internal static ODCCacheItem Get(string odcFileUrl)
	{
		if (string.IsNullOrEmpty(odcFileUrl))
		{
			ULS.SendTraceTag(926364271u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "ODC file path {0} is invalid", odcFileUrl);
			throw new ArgumentException("ODC File Url is invalid or unspecified");
		}
		string oDCKey = CacheManager.GetODCKey(odcFileUrl);
		try
		{
			ODCCacheItem oDCCacheItem = (ODCCacheItem)CacheManager.VisioCache[oDCKey];
			if (oDCCacheItem == null)
			{
				ULS.SendTraceTag(926364272u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ODC File Cache Miss : {0}", oDCKey);
			}
			else
			{
				ULS.SendTraceTag(926364273u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "ODC File Cache Hit : {0}", oDCKey);
			}
			return oDCCacheItem;
		}
		catch (InvalidCastException ex)
		{
			ULSEvent.eventVsrvInvalidDataTypeInODCCache.Send(odcFileUrl, ex.ToString());
			throw new FileNotFoundException();
		}
	}

	internal static void Add(string odcFileUrl, ODCCacheItem item)
	{
		string oDCKey = CacheManager.GetODCKey(odcFileUrl);
		try
		{
			CacheManager.VisioCache.Insert(oDCKey, item, null, DateTime.UtcNow.AddHours(1.0), Cache.NoSlidingExpiration);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926364275u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Error adding ODC file {0} to cache {1}", odcFileUrl, ex);
			throw;
		}
	}

	internal static void Remove(string odcFileUrl)
	{
		string oDCKey = CacheManager.GetODCKey(odcFileUrl);
		try
		{
			CacheManager.VisioCache.Remove(oDCKey);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926364276u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Error removing odc file {0} from cache {1}", odcFileUrl, ex);
			throw;
		}
	}
}
