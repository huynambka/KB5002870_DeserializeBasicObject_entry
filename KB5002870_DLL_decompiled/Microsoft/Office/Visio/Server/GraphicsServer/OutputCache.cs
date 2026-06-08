using System;
using System.Globalization;
using System.Threading;
using System.Web;
using System.Web.Caching;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal static class OutputCache
{
	private const string KeyFormat = "VisioOutputCache?User={0}&Page={1}&File={2}&Hc={3}";

	private static Cache MemoryCache => HttpRuntime.Cache;

	public static TimeSpan GetCacheAge(DataMode dataMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		int num = (((int)dataMode != 0) ? VisioServerContext.Default.ConfigurationManager.ServiceSettings.MinDiagramCacheAge : VisioServerContext.Default.ConfigurationManager.ServiceSettings.MaxDiagramCacheAge);
		return TimeSpan.FromMinutes(num);
	}

	public static string CreateKey(Uri fileUrl, long pageID, DataMode dataMode, HighContrastSettings hcSettings)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		string text2;
		if ((dataMode & 6) == 0)
		{
			text2 = string.Empty;
		}
		else
		{
			text2 = Thread.CurrentPrincipal.Identity.Name;
			if (string.IsNullOrEmpty(text2))
			{
				throw new InvalidOperationException();
			}
		}
		if (hcSettings != null && hcSettings.IsHighContrast)
		{
			text = hcSettings.BackgroundColor + hcSettings.ForegroundColor;
		}
		return string.Format(CultureInfo.InvariantCulture, "VisioOutputCache?User={0}&Page={1}&File={2}&Hc={3}", text2, pageID, fileUrl.AbsoluteUri, text);
	}

	public static OutputCacheItem AddOrGetExisting(string key, TimeSpan cacheAge)
	{
		OutputCacheItem outputCacheItem2;
		if (!cacheAge.Equals(TimeSpan.Zero))
		{
			OutputCacheItem outputCacheItem = new OutputCacheItem(key);
			outputCacheItem2 = (OutputCacheItem)MemoryCache.Add(key, outputCacheItem, null, DateTime.UtcNow.Add(cacheAge), Cache.NoSlidingExpiration, CacheItemPriority.Normal, OnCacheItemRemoved);
			if (outputCacheItem2 != null)
			{
				ULS.SendTraceTag(1443618u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "OutputCache.AddOrGetExisting(Key={0}, CacheAge={1}): Item ETag={2} existing.", key, cacheAge, outputCacheItem2.ETag);
			}
			else
			{
				outputCacheItem2 = outputCacheItem;
				ULS.SendTraceTag(1443619u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "OutputCache.AddOrGetExisting(Key={0}, CacheAge={1}): Item ETag={2} created and added.", key, cacheAge, outputCacheItem2.ETag);
			}
		}
		else
		{
			outputCacheItem2 = new OutputCacheItem(null);
			ULS.SendTraceTag(1443648u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "OutputCache.AddOrGetExisting(Key={0}, CacheAge={1}): Item ETag={2} created.", key, cacheAge, outputCacheItem2.ETag);
		}
		return outputCacheItem2;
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
		OutputCacheItem outputCacheItem = (OutputCacheItem)value;
		ULS.SendTraceTag(811085u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "OutputCache.OnCacheItemRemoved(Key={0}, ETag={1}, Reason={2})", key, outputCacheItem.ETag, reason);
	}
}
