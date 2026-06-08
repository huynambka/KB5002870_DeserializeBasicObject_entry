using System;
using System.Security.Principal;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

public static class SPClaimIdentityUtility
{
	public static bool IsClaimsIdentity(IIdentity identity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790477u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "identity", identity);
		bool flag = false;
		SPClaimIdentityTests tests = SPClaimIdentityTests.ClaimsIdentity;
		return IsClaimsIdentity(identity, tests);
	}

	public static bool IsClaimsIdentity(IIdentity identity, SPClaimIdentityTests tests)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790478u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "identity", identity);
		SPArgumentHelper.LogAndThrowOnDefaultValue(TaggingUtilities.ReserveTag(36790479u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "tests", tests);
		bool flag = false;
		return IsIdfxClaimsIdentity(identity, tests);
	}

	private static bool IsIdfxClaimsIdentity(IIdentity identity, SPClaimIdentityTests tests)
	{
		bool result = true;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (SPClaimIdentityTests.ClaimsIdentity == (tests & SPClaimIdentityTests.ClaimsIdentity) && val == null)
		{
			result = false;
		}
		else if (SPClaimIdentityTests.ClaimsCount == (tests & SPClaimIdentityTests.ClaimsCount) && (val.Claims == null || val.Claims.Count == 0))
		{
			result = false;
		}
		else if (SPClaimIdentityTests.BootstrapToken == (tests & SPClaimIdentityTests.BootstrapToken) && val.BootstrapToken == null)
		{
			result = false;
		}
		else if (SPClaimIdentityTests.LocallyIssued == (tests & SPClaimIdentityTests.LocallyIssued) && !string.Equals(val.Claims[0].Issuer, "SharePoint", StringComparison.OrdinalIgnoreCase))
		{
			result = true;
		}
		return result;
	}

	public static string GetDisplayName(IIdentity identity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790482u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "identity", identity);
		string result = null;
		bool flag = false;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val != null)
		{
			result = val.GetDisplayName();
			flag = true;
		}
		if (!flag)
		{
			result = identity.Name;
		}
		return result;
	}

	public static SPTrustedLoginProvider GetTrustedLoginProvider(IIdentity identity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790485u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "identity", identity);
		SPTrustedLoginProvider result = null;
		bool flag = false;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val != null)
		{
			result = val.GetTrustedLoginProvider();
			flag = true;
		}
		if (!flag)
		{
			ULS.SendTraceTag(36790488u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The identity is not claims identity.");
			throw new ArgumentOutOfRangeException("identity");
		}
		return result;
	}

	public static string GetSingleClaimValue(IIdentity identity, string claimType)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790489u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "identity", identity);
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(36790490u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimType", claimType);
		string result = null;
		bool flag = false;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val != null)
		{
			if (val.Claims != null)
			{
				Claim singleClaim = val.Claims.GetSingleClaim(claimType);
				if (singleClaim != null)
				{
					result = singleClaim.Value;
				}
			}
			flag = true;
		}
		if (!flag)
		{
			ULS.SendTraceTag(36790493u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The identity is not claims identity.");
			throw new ArgumentOutOfRangeException("identity");
		}
		return result;
	}

	public static string GetSingleClaimValue(IIdentity identity, string claimType, string originalIssuer)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790494u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "identity", identity);
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(36790495u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimType", claimType);
		string result = null;
		bool flag = false;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val != null)
		{
			if (val.Claims != null)
			{
				Claim singleClaim = val.Claims.GetSingleClaim(claimType, originalIssuer);
				if (singleClaim != null)
				{
					result = singleClaim.Value;
				}
			}
			flag = true;
		}
		if (!flag)
		{
			ULS.SendTraceTag(36790498u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The identity is not claims identity.");
			throw new ArgumentOutOfRangeException("identity");
		}
		return result;
	}

	public static bool IsClaimsWindowsUser(IIdentity identity)
	{
		bool flag = false;
		if (!IsClaimsIdentity(identity, SPClaimIdentityTests.LocallyIssued))
		{
			return false;
		}
		string singleClaimValue = GetSingleClaimValue(identity, SPClaimTypes.IdentityProvider);
		if (singleClaimValue == null)
		{
			ULS.SendTraceTag(36790499u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The identity does not have an identity provider claim.");
			return false;
		}
		return SPClaim.EqualClaimValues(singleClaimValue, SPIdentityProviderTypes.Windows);
	}
}
