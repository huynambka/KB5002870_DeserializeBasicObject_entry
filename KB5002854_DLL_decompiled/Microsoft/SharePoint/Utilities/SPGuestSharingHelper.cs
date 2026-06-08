using System;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class SPGuestSharingHelper
{
	internal const string LoginNamePrefix = "urn:spo:anon#";

	internal const string SharingClaimIssuerName = "tenant";

	internal const string UserClaimIssuer = "forms:membership";

	internal static string DecodeUsername(string encodedUsername)
	{
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(0u), ULSCat.msoulscat_WSS_Auth, "encodedUsername", encodedUsername);
		string text = null;
		SPClaim sPClaim = null;
		if (SPClaimEncodingManager.IsEncodedClaimUser(encodedUsername))
		{
			sPClaim = SPClaimEncodingManager.DecodeClaim(encodedUsername);
		}
		else if (SPClaimUserUtility.IsClaimUserNameSuffix(encodedUsername))
		{
			sPClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(encodedUsername);
		}
		else
		{
			text = encodedUsername;
		}
		if (text == null && sPClaim != null)
		{
			if (!SPClaimTypes.Equals(SPClaimTypes.UserLogonName, sPClaim.ClaimType))
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "DecodeUsername: Decoded the username to a claim, but it is not a UserLogonName claim.");
			}
			else if (string.IsNullOrWhiteSpace(sPClaim.Value))
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "DecodeUsername: Decoded the username to a claim, but the value is null or white space.");
			}
			else
			{
				text = sPClaim.Value;
			}
		}
		if (text == null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "DecodeUsername: Failed to decode the username, returning null.");
		}
		return text;
	}

	internal static bool IsAnonymousGuestUserClaim(SPClaim claim)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(0u), ULSCat.msoulscat_WSS_Auth, "claim", claim);
		if (SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claim.ClaimType) && IsAnonymousGuestUsername(claim.Value) && string.Equals(SPClaimValueTypes.String, claim.ValueType, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals("forms:membership", claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool IsAnonymousGuestSharingClaim(SPClaim claim)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(0u), ULSCat.msoulscat_WSS_Auth, "claim", claim);
		string a = SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, "tenant");
		if (SPClaimTypes.Equals(SPClaimTypes.Sharing, claim.ClaimType) && !string.IsNullOrWhiteSpace(claim.Value) && string.Equals(SPClaimValueTypes.String, claim.ValueType, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(a, claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool IsAnonymousGuestSharingClaim(string encodedClaim, out SPClaim claim)
	{
		SPArgumentHelper.LogAndThrowOnEmpty(TaggingUtilities.ReserveTag(0u), ULSCat.msoulscat_WSS_Auth, "encodedClaim", encodedClaim);
		claim = null;
		bool result = false;
		if (SPClaimEncodingManager.IsEncodedClaim(encodedClaim))
		{
			claim = SPClaimEncodingManager.DecodeClaim(encodedClaim);
			if (claim != null && IsAnonymousGuestSharingClaim(claim))
			{
				result = true;
			}
			else
			{
				claim = null;
				result = false;
			}
		}
		return result;
	}

	internal static bool IsAnonymousGuestSharingClaim(string encodedClaim)
	{
		SPArgumentHelper.LogAndThrowOnEmpty(TaggingUtilities.ReserveTag(0u), ULSCat.msoulscat_WSS_Auth, "encodedClaim", encodedClaim);
		SPClaim claim = null;
		return IsAnonymousGuestSharingClaim(encodedClaim, out claim);
	}

	internal static bool IsAnonymousGuestUsername(string username)
	{
		bool result = false;
		if (string.IsNullOrWhiteSpace(username))
		{
			result = false;
		}
		else
		{
			username = DecodeUsername(username);
			if (username != null)
			{
				result = username.StartsWith("urn:spo:anon#", StringComparison.OrdinalIgnoreCase);
			}
			else
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsAnonymousGuestUsername: Failed to decode the username.");
			}
		}
		return result;
	}

	internal static string GetSharingClaimValueFromUsername(string username)
	{
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(0u), ULSCat.msoulscat_WSS_Auth, "username", username);
		username = DecodeUsername(username);
		string text = string.Empty;
		if (username != null && username.StartsWith("urn:spo:anon#", StringComparison.OrdinalIgnoreCase))
		{
			text = username.Substring("urn:spo:anon#".Length);
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetSharingClaimValueFromUsername: The username is not of an anonymous guest user.");
			throw new InvalidOperationException();
		}
		return text;
	}
}
