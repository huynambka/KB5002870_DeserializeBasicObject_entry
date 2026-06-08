using System;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B1A RID: 6938
	internal static class SPSessionSecurityTokenExtensions
	{
		// Token: 0x06011401 RID: 70657 RVA: 0x006B1DD8 File Offset: 0x006AFFD8
		internal static Claim GetSingleClaim(this SessionSecurityToken sessionToken, string claimType)
		{
			Claim claim = null;
			if (sessionToken == null)
			{
				ULS.SendTraceTag(6113477U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Token Cache: Token is not SessionSecurityToken.");
			}
			else if (sessionToken.ClaimsPrincipal == null)
			{
				ULS.SendTraceTag(6113478U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Token Cache: Claims principal is null on session token.");
			}
			else if (sessionToken.ClaimsPrincipal.Identities == null)
			{
				ULS.SendTraceTag(6113479U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Token Cache: Claims identity is null on session token.");
			}
			else if (sessionToken.ClaimsPrincipal.Identities.Count == 0)
			{
				ULS.SendTraceTag(6113480U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Token Cache: No claims identity on session token.");
			}
			else if ((claim = sessionToken.ClaimsPrincipal.Identities[0].Claims.GetSingleClaim(claimType)) == null)
			{
				ULS.SendTraceTag(6113481U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Token Cache: No claim matching claim type. ClaimType: '{0}'.", new object[] { claimType });
			}
			else
			{
				ULS.SendTraceTag(6113482U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Token Cache: Got claim matching claim type. ClaimType: '{0}'.", new object[] { claimType });
			}
			return claim;
		}

		// Token: 0x06011402 RID: 70658 RVA: 0x006B1EE4 File Offset: 0x006B00E4
		internal static bool TryRemoveClaim(this SessionSecurityToken sessionToken, Claim claim)
		{
			bool flag = false;
			ClaimCollection claimCollection = null;
			if (claim == null)
			{
				ULS.SendTraceTag(18985824U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryRemoveClaim: Provided claim to remove is null.");
			}
			else if (!sessionToken.TryGetClaimsCollection(out claimCollection) || claimCollection == null)
			{
				ULS.SendTraceTag(18985825U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryRemoveClaim: Could not get a valid claim collection from the security token.");
			}
			else
			{
				try
				{
					claimCollection.Remove(claim);
					flag = true;
					ULS.SendTraceTag(18985826U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "TryRemoveClaim: Successfully removed claim. ClaimType: '{0}'.", new object[] { claim.ClaimType });
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18985827U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryRemoveClaim: Failed to remove claim from the collection. ClaimType: '{0}'. Exception : '{1}'.", new object[]
					{
						claim.ClaimType,
						ex.ToString()
					});
				}
			}
			return flag;
		}

		// Token: 0x06011403 RID: 70659 RVA: 0x006B1FB4 File Offset: 0x006B01B4
		internal static bool TryAddClaim(this SessionSecurityToken sessionToken, Claim claim)
		{
			bool flag = false;
			ClaimCollection claimCollection = null;
			if (claim == null)
			{
				ULS.SendTraceTag(18985856U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryAddClaim: Provided claim to remove is null.");
			}
			else if (!sessionToken.TryGetClaimsCollection(out claimCollection) || claimCollection == null)
			{
				ULS.SendTraceTag(18985857U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryAddClaim: Could not get a valid claim collection from the security token.");
			}
			else
			{
				try
				{
					claimCollection.Add(claim);
					flag = true;
					ULS.SendTraceTag(18985858U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "TryAddClaim: Successfully added claim. ClaimType: '{0}'.", new object[] { claim.ClaimType });
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18985859U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryAddClaim: Failed to add claim to the collection. ClaimType: '{0}'. Exception : '{1}'.", new object[]
					{
						claim.ClaimType,
						ex.ToString()
					});
				}
			}
			return flag;
		}

		// Token: 0x06011404 RID: 70660 RVA: 0x006B2084 File Offset: 0x006B0284
		internal static bool TryGetClaimsCollection(this SessionSecurityToken sessionToken, out ClaimCollection output)
		{
			bool flag = false;
			output = null;
			if (sessionToken == null)
			{
				ULS.SendTraceTag(18985860U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryGetClaimsCollection: Token is not SessionSecurityToken.");
			}
			else if (sessionToken.ClaimsPrincipal == null)
			{
				ULS.SendTraceTag(18985861U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryGetClaimsCollection: Claims principal is null on session token.");
			}
			else if (sessionToken.ClaimsPrincipal.Identities == null)
			{
				ULS.SendTraceTag(18985862U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryGetClaimsCollection: Claims identity is null on session token.");
			}
			else if (sessionToken.ClaimsPrincipal.Identities.Count == 0)
			{
				ULS.SendTraceTag(18985863U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryGetClaimsCollection: No claims identity on session token.");
			}
			else
			{
				ClaimCollection claims;
				output = (claims = sessionToken.ClaimsPrincipal.Identities[0].Claims);
				if (claims == null)
				{
					ULS.SendTraceTag(18985864U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryGetClaimsCollection: The claims collection is null.");
				}
				else
				{
					flag = true;
					ULS.SendTraceTag(18985865U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "TryGetClaimsCollection: The claims collection was found and is valid.");
				}
			}
			return flag;
		}
	}
}
