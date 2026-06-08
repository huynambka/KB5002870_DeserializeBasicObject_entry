using System;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

internal static class SPSecurityGroupIdentifierUtility
{
	internal static bool IsClaimGroupObjectId(SPClaim claim)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(23459225u), ULSCat.msoulscat_WSS_Migrate, "claim", claim);
		return SPClaimTypes.Equals(SPClaimTypes.GroupObjectId, claim.ClaimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claim.ValueType);
	}

	internal static bool IsClaimGroupSid(SPClaim claim)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(23459226u), ULSCat.msoulscat_WSS_Migrate, "claim", claim);
		bool flag = SPClaimTypes.Equals(SPFormsClaimProvider.FormsRoleClaimType, claim.ClaimType) && SPClaimTypes.Equals(SPFormsClaimProvider.FormsRoleClaimValueType, claim.ValueType);
		if (!flag)
		{
			ULS.SendTraceTag(23459227u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "IsClaimGroupSid received a claim that is not a forms role type. Claim: '{0}'.", claim.ToString(full: true));
		}
		else
		{
			try
			{
				new SecurityIdentifier(claim.Value);
				flag = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23459228u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "IsClaimGroupSid received a forms role claim whose value is not a SID. Value: '{0}', Expected exception: '{1}'.", claim.Value, ex);
				flag = false;
			}
		}
		return flag;
	}

	internal static bool IsGroupSidClaim(string claimString)
	{
		SecurityIdentifier sid = null;
		return TryGetSecurityIdentifierFromEncodedClaim(claimString, out sid);
	}

	internal static bool TryGetSecurityIdentifierFromEncodedClaim(string resolveInput, out SecurityIdentifier sid)
	{
		bool result = false;
		sid = null;
		try
		{
			if (string.IsNullOrEmpty(resolveInput))
			{
				ULS.SendTraceTag(23459229u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetSecurityIdentifierFromEncodedClaim received a null or empty 'resolveInput'. Input: '{0}'.", resolveInput ?? "Null");
			}
			else if (!SPClaimEncodingManager.IsEncodedClaim(resolveInput))
			{
				ULS.SendTraceTag(23459230u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetSecurityIdentifierFromEncodedClaim received input that is not an encoded claim. Input: '{0}'.", resolveInput ?? "Null");
			}
			else
			{
				SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(resolveInput);
				if (sPClaim == null)
				{
					ULS.SendTraceTag(23459231u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetSecurityIdentifierFromEncodedClaim received a null decoded claim. Input: '{0}'.", resolveInput);
				}
				else if (!TryGetSecurityIdentifierFromSidString(sPClaim.Value, out sid))
				{
					ULS.SendTraceTag(23459232u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetSecurityIdentifierFromEncodedClaim received a claim a non SID value. Input: '{0}', Claim: '{1}'.", resolveInput, sPClaim.ToString(full: true));
				}
				else
				{
					ULS.SendTraceTag(23459233u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Value is a SID. SID: '{0}'.", sid.Value);
					result = true;
				}
			}
		}
		catch (Exception ex)
		{
			result = false;
			sid = null;
			ULS.SendTraceTag(23459234u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetSecurityIdentifierFromEncodedClaim fails. Exception: '{0}'.", ex);
		}
		return result;
	}

	internal static bool TryGetSecurityIdentifierFromSidString(string sidString, out SecurityIdentifier sid)
	{
		bool result = false;
		sid = null;
		try
		{
			if (string.IsNullOrEmpty(sidString))
			{
				ULS.SendTraceTag(23459235u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetSecurityIdentifierFromSidString received a null or empty 'sidString'. Input: '{0}'.", sidString ?? "Null");
			}
			else
			{
				sid = new SecurityIdentifier(sidString);
				ULS.SendTraceTag(23459264u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "String is a SID. SID: '{0}'.", sid.Value);
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			sid = null;
			ULS.SendTraceTag(23459265u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "TryGetSecurityIdentifierFromSidString receives a string that is not a SID. Only the caller knows if this is an error. Expected SID parsing exception: '{0}'.", ex);
		}
		return result;
	}
}
