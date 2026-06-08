using System;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DED RID: 7661
	internal static class SPAppResourceTallyCache
	{
		// Token: 0x06012EBC RID: 77500 RVA: 0x00747AD0 File Offset: 0x00745CD0
		private static SPResourceTrackingSettingsWithCache SettingsFromContext(HttpContext context)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
			if (!(contextWebApplication != null))
			{
				return null;
			}
			if (!string.IsNullOrWhiteSpace(context.Request.Headers["X-MS-WF-RequestorId"]) && SPFarm.Local.FeatureDefinitions[SPWebApplication.SpoMarkerFeatureId] != null)
			{
				return contextWebApplication.WorkflowResourceTrackingSettingsCore;
			}
			return contextWebApplication.AppResourceTrackingSettingsCore;
		}

		// Token: 0x06012EBD RID: 77501 RVA: 0x00747B34 File Offset: 0x00745D34
		internal static string GetIdentityFromContext(HttpContext context)
		{
			string text = null;
			if (context != null)
			{
				SPAppRequestContext spappRequestContext = SPAppRequestContext.Current;
				if (spappRequestContext != null)
				{
					if (spappRequestContext.HasResolvedHostHeaderAppIdentifier)
					{
						text = spappRequestContext.AppIdentifier;
					}
					else
					{
						text = spappRequestContext.OriginalAppIdentifier;
					}
				}
			}
			return text;
		}

		// Token: 0x06012EBE RID: 77502 RVA: 0x00747B68 File Offset: 0x00745D68
		internal static void ApplyToThread(HttpContext context)
		{
			string identityFromContext = SPAppResourceTallyCache.GetIdentityFromContext(context);
			if (identityFromContext != null)
			{
				SPResourceTrackingSettingsWithCache spresourceTrackingSettingsWithCache = SPAppResourceTallyCache.SettingsFromContext(context);
				SPResourceTallyCache<string> cache = spresourceTrackingSettingsWithCache.Cache;
				if (cache != null)
				{
					cache.ApplyToThread(identityFromContext);
				}
			}
		}
	}
}
