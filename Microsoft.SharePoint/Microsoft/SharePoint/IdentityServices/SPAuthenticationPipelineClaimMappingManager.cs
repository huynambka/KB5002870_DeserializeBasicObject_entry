using System;
using System.Collections.Generic;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;

namespace Microsoft.SharePoint.IdentityServices
{
	// Token: 0x02001B10 RID: 6928
	internal static class SPAuthenticationPipelineClaimMappingManager
	{
		// Token: 0x0601138E RID: 70542 RVA: 0x006AECAC File Offset: 0x006ACEAC
		public static void ApplyClaimsTransformationToInternal(ClaimCollection claims)
		{
			if (claims == null)
			{
				throw new ArgumentNullException("claims");
			}
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			for (int i = 0; i < claims.Count; i++)
			{
				foreach (SPAuthenticationPipelineClaimMapping spauthenticationPipelineClaimMapping in localOrThrow.AuthenticationPipelineClaimMappingRules)
				{
					Claim claim = null;
					if (spauthenticationPipelineClaimMapping.TryClaimTransformationToInternal(claims[i], out claim))
					{
						claims[i] = claim;
					}
				}
			}
		}

		// Token: 0x0601138F RID: 70543 RVA: 0x006AED38 File Offset: 0x006ACF38
		public static IEnumerable<Claim> ApplyClaimsTransformationToInternal(IEnumerable<Claim> claims)
		{
			if (claims == null)
			{
				throw new ArgumentNullException("claims");
			}
			List<Claim> list = new List<Claim>();
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			foreach (Claim claim in claims)
			{
				bool flag = false;
				foreach (SPAuthenticationPipelineClaimMapping spauthenticationPipelineClaimMapping in localOrThrow.AuthenticationPipelineClaimMappingRules)
				{
					Claim claim2 = null;
					if (spauthenticationPipelineClaimMapping.TryClaimTransformationToInternal(claim, out claim2))
					{
						list.Add(claim2);
						flag = true;
					}
				}
				if (!flag)
				{
					list.Add(claim);
				}
			}
			return list;
		}

		// Token: 0x06011390 RID: 70544 RVA: 0x006AEDFC File Offset: 0x006ACFFC
		public static IEnumerable<Claim> ApplyClaimsTransformationToExternal(IEnumerable<Claim> claims)
		{
			if (claims == null)
			{
				throw new ArgumentNullException("claims");
			}
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			List<Claim> list = new List<Claim>();
			foreach (Claim claim in claims)
			{
				bool flag = false;
				foreach (SPAuthenticationPipelineClaimMapping spauthenticationPipelineClaimMapping in localOrThrow.AuthenticationPipelineClaimMappingRules)
				{
					Claim claim2 = null;
					if (spauthenticationPipelineClaimMapping.TryClaimTransformationToExternal(claim, out claim2))
					{
						flag = true;
						list.Add(claim2);
					}
				}
				if (!flag)
				{
					list.Add(claim);
				}
			}
			return list;
		}

		// Token: 0x06011391 RID: 70545 RVA: 0x006AEEC0 File Offset: 0x006AD0C0
		public static Claim ApplyClaimsTransformationToExternal(Claim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			foreach (SPAuthenticationPipelineClaimMapping spauthenticationPipelineClaimMapping in localOrThrow.AuthenticationPipelineClaimMappingRules)
			{
				Claim claim2 = null;
				if (spauthenticationPipelineClaimMapping.TryClaimTransformationToExternal(claim, out claim2))
				{
					return claim2;
				}
			}
			return SPAuthenticationPipelineClaimMappingCollection.CreateExternalIdentityProviderClaim(claim);
		}

		// Token: 0x06011392 RID: 70546 RVA: 0x006AEF38 File Offset: 0x006AD138
		internal static Claim ApplyClaimsTransformationToInternal(Claim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			foreach (SPAuthenticationPipelineClaimMapping spauthenticationPipelineClaimMapping in localOrThrow.AuthenticationPipelineClaimMappingRules)
			{
				Claim claim2 = null;
				if (spauthenticationPipelineClaimMapping.TryClaimTransformationToInternal(claim, out claim2))
				{
					return claim2;
				}
			}
			return null;
		}
	}
}
