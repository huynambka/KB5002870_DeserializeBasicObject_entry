using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

internal static class SPSiteNGSCResourceTallyCache
{
	internal static string GetIdentityFromContext(HttpContext context)
	{
		string result = null;
		if (context != null)
		{
			SPSite contextSite = SPControl.GetContextSite(context);
			if (contextSite != null)
			{
				return GetTallyCacheIdentity(contextSite);
			}
		}
		return result;
	}

	internal static string GetTallyCacheIdentity(SPSite site)
	{
		string text = null;
		return site?.ID.ToString();
	}

	internal static void ApplyToThread(SPSite site)
	{
		string text = null;
		if (site != null)
		{
			text = GetTallyCacheIdentity(site);
		}
		if (text != null)
		{
			SPWebApplication webApplication = site.WebApplication;
			if (webApplication != null)
			{
				SPSiteNGSCResourceTrackingSettings siteResourceTrackingSettings = webApplication.SyncClientThrottlingSettings.SiteResourceTrackingSettings;
				siteResourceTrackingSettings.Cache?.ApplyToThread(text);
			}
		}
	}

	internal static void CheckAll(SPSite site)
	{
		IEnumerable<SPResourceTally> resourceTallies = GetResourceTallies(site);
		if (resourceTallies == null || resourceTallies.Count() <= 0)
		{
			return;
		}
		foreach (SPResourceTally item in resourceTallies)
		{
			item.Check(0);
		}
	}

	private static IEnumerable<SPResourceTally> GetResourceTallies(SPSite site)
	{
		string tallyCacheIdentity = GetTallyCacheIdentity(site);
		if (tallyCacheIdentity != null)
		{
			SPWebApplication webApplication = site.WebApplication;
			if (webApplication != null)
			{
				SPSiteNGSCResourceTrackingSettings siteResourceTrackingSettings = webApplication.SyncClientThrottlingSettings.SiteResourceTrackingSettings;
				SPResourceTallyCache<string> cache = siteResourceTrackingSettings.Cache;
				if (cache != null)
				{
					return cache.Get(tallyCacheIdentity);
				}
			}
		}
		return null;
	}
}
