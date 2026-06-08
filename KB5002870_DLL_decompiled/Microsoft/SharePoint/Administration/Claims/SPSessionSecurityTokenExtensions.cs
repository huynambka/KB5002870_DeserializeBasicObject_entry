using System;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims;

internal static class SPSessionSecurityTokenExtensions
{
	internal static Claim GetSingleClaim(this SessionSecurityToken sessionToken, string claimType)
	{
		Claim result = null;
		if (sessionToken == null)
		{
			ULS.SendTraceTag(6113477u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Token Cache: Token is not SessionSecurityToken.");
		}
		else if (sessionToken.ClaimsPrincipal == null)
		{
			ULS.SendTraceTag(6113478u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Token Cache: Claims principal is null on session token.");
		}
		else if (sessionToken.ClaimsPrincipal.Identities == null)
		{
			ULS.SendTraceTag(6113479u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Token Cache: Claims identity is null on session token.");
		}
		else if (sessionToken.ClaimsPrincipal.Identities.Count == 0)
		{
			ULS.SendTraceTag(6113480u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Token Cache: No claims identity on session token.");
		}
		else if ((result = sessionToken.ClaimsPrincipal.Identities[0].Claims.GetSingleClaim(claimType)) == null)
		{
			ULS.SendTraceTag(6113481u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Token Cache: No claim matching claim type. ClaimType: '{0}'.", claimType);
		}
		else
		{
			ULS.SendTraceTag(6113482u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Token Cache: Got claim matching claim type. ClaimType: '{0}'.", claimType);
		}
		return result;
	}

	internal static bool TryRemoveClaim(this SessionSecurityToken sessionToken, Claim claim)
	{
		bool result = false;
		ClaimCollection output = null;
		if (claim == null)
		{
			ULS.SendTraceTag(18985824u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryRemoveClaim: Provided claim to remove is null.");
		}
		else if (!sessionToken.TryGetClaimsCollection(out output) || output == null)
		{
			ULS.SendTraceTag(18985825u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryRemoveClaim: Could not get a valid claim collection from the security token.");
		}
		else
		{
			try
			{
				output.Remove(claim);
				result = true;
				ULS.SendTraceTag(18985826u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "TryRemoveClaim: Successfully removed claim. ClaimType: '{0}'.", claim.ClaimType);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18985827u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryRemoveClaim: Failed to remove claim from the collection. ClaimType: '{0}'. Exception : '{1}'.", claim.ClaimType, ex.ToString());
			}
		}
		return result;
	}

	internal static bool TryAddClaim(this SessionSecurityToken sessionToken, Claim claim)
	{
		bool result = false;
		ClaimCollection output = null;
		if (claim == null)
		{
			ULS.SendTraceTag(18985856u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryAddClaim: Provided claim to remove is null.");
		}
		else if (!sessionToken.TryGetClaimsCollection(out output) || output == null)
		{
			ULS.SendTraceTag(18985857u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryAddClaim: Could not get a valid claim collection from the security token.");
		}
		else
		{
			try
			{
				output.Add(claim);
				result = true;
				ULS.SendTraceTag(18985858u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "TryAddClaim: Successfully added claim. ClaimType: '{0}'.", claim.ClaimType);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18985859u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryAddClaim: Failed to add claim to the collection. ClaimType: '{0}'. Exception : '{1}'.", claim.ClaimType, ex.ToString());
			}
		}
		return result;
	}

	internal static bool TryGetClaimsCollection(this SessionSecurityToken sessionToken, out ClaimCollection output)
	{
		bool result = false;
		output = null;
		if (sessionToken == null)
		{
			ULS.SendTraceTag(18985860u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryGetClaimsCollection: Token is not SessionSecurityToken.");
		}
		else if (sessionToken.ClaimsPrincipal == null)
		{
			ULS.SendTraceTag(18985861u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryGetClaimsCollection: Claims principal is null on session token.");
		}
		else if (sessionToken.ClaimsPrincipal.Identities == null)
		{
			ULS.SendTraceTag(18985862u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryGetClaimsCollection: Claims identity is null on session token.");
		}
		else if (sessionToken.ClaimsPrincipal.Identities.Count == 0)
		{
			ULS.SendTraceTag(18985863u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryGetClaimsCollection: No claims identity on session token.");
		}
		else if ((output = sessionToken.ClaimsPrincipal.Identities[0].Claims) == null)
		{
			ULS.SendTraceTag(18985864u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryGetClaimsCollection: The claims collection is null.");
		}
		else
		{
			result = true;
			ULS.SendTraceTag(18985865u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "TryGetClaimsCollection: The claims collection was found and is valid.");
		}
		return result;
	}
}
