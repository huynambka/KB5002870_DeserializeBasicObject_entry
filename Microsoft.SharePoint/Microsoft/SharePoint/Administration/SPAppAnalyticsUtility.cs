using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000726 RID: 1830
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class SPAppAnalyticsUtility
	{
		// Token: 0x17001397 RID: 5015
		// (get) Token: 0x06004768 RID: 18280 RVA: 0x00231F71 File Offset: 0x00230171
		public static bool IsAppAnalyticsEnabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06004769 RID: 18281 RVA: 0x00231F74 File Offset: 0x00230174
		internal static void LogAppEvent(SPSite site, AppAnalyticsEventId eventId, Guid appProductId)
		{
			SPAppAnalyticsUtility.LogInstanceEvent(site, eventId, appProductId, appProductId);
		}

		// Token: 0x0600476A RID: 18282 RVA: 0x00231F80 File Offset: 0x00230180
		internal static void LogInstanceEvent(SPSite site, AppAnalyticsEventId eventId, Guid appProductId, Guid appInstanceId)
		{
			try
			{
				if (SPAppAnalyticsUtility.IsAppAnalyticsEnabled)
				{
					SPAnalyticsUsageEntry.LogAnalyticsEvent(new SPAnalyticsUsageEntry((int)eventId, appInstanceId.ToString(), site)
					{
						SiteSubscriptionId = appProductId,
						SiteId = SPAppAnalyticsUtility.GetTenantIdForUseWithECM(site),
						ScopeId = site.ID
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(901841U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Exception while logging analytics event. Suppressing to keep from raising to main functionality. Exception: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600476B RID: 18283 RVA: 0x0023200C File Offset: 0x0023020C
		internal static Guid GetTenantIdForUseWithECM(SPSite site)
		{
			if (site.SiteSubscription != null)
			{
				return site.SiteSubscription.Id;
			}
			return new Guid("{11111111-1111-1111-1111-111111111111}");
		}

		// Token: 0x04002CDA RID: 11482
		private const string classId = "SPAppAnalyticsUtility";
	}
}
