using System;
using System.Security.Principal;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

public static class SPClaimPrincipalUtility
{
	public static bool IsClaimsPrincipal(IPrincipal principal)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790528u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "principal", principal);
		SPClaimPrincipalTests tests = SPClaimPrincipalTests.ClaimsPrincipal;
		return IsClaimsPrincipal(principal, tests);
	}

	public static bool IsClaimsPrincipal(IPrincipal principal, SPClaimPrincipalTests tests)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790529u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "principal", principal);
		SPArgumentHelper.LogAndThrowOnDefaultValue(TaggingUtilities.ReserveTag(36790530u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "tests", tests);
		bool flag = false;
		return IsIdfxClaimsPrincipal(principal, tests);
	}

	private static bool IsIdfxClaimsPrincipal(IPrincipal principal, SPClaimPrincipalTests tests)
	{
		bool result = true;
		IClaimsPrincipal val = (IClaimsPrincipal)((principal is IClaimsPrincipal) ? principal : null);
		if (SPClaimPrincipalTests.ClaimsPrincipal == (tests & SPClaimPrincipalTests.ClaimsPrincipal) && val == null)
		{
			result = false;
		}
		else if (SPClaimPrincipalTests.ClaimsIdentity == (tests & SPClaimPrincipalTests.ClaimsIdentity) && principal.Identity is IClaimsIdentity)
		{
			result = false;
		}
		else if (SPClaimPrincipalTests.ClaimsIdentityCount == (tests & SPClaimPrincipalTests.ClaimsIdentityCount) && (val.Identities == null || 1 != val.Identities.Count))
		{
			result = false;
		}
		return result;
	}

	public static SPTrustedLoginProvider GetTrustedLoginProvider(IPrincipal principal)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790533u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "principal", principal);
		SPTrustedLoginProvider result = null;
		bool flag = false;
		IClaimsPrincipal val = (IClaimsPrincipal)((principal is IClaimsPrincipal) ? principal : null);
		if (val != null)
		{
			result = val.GetTrustedLoginProvider();
			flag = true;
		}
		if (!flag)
		{
			ULS.SendTraceTag(36790536u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The princiapl is not claims principal.");
			throw new ArgumentOutOfRangeException("principal");
		}
		return result;
	}
}
