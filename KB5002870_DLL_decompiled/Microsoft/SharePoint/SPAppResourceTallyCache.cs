using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

internal static class SPAppResourceTallyCache
{
	private static SPResourceTrackingSettingsWithCache SettingsFromContext(HttpContext context)
	{
		SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
		if (contextWebApplication != null)
		{
			if (!string.IsNullOrWhiteSpace(context.Request.Headers["X-MS-WF-RequestorId"]) && SPFarm.Local.FeatureDefinitions[SPWebApplication.SpoMarkerFeatureId] != null)
			{
				return contextWebApplication.WorkflowResourceTrackingSettingsCore;
			}
			return contextWebApplication.AppResourceTrackingSettingsCore;
		}
		return null;
	}

	internal static string GetIdentityFromContext(HttpContext context)
	{
		string result = null;
		if (context != null)
		{
			SPAppRequestContext current = SPAppRequestContext.Current;
			if (current != null)
			{
				result = ((!current.HasResolvedHostHeaderAppIdentifier) ? current.OriginalAppIdentifier : current.AppIdentifier);
			}
		}
		return result;
	}

	internal static void ApplyToThread(HttpContext context)
	{
		string identityFromContext = GetIdentityFromContext(context);
		if (identityFromContext != null)
		{
			SPResourceTrackingSettingsWithCache sPResourceTrackingSettingsWithCache = SettingsFromContext(context);
			sPResourceTrackingSettingsWithCache.Cache?.ApplyToThread(identityFromContext);
		}
	}
}
