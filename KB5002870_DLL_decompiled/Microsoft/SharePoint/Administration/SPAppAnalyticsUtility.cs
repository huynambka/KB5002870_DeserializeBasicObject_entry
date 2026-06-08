using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPAppAnalyticsUtility
{
	private const string classId = "SPAppAnalyticsUtility";

	public static bool IsAppAnalyticsEnabled => true;

	internal static void LogAppEvent(SPSite site, AppAnalyticsEventId eventId, Guid appProductId)
	{
		LogInstanceEvent(site, eventId, appProductId, appProductId);
	}

	internal static void LogInstanceEvent(SPSite site, AppAnalyticsEventId eventId, Guid appProductId, Guid appInstanceId)
	{
		try
		{
			if (IsAppAnalyticsEnabled)
			{
				SPAnalyticsUsageEntry sPAnalyticsUsageEntry = new SPAnalyticsUsageEntry((int)eventId, appInstanceId.ToString(), site);
				sPAnalyticsUsageEntry.SiteSubscriptionId = appProductId;
				sPAnalyticsUsageEntry.SiteId = GetTenantIdForUseWithECM(site);
				sPAnalyticsUsageEntry.ScopeId = site.ID;
				SPAnalyticsUsageEntry.LogAnalyticsEvent(sPAnalyticsUsageEntry);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(901841u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Exception while logging analytics event. Suppressing to keep from raising to main functionality. Exception: {0}", ex.ToString());
		}
	}

	internal static Guid GetTenantIdForUseWithECM(SPSite site)
	{
		if (site.SiteSubscription != null)
		{
			return site.SiteSubscription.Id;
		}
		return new Guid("{11111111-1111-1111-1111-111111111111}");
	}
}
