using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

internal static class SPSiteSubscriptionResourceTallyCache
{
	internal static string GetIdentityFromContext(HttpContext context)
	{
		string result = null;
		if (context != null)
		{
			SPSite contextSite = SPControl.GetContextSite(context);
			if (contextSite != null)
			{
				SPSiteSubscriptionIdentifier sPSiteSubscriptionIdentifier = ((contextSite.SiteSubscription != null) ? contextSite.SiteSubscription.Id : SPSiteSubscriptionIdentifier.Default);
				result = sPSiteSubscriptionIdentifier.ToString();
			}
		}
		return result;
	}

	internal static void ApplyToThread(HttpContext context)
	{
		string identityFromContext = GetIdentityFromContext(context);
		if (identityFromContext != null)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
			if (contextWebApplication != null)
			{
				SPSiteSubscriptionResourceTrackingSettings siteSubscriptionResourceTrackingSettingsCore = contextWebApplication.SiteSubscriptionResourceTrackingSettingsCore;
				siteSubscriptionResourceTrackingSettingsCore.Cache?.ApplyToThread(identityFromContext);
			}
		}
	}
}
