using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.SecureStoreService.Server;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal static class ClaimsManager
{
	public static bool GetClaimsFromContext(out IList<SecureStoreServiceClaim> claims, out SecureStoreServiceClaim identityClaim, bool checkForSystemClaims = false)
	{
		bool result = false;
		claims = null;
		identityClaim = null;
		if (!Thread.CurrentPrincipal.Identity.IsAuthenticated)
		{
			return false;
		}
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val != null)
		{
			string userIdentifierEncodedClaim = SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim((IIdentity)val);
			SPClaim claim = SPClaimProviderManager.Local.DecodeClaim(userIdentifierEncodedClaim);
			identityClaim = new SecureStoreServiceClaim(claim);
			claims = new List<SecureStoreServiceClaim>(val.Claims.Count);
			foreach (Claim claim2 in val.Claims)
			{
				claims.Add(new SecureStoreServiceClaim(claim2));
			}
			if (checkForSystemClaims && ClaimsHelper.CheckForSystemClaims(val))
			{
				claims.Add(SecureStoreServiceClaim.SystemClaim);
			}
			result = true;
		}
		return result;
	}

	public static void GetClaimsWithValidation(out IList<SecureStoreServiceClaim> currentUserClaims, out SecureStoreServiceClaim identityClaim, bool checkForSystemClaims = false)
	{
		if (!GetClaimsFromContext(out currentUserClaims, out identityClaim, checkForSystemClaims))
		{
			ULS.SendTraceTag(1681155897u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Access Denied: ClaimsManager.GetClaimsFromContext failed");
			string errorMessage = DbErrorCode.GetErrorMessage(-2140995579, "");
			throw SecureStoreServiceException.GetFaultException((Exception)(object)new SecureStoreServiceException(errorMessage));
		}
		ULS.SendTraceTag(2425942u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Current User Identity: {0}|{1}|{2}", identityClaim.ClaimIssuer, identityClaim.ClaimType, identityClaim.ClaimValue);
	}

	public static bool ValidateClaim(SecureStoreServiceClaim claim, bool canThrow)
	{
		if (claim == null)
		{
			if (canThrow)
			{
				string message = Resources.ResourceManager.GetString("Cred_ClaimNull");
				throw new SecureStoreServiceException(message);
			}
			return false;
		}
		return true;
	}

	public static bool CurrentUserIsSystemAccount()
	{
		if (!Thread.CurrentPrincipal.Identity.IsAuthenticated)
		{
			return false;
		}
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity claimsIdentity = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		return ClaimsHelper.CheckForSystemClaims(claimsIdentity);
	}
}
