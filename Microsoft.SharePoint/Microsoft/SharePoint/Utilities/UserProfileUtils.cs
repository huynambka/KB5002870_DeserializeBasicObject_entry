using System;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200018C RID: 396
	internal static class UserProfileUtils
	{
		// Token: 0x0600177D RID: 6013 RVA: 0x00198FBC File Offset: 0x001971BC
		internal static string FormatErrorMessage(string errorBucket, string errorMessage)
		{
			return string.Format("[{0}]: {1}", errorBucket, errorMessage);
		}

		// Token: 0x0600177E RID: 6014 RVA: 0x00198FCC File Offset: 0x001971CC
		internal static string GetEveryoneInMyOrgLoginName(SPWeb web)
		{
			if (web.Site.WebApplication.UseClaimsAuthentication)
			{
				Uri uri = new Uri(web.Url);
				SPClaimProviderOperationOptions spclaimProviderOperationOptions = SPClaimProviderOperationOptions.None;
				SPAllUsersClaimArguments spallUsersClaimArguments = new SPAllUsersClaimArguments(uri, true, false);
				SPClaim spclaim = SPClaimProviderOperations.CreateClaim(uri, spclaimProviderOperationOptions, null, spallUsersClaimArguments);
				if (spclaim != null)
				{
					ULS.SendTraceTag(6890651U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Found a claim for all users except for guest users.");
					return SPClaimProviderManager.Local.EncodeClaim(spclaim);
				}
			}
			return UserProfileUtils.GetAllUsersLoginName(web);
		}

		// Token: 0x0600177F RID: 6015 RVA: 0x00199038 File Offset: 0x00197238
		internal static string GetAllUsersLoginName(SPWeb web)
		{
			string text;
			if (web.Site.WebApplication.UseClaimsAuthentication)
			{
				SPClaim spclaim = SPAllUserClaimProvider.CreateAuthenticatedUserClaim(true);
				text = SPClaimProviderManager.Local.EncodeClaim(spclaim);
			}
			else
			{
				text = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null).Translate(typeof(NTAccount)).Value;
			}
			return text;
		}

		// Token: 0x04000AE2 RID: 2786
		private const string s_errorMsgFormat = "[{0}]: {1}";
	}
}
