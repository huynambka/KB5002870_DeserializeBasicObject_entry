using System;
using System.Globalization;
using System.Runtime.Caching;
using System.Web;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA;

internal class SiteMapCacheManager
{
	internal LocalizedSiteMapInfo GetSiteMap(Guid siteId, CultureInfo culture)
	{
		ULS.SendTraceTag(5861786u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Fetching PWA site map for siteId {0}, culture {1}", siteId, culture.Name);
		if (siteId == Guid.Empty || PJContext.Current.IsCentralAdmin)
		{
			return LocalizedSiteMapInfo.EmptySiteMap;
		}
		string cacheKey = GetCacheKey(siteId);
		HttpContext current = HttpContext.Current;
		if (current != null && current.Items.Contains(cacheKey) && current.Items[cacheKey] is LocalizedSiteMapInfo result)
		{
			return result;
		}
		SiteMapDataSet siteMapDataSet = GetCacheEntry(cacheKey);
		if (siteMapDataSet == null)
		{
			ULS.SendTraceTag(1648838u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Refreshing PWA site map cache for siteId {0}", siteId);
			siteMapDataSet = PJContext.Current.PSI.PWAWebService.AdminReadSiteMapTyped();
			SetCacheEntry(cacheKey, siteMapDataSet);
		}
		LocalizedSiteMapInfo localizedSiteMapInfo = new LocalizedSiteMapInfo(siteMapDataSet.SiteMapConfig[0].WADMIN_ALWAYS_EXPAND_NAV_LINKS);
		localizedSiteMapInfo.AddEntriesFromSiteMapDataSet(siteMapDataSet.SiteMap, culture);
		if (current != null)
		{
			current.Items[cacheKey] = localizedSiteMapInfo;
		}
		return localizedSiteMapInfo;
	}

	internal void SetSiteMapVersion(Guid siteId, Guid currentVersionStamp)
	{
		string cacheKey = GetCacheKey(siteId);
		SiteMapDataSet cacheEntry = GetCacheEntry(cacheKey);
		if (cacheEntry != null && cacheEntry.SiteMapConfig[0].WADMIN_SITEMAP_CACHE_VERSION != currentVersionStamp)
		{
			RemoveCacheEntry(cacheKey);
		}
	}

	private string GetCacheKey(Guid siteId)
	{
		return string.Format(CultureInfo.InvariantCulture, "PJSITEMAP:{0}", new object[1] { siteId });
	}

	private SiteMapDataSet GetCacheEntry(string cacheKey)
	{
		object obj = PSMemoryCache.Default.Get(cacheKey);
		ULS.SendTraceTag(5861787u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.VerboseEx, "SiteMap cache {0}. key={1}", (obj != null) ? "HIT" : "MISS", cacheKey);
		return obj as SiteMapDataSet;
	}

	private void SetCacheEntry(string cacheKey, SiteMapDataSet value)
	{
		CacheItemPolicy cacheItemPolicy = new CacheItemPolicy();
		cacheItemPolicy.AbsoluteExpiration = DateTimeOffset.UtcNow.AddHours(12.0);
		CacheItemPolicy policy = cacheItemPolicy;
		PSMemoryCache.Default.Set(cacheKey, value, policy);
		if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose) && PSMemoryCache.Default.Get(cacheKey) == null)
		{
			ULS.SendTraceTag(5861788u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "SiteMap cache SET FAILURE. key={0}", cacheKey);
		}
	}

	private void RemoveCacheEntry(string cacheKey)
	{
		ULS.SendTraceTag(7348387u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Removing cache entry for key. key={0}", cacheKey);
		PSMemoryCache.Default.Remove(cacheKey);
	}
}
