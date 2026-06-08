using System;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DFF RID: 7679
	internal static class SPSiteResourceTallyCache
	{
		// Token: 0x06012F2F RID: 77615 RVA: 0x0074952C File Offset: 0x0074772C
		internal static string GetIdentityFromContext(HttpContext context)
		{
			string text = null;
			if (context != null)
			{
				SPSite contextSite = SPControl.GetContextSite(context);
				if (contextSite != null)
				{
					text = contextSite.ID.ToString();
				}
			}
			return text;
		}

		// Token: 0x06012F30 RID: 77616 RVA: 0x00749560 File Offset: 0x00747760
		internal static void ApplyToThread(HttpContext context)
		{
			string identityFromContext = SPSiteResourceTallyCache.GetIdentityFromContext(context);
			if (identityFromContext != null)
			{
				SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
				if (contextWebApplication != null)
				{
					SPSiteResourceTrackingSettings siteResourceTrackingSettingsCore = contextWebApplication.SiteResourceTrackingSettingsCore;
					SPResourceTallyCache<string> cache = siteResourceTrackingSettingsCore.Cache;
					if (cache != null)
					{
						cache.ApplyToThread(identityFromContext);
					}
				}
			}
		}
	}
}
