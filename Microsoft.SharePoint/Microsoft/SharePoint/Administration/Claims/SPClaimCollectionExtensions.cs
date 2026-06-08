using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B17 RID: 6935
	internal static class SPClaimCollectionExtensions
	{
		// Token: 0x060113FB RID: 70651 RVA: 0x006B1924 File Offset: 0x006AFB24
		internal static Claim GetSingleClaim(this ClaimCollection self, string claimType, string originalIssuer)
		{
			Claim claim3 = null;
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (originalIssuer == null)
			{
				throw new ArgumentNullException("originalIssuer");
			}
			IEnumerable<Claim> enumerable = self.Where<Claim>((Claim claim) => string.Equals(claim.ClaimType, claimType) && string.Equals(claim.OriginalIssuer, originalIssuer));
			int num = enumerable.Count<Claim>();
			if (num > 0)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx) && num > 1)
				{
					ULS.SendTraceTag(7702734U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "GetSingleClaim found multiple claims. Type: '{0}' Issuer: '{1}' Count: '{2}'.", new object[] { claimType, originalIssuer, num });
					foreach (Claim claim2 in enumerable)
					{
						ULS.SendTraceTag(7702735U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "GetSingleClaim multiple. Value: '{0}'.", new object[] { (claim2 == null) ? "Null claim" : claim2.Value });
					}
				}
				claim3 = enumerable.ElementAt<Claim>(0);
			}
			return claim3;
		}

		// Token: 0x060113FC RID: 70652 RVA: 0x006B1A88 File Offset: 0x006AFC88
		internal static Claim GetSingleClaim(this ClaimCollection self, string claimType)
		{
			Claim claim3 = null;
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			IEnumerable<Claim> enumerable = self.Where<Claim>((Claim claim) => string.Equals(claim.ClaimType, claimType));
			int num = enumerable.Count<Claim>();
			if (num > 0)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx) && num > 1)
				{
					ULS.SendTraceTag(7702736U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "GetSingleClaim found multiple claims. Type: '{0}' Count: '{1}'.", new object[] { claimType, num });
					foreach (Claim claim2 in enumerable)
					{
						ULS.SendTraceTag(7702737U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "GetSingleClaim multiple. Value: '{0}'.", new object[] { (claim2 == null) ? "Null claim" : claim2.Value });
					}
				}
				claim3 = enumerable.ElementAt<Claim>(0);
			}
			return claim3;
		}
	}
}
