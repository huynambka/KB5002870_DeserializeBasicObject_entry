using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

internal abstract class UserPrincipalNameMapper
{
	private readonly Dictionary<string, string> claimCache;

	internal abstract Dictionary<string, string> GetMappedUserPrincipalNamesInCloud(IEnumerable<string> onPremisesPrincipalNames);

	internal abstract Dictionary<string, string> GetMappedPrincipalNamesInOnPremises(IEnumerable<string> cloudUserPrincipalNames);

	internal UserPrincipalNameMapper()
	{
		claimCache = new Dictionary<string, string>();
	}

	internal string TrimClaim(string claim)
	{
		if (string.IsNullOrEmpty(claim))
		{
			return null;
		}
		if (claimCache.TryGetValue(claim, out var value))
		{
			return value;
		}
		try
		{
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			CommonUtilities.ConfirmNotNull(local, "spClaimProviderManager");
			SPClaim val = local.DecodeClaim(claim);
			value = val.Value;
		}
		catch (ArgumentException)
		{
			value = claim;
		}
		return claimCache[claim] = value;
	}
}
