using System;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001B44 RID: 6980
	internal static class SPGuestSharingHelper
	{
		// Token: 0x06011614 RID: 71188 RVA: 0x006C4C68 File Offset: 0x006C2E68
		internal static string DecodeUsername(string encodedUsername)
		{
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(0U), ULSCat.msoulscat_WSS_Auth, "encodedUsername", encodedUsername);
			string text = null;
			SPClaim spclaim = null;
			if (SPClaimEncodingManager.IsEncodedClaimUser(encodedUsername))
			{
				spclaim = SPClaimEncodingManager.DecodeClaim(encodedUsername);
			}
			else if (SPClaimUserUtility.IsClaimUserNameSuffix(encodedUsername))
			{
				spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(encodedUsername);
			}
			else
			{
				text = encodedUsername;
			}
			if (text == null && spclaim != null)
			{
				if (!SPClaimTypes.Equals(SPClaimTypes.UserLogonName, spclaim.ClaimType))
				{
					ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "DecodeUsername: Decoded the username to a claim, but it is not a UserLogonName claim.");
				}
				else if (string.IsNullOrWhiteSpace(spclaim.Value))
				{
					ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "DecodeUsername: Decoded the username to a claim, but the value is null or white space.");
				}
				else
				{
					text = spclaim.Value;
				}
			}
			if (text == null)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "DecodeUsername: Failed to decode the username, returning null.");
			}
			return text;
		}

		// Token: 0x06011615 RID: 71189 RVA: 0x006C4D20 File Offset: 0x006C2F20
		internal static bool IsAnonymousGuestUserClaim(SPClaim claim)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(0U), ULSCat.msoulscat_WSS_Auth, "claim", claim);
			return SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claim.ClaimType) && SPGuestSharingHelper.IsAnonymousGuestUsername(claim.Value) && string.Equals(SPClaimValueTypes.String, claim.ValueType, StringComparison.OrdinalIgnoreCase) && string.Equals("forms:membership", claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06011616 RID: 71190 RVA: 0x006C4D88 File Offset: 0x006C2F88
		internal static bool IsAnonymousGuestSharingClaim(SPClaim claim)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(0U), ULSCat.msoulscat_WSS_Auth, "claim", claim);
			string text = SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, "tenant");
			return SPClaimTypes.Equals(SPClaimTypes.Sharing, claim.ClaimType) && !string.IsNullOrWhiteSpace(claim.Value) && string.Equals(SPClaimValueTypes.String, claim.ValueType, StringComparison.OrdinalIgnoreCase) && string.Equals(text, claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06011617 RID: 71191 RVA: 0x006C4DFC File Offset: 0x006C2FFC
		internal static bool IsAnonymousGuestSharingClaim(string encodedClaim, out SPClaim claim)
		{
			SPArgumentHelper.LogAndThrowOnEmpty(TaggingUtilities.ReserveTag(0U), ULSCat.msoulscat_WSS_Auth, "encodedClaim", encodedClaim);
			claim = null;
			bool flag = false;
			if (SPClaimEncodingManager.IsEncodedClaim(encodedClaim))
			{
				claim = SPClaimEncodingManager.DecodeClaim(encodedClaim);
				if (claim != null && SPGuestSharingHelper.IsAnonymousGuestSharingClaim(claim))
				{
					flag = true;
				}
				else
				{
					claim = null;
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06011618 RID: 71192 RVA: 0x006C4E4C File Offset: 0x006C304C
		internal static bool IsAnonymousGuestSharingClaim(string encodedClaim)
		{
			SPArgumentHelper.LogAndThrowOnEmpty(TaggingUtilities.ReserveTag(0U), ULSCat.msoulscat_WSS_Auth, "encodedClaim", encodedClaim);
			SPClaim spclaim = null;
			return SPGuestSharingHelper.IsAnonymousGuestSharingClaim(encodedClaim, out spclaim);
		}

		// Token: 0x06011619 RID: 71193 RVA: 0x006C4E7C File Offset: 0x006C307C
		internal static bool IsAnonymousGuestUsername(string username)
		{
			bool flag = false;
			if (string.IsNullOrWhiteSpace(username))
			{
				flag = false;
			}
			else
			{
				username = SPGuestSharingHelper.DecodeUsername(username);
				if (username != null)
				{
					flag = username.StartsWith("urn:spo:anon#", StringComparison.OrdinalIgnoreCase);
				}
				else
				{
					ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsAnonymousGuestUsername: Failed to decode the username.");
				}
			}
			return flag;
		}

		// Token: 0x0601161A RID: 71194 RVA: 0x006C4EC4 File Offset: 0x006C30C4
		internal static string GetSharingClaimValueFromUsername(string username)
		{
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(0U), ULSCat.msoulscat_WSS_Auth, "username", username);
			username = SPGuestSharingHelper.DecodeUsername(username);
			string text = string.Empty;
			if (username != null && username.StartsWith("urn:spo:anon#", StringComparison.OrdinalIgnoreCase))
			{
				text = username.Substring("urn:spo:anon#".Length);
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetSharingClaimValueFromUsername: The username is not of an anonymous guest user.");
				throw new InvalidOperationException();
			}
			return text;
		}

		// Token: 0x0400B756 RID: 46934
		internal const string LoginNamePrefix = "urn:spo:anon#";

		// Token: 0x0400B757 RID: 46935
		internal const string SharingClaimIssuerName = "tenant";

		// Token: 0x0400B758 RID: 46936
		internal const string UserClaimIssuer = "forms:membership";
	}
}
