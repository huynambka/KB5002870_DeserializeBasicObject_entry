using System;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E01 RID: 7681
	internal static class SPSiteSubscriptionResourceTallyCache
	{
		// Token: 0x06012F36 RID: 77622 RVA: 0x007496E0 File Offset: 0x007478E0
		internal static string GetIdentityFromContext(HttpContext context)
		{
			string text = null;
			if (context != null)
			{
				SPSite contextSite = SPControl.GetContextSite(context);
				if (contextSite != null)
				{
					SPSiteSubscriptionIdentifier spsiteSubscriptionIdentifier = ((contextSite.SiteSubscription != null) ? contextSite.SiteSubscription.Id : SPSiteSubscriptionIdentifier.Default);
					text = spsiteSubscriptionIdentifier.ToString();
				}
			}
			return text;
		}

		// Token: 0x06012F37 RID: 77623 RVA: 0x00749720 File Offset: 0x00747920
		internal static void ApplyToThread(HttpContext context)
		{
			string identityFromContext = SPSiteSubscriptionResourceTallyCache.GetIdentityFromContext(context);
			if (identityFromContext != null)
			{
				SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
				if (contextWebApplication != null)
				{
					SPSiteSubscriptionResourceTrackingSettings siteSubscriptionResourceTrackingSettingsCore = contextWebApplication.SiteSubscriptionResourceTrackingSettingsCore;
					SPResourceTallyCache<string> cache = siteSubscriptionResourceTrackingSettingsCore.Cache;
					if (cache != null)
					{
						cache.ApplyToThread(identityFromContext);
					}
				}
			}
		}
	}
}
