using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims;

internal static class SPClaimCollectionExtensions
{
	internal static Claim GetSingleClaim(this ClaimCollection self, string claimType, string originalIssuer)
	{
		Claim result = null;
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		if (originalIssuer == null)
		{
			throw new ArgumentNullException("originalIssuer");
		}
		IEnumerable<Claim> enumerable = ((IEnumerable<Claim>)self).Where((Claim claim) => string.Equals(claim.ClaimType, claimType) && string.Equals(claim.OriginalIssuer, originalIssuer));
		int num = enumerable.Count();
		if (num > 0)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx) && num > 1)
			{
				ULS.SendTraceTag(7702734u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "GetSingleClaim found multiple claims. Type: '{0}' Issuer: '{1}' Count: '{2}'.", claimType, originalIssuer, num);
				foreach (Claim item in enumerable)
				{
					ULS.SendTraceTag(7702735u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "GetSingleClaim multiple. Value: '{0}'.", (item == null) ? "Null claim" : item.Value);
				}
			}
			result = enumerable.ElementAt(0);
		}
		return result;
	}

	internal static Claim GetSingleClaim(this ClaimCollection self, string claimType)
	{
		Claim result = null;
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		IEnumerable<Claim> enumerable = ((IEnumerable<Claim>)self).Where((Claim claim) => string.Equals(claim.ClaimType, claimType));
		int num = enumerable.Count();
		if (num > 0)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx) && num > 1)
			{
				ULS.SendTraceTag(7702736u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "GetSingleClaim found multiple claims. Type: '{0}' Count: '{1}'.", claimType, num);
				foreach (Claim item in enumerable)
				{
					ULS.SendTraceTag(7702737u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "GetSingleClaim multiple. Value: '{0}'.", (item == null) ? "Null claim" : item.Value);
				}
			}
			result = enumerable.ElementAt(0);
		}
		return result;
	}
}
