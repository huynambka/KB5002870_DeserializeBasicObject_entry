using System;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class UserProfileUtils
{
	private const string s_errorMsgFormat = "[{0}]: {1}";

	internal static string FormatErrorMessage(string errorBucket, string errorMessage)
	{
		return $"[{errorBucket}]: {errorMessage}";
	}

	internal static string GetEveryoneInMyOrgLoginName(SPWeb web)
	{
		if (web.Site.WebApplication.UseClaimsAuthentication)
		{
			Uri context = new Uri(web.Url);
			SPClaimProviderOperationOptions mode = SPClaimProviderOperationOptions.None;
			SPAllUsersClaimArguments arguments = new SPAllUsersClaimArguments(context, authenticatedUsers: true, includeShareByEmailGuestUsers: false);
			SPClaim sPClaim = SPClaimProviderOperations.CreateClaim(context, mode, null, arguments);
			if (sPClaim != null)
			{
				ULS.SendTraceTag(6890651u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Found a claim for all users except for guest users.");
				return SPClaimProviderManager.Local.EncodeClaim(sPClaim);
			}
		}
		return GetAllUsersLoginName(web);
	}

	internal static string GetAllUsersLoginName(SPWeb web)
	{
		if (web.Site.WebApplication.UseClaimsAuthentication)
		{
			SPClaim claim = SPAllUserClaimProvider.CreateAuthenticatedUserClaim(authenticated: true);
			return SPClaimProviderManager.Local.EncodeClaim(claim);
		}
		return new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null).Translate(typeof(NTAccount)).Value;
	}
}
