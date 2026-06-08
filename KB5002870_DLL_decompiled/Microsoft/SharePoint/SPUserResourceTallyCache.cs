using System.Security.Principal;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

internal static class SPUserResourceTallyCache
{
	internal static string GetIdentityFromContext(HttpContext context)
	{
		string result = null;
		if (context != null)
		{
			IPrincipal user = context.User;
			if (user != null)
			{
				IIdentity identity = user.Identity;
				if (identity != null && identity.IsAuthenticated)
				{
					if (SPApplicationRequestHelper.IncomingOAuthIdentityType(context) == SPIncomingOAuthIdentityType.ApplicationOnly)
					{
						ULS.SendTraceTag(3253465u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Do not apply UserResourceTally for app only request.");
					}
					else
					{
						result = identity.Name;
					}
				}
				if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
				{
					result = null;
					ULS.SendTraceTag(22648075u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Do not apply UserResourceTally for anonymous guests.");
				}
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
				SPUserResourceTrackingSettings userResourceTrackingSettingsCore = contextWebApplication.UserResourceTrackingSettingsCore;
				userResourceTrackingSettingsCore.Cache?.ApplyToThread(identityFromContext);
				SPUserResourceTrackingSettings2 userResourceTrackingSettingsCore2 = contextWebApplication.UserResourceTrackingSettingsCore2;
				userResourceTrackingSettingsCore2.Cache?.ApplyToThread(identityFromContext);
			}
		}
	}
}
