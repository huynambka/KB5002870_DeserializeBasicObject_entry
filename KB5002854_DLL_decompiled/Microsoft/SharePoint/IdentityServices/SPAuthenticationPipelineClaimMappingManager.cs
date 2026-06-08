using System;
using System.Collections.Generic;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;

namespace Microsoft.SharePoint.IdentityServices;

internal static class SPAuthenticationPipelineClaimMappingManager
{
	public static void ApplyClaimsTransformationToInternal(ClaimCollection claims)
	{
		if (claims == null)
		{
			throw new ArgumentNullException("claims");
		}
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		for (int i = 0; i < claims.Count; i++)
		{
			foreach (SPAuthenticationPipelineClaimMapping authenticationPipelineClaimMappingRule in localOrThrow.AuthenticationPipelineClaimMappingRules)
			{
				Claim newClaim = null;
				if (authenticationPipelineClaimMappingRule.TryClaimTransformationToInternal(claims[i], out newClaim))
				{
					claims[i] = newClaim;
				}
			}
		}
	}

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
			foreach (SPAuthenticationPipelineClaimMapping authenticationPipelineClaimMappingRule in localOrThrow.AuthenticationPipelineClaimMappingRules)
			{
				Claim newClaim = null;
				if (authenticationPipelineClaimMappingRule.TryClaimTransformationToInternal(claim, out newClaim))
				{
					list.Add(newClaim);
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
			foreach (SPAuthenticationPipelineClaimMapping authenticationPipelineClaimMappingRule in localOrThrow.AuthenticationPipelineClaimMappingRules)
			{
				Claim newClaim = null;
				if (authenticationPipelineClaimMappingRule.TryClaimTransformationToExternal(claim, out newClaim))
				{
					flag = true;
					list.Add(newClaim);
				}
			}
			if (!flag)
			{
				list.Add(claim);
			}
		}
		return list;
	}

	public static Claim ApplyClaimsTransformationToExternal(Claim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		foreach (SPAuthenticationPipelineClaimMapping authenticationPipelineClaimMappingRule in localOrThrow.AuthenticationPipelineClaimMappingRules)
		{
			Claim newClaim = null;
			if (authenticationPipelineClaimMappingRule.TryClaimTransformationToExternal(claim, out newClaim))
			{
				return newClaim;
			}
		}
		return SPAuthenticationPipelineClaimMappingCollection.CreateExternalIdentityProviderClaim(claim);
	}

	internal static Claim ApplyClaimsTransformationToInternal(Claim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		foreach (SPAuthenticationPipelineClaimMapping authenticationPipelineClaimMappingRule in localOrThrow.AuthenticationPipelineClaimMappingRules)
		{
			Claim newClaim = null;
			if (authenticationPipelineClaimMappingRule.TryClaimTransformationToInternal(claim, out newClaim))
			{
				return newClaim;
			}
		}
		return null;
	}
}
