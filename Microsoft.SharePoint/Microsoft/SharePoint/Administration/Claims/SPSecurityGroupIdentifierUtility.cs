using System;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001DCA RID: 7626
	internal static class SPSecurityGroupIdentifierUtility
	{
		// Token: 0x06012DA8 RID: 77224 RVA: 0x0073F578 File Offset: 0x0073D778
		internal static bool IsClaimGroupObjectId(SPClaim claim)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(23459225U), ULSCat.msoulscat_WSS_Migrate, "claim", claim);
			return SPClaimTypes.Equals(SPClaimTypes.GroupObjectId, claim.ClaimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claim.ValueType);
		}

		// Token: 0x06012DA9 RID: 77225 RVA: 0x0073F5C8 File Offset: 0x0073D7C8
		internal static bool IsClaimGroupSid(SPClaim claim)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(23459226U), ULSCat.msoulscat_WSS_Migrate, "claim", claim);
			bool flag = SPClaimTypes.Equals(SPFormsClaimProvider.FormsRoleClaimType, claim.ClaimType) && SPClaimTypes.Equals(SPFormsClaimProvider.FormsRoleClaimValueType, claim.ValueType);
			if (!flag)
			{
				ULS.SendTraceTag(23459227U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "IsClaimGroupSid received a claim that is not a forms role type. Claim: '{0}'.", new object[] { claim.ToString(true) });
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
					ULS.SendTraceTag(23459228U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "IsClaimGroupSid received a forms role claim whose value is not a SID. Value: '{0}', Expected exception: '{1}'.", new object[] { claim.Value, ex });
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06012DAA RID: 77226 RVA: 0x0073F694 File Offset: 0x0073D894
		internal static bool IsGroupSidClaim(string claimString)
		{
			SecurityIdentifier securityIdentifier = null;
			return SPSecurityGroupIdentifierUtility.TryGetSecurityIdentifierFromEncodedClaim(claimString, out securityIdentifier);
		}

		// Token: 0x06012DAB RID: 77227 RVA: 0x0073F6B0 File Offset: 0x0073D8B0
		internal static bool TryGetSecurityIdentifierFromEncodedClaim(string resolveInput, out SecurityIdentifier sid)
		{
			bool flag = false;
			sid = null;
			try
			{
				if (string.IsNullOrEmpty(resolveInput))
				{
					ULS.SendTraceTag(23459229U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetSecurityIdentifierFromEncodedClaim received a null or empty 'resolveInput'. Input: '{0}'.", new object[] { resolveInput ?? "Null" });
				}
				else if (!SPClaimEncodingManager.IsEncodedClaim(resolveInput))
				{
					ULS.SendTraceTag(23459230U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetSecurityIdentifierFromEncodedClaim received input that is not an encoded claim. Input: '{0}'.", new object[] { resolveInput ?? "Null" });
				}
				else
				{
					SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(resolveInput);
					if (spclaim == null)
					{
						ULS.SendTraceTag(23459231U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetSecurityIdentifierFromEncodedClaim received a null decoded claim. Input: '{0}'.", new object[] { resolveInput });
					}
					else if (!SPSecurityGroupIdentifierUtility.TryGetSecurityIdentifierFromSidString(spclaim.Value, out sid))
					{
						ULS.SendTraceTag(23459232U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetSecurityIdentifierFromEncodedClaim received a claim a non SID value. Input: '{0}', Claim: '{1}'.", new object[]
						{
							resolveInput,
							spclaim.ToString(true)
						});
					}
					else
					{
						ULS.SendTraceTag(23459233U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Value is a SID. SID: '{0}'.", new object[] { sid.Value });
						flag = true;
					}
				}
			}
			catch (Exception ex)
			{
				flag = false;
				sid = null;
				ULS.SendTraceTag(23459234U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetSecurityIdentifierFromEncodedClaim fails. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x06012DAC RID: 77228 RVA: 0x0073F820 File Offset: 0x0073DA20
		internal static bool TryGetSecurityIdentifierFromSidString(string sidString, out SecurityIdentifier sid)
		{
			bool flag = false;
			sid = null;
			try
			{
				if (string.IsNullOrEmpty(sidString))
				{
					ULS.SendTraceTag(23459235U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetSecurityIdentifierFromSidString received a null or empty 'sidString'. Input: '{0}'.", new object[] { sidString ?? "Null" });
				}
				else
				{
					sid = new SecurityIdentifier(sidString);
					ULS.SendTraceTag(23459264U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "String is a SID. SID: '{0}'.", new object[] { sid.Value });
					flag = true;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				sid = null;
				ULS.SendTraceTag(23459265U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "TryGetSecurityIdentifierFromSidString receives a string that is not a SID. Only the caller knows if this is an error. Expected SID parsing exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}
	}
}
