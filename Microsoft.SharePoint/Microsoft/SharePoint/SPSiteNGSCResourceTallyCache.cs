using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E00 RID: 7680
	internal static class SPSiteNGSCResourceTallyCache
	{
		// Token: 0x06012F31 RID: 77617 RVA: 0x007495A0 File Offset: 0x007477A0
		internal static string GetIdentityFromContext(HttpContext context)
		{
			string text = null;
			if (context != null)
			{
				SPSite contextSite = SPControl.GetContextSite(context);
				if (contextSite != null)
				{
					return SPSiteNGSCResourceTallyCache.GetTallyCacheIdentity(contextSite);
				}
			}
			return text;
		}

		// Token: 0x06012F32 RID: 77618 RVA: 0x007495C4 File Offset: 0x007477C4
		internal static string GetTallyCacheIdentity(SPSite site)
		{
			if (site != null)
			{
				return site.ID.ToString();
			}
			return null;
		}

		// Token: 0x06012F33 RID: 77619 RVA: 0x007495F0 File Offset: 0x007477F0
		internal static void ApplyToThread(SPSite site)
		{
			string text = null;
			if (site != null)
			{
				text = SPSiteNGSCResourceTallyCache.GetTallyCacheIdentity(site);
			}
			if (text != null)
			{
				SPWebApplication webApplication = site.WebApplication;
				if (webApplication != null)
				{
					SPSiteNGSCResourceTrackingSettings siteResourceTrackingSettings = webApplication.SyncClientThrottlingSettings.SiteResourceTrackingSettings;
					SPResourceTallyCache<string> cache = siteResourceTrackingSettings.Cache;
					if (cache != null)
					{
						cache.ApplyToThread(text);
					}
				}
			}
		}

		// Token: 0x06012F34 RID: 77620 RVA: 0x0074963C File Offset: 0x0074783C
		internal static void CheckAll(SPSite site)
		{
			IEnumerable<SPResourceTally> resourceTallies = SPSiteNGSCResourceTallyCache.GetResourceTallies(site);
			if (resourceTallies != null && resourceTallies.Count<SPResourceTally>() > 0)
			{
				foreach (SPResourceTally spresourceTally in resourceTallies)
				{
					spresourceTally.Check(0, null);
				}
			}
		}

		// Token: 0x06012F35 RID: 77621 RVA: 0x00749698 File Offset: 0x00747898
		private static IEnumerable<SPResourceTally> GetResourceTallies(SPSite site)
		{
			string tallyCacheIdentity = SPSiteNGSCResourceTallyCache.GetTallyCacheIdentity(site);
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
}
