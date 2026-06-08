using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

internal static class SPSiteResourceTallyCache
{
	internal static string GetIdentityFromContext(HttpContext context)
	{
		string result = null;
		if (context != null)
		{
			SPSite contextSite = SPControl.GetContextSite(context);
			if (contextSite != null)
			{
				result = contextSite.ID.ToString();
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
				SPSiteResourceTrackingSettings siteResourceTrackingSettingsCore = contextWebApplication.SiteResourceTrackingSettingsCore;
				siteResourceTrackingSettingsCore.Cache?.ApplyToThread(identityFromContext);
			}
		}
	}
}
