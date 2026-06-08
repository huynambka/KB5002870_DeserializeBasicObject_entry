using System;
using System.Security.Principal;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E03 RID: 7683
	internal static class SPUserResourceTallyCache
	{
		// Token: 0x06012F3A RID: 77626 RVA: 0x00749840 File Offset: 0x00747A40
		internal static string GetIdentityFromContext(HttpContext context)
		{
			string text = null;
			if (context != null)
			{
				IPrincipal user = context.User;
				if (user != null)
				{
					IIdentity identity = user.Identity;
					if (identity != null && identity.IsAuthenticated)
					{
						bool flag = SPApplicationRequestHelper.IncomingOAuthIdentityType(context) == SPIncomingOAuthIdentityType.ApplicationOnly;
						if (flag)
						{
							ULS.SendTraceTag(3253465U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Do not apply UserResourceTally for app only request.");
						}
						else
						{
							text = identity.Name;
						}
					}
					if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
					{
						text = null;
						ULS.SendTraceTag(22648075U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Do not apply UserResourceTally for anonymous guests.");
					}
				}
			}
			return text;
		}

		// Token: 0x06012F3B RID: 77627 RVA: 0x007498BC File Offset: 0x00747ABC
		internal static void ApplyToThread(HttpContext context)
		{
			string identityFromContext = SPUserResourceTallyCache.GetIdentityFromContext(context);
			if (identityFromContext != null)
			{
				SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
				if (contextWebApplication != null)
				{
					SPUserResourceTrackingSettings userResourceTrackingSettingsCore = contextWebApplication.UserResourceTrackingSettingsCore;
					SPResourceTallyCache<string> spresourceTallyCache = userResourceTrackingSettingsCore.Cache;
					if (spresourceTallyCache != null)
					{
						spresourceTallyCache.ApplyToThread(identityFromContext);
					}
					SPUserResourceTrackingSettings2 userResourceTrackingSettingsCore2 = contextWebApplication.UserResourceTrackingSettingsCore2;
					spresourceTallyCache = userResourceTrackingSettingsCore2.Cache;
					if (spresourceTallyCache != null)
					{
						spresourceTallyCache.ApplyToThread(identityFromContext);
					}
				}
			}
		}
	}
}
