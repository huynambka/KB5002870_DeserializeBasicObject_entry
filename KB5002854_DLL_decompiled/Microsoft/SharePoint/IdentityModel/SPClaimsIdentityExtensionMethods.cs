using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.IdentityModel.Claims;

namespace Microsoft.SharePoint.IdentityModel;

internal static class SPClaimsIdentityExtensionMethods
{
	public static string GetUniqueIssuerName(this IClaimsIdentity identity)
	{
		string result = null;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (Claim claim in identity.Claims)
		{
			hashSet.Add(claim.Issuer);
		}
		if (hashSet.Count == 1)
		{
			result = hashSet.ElementAt(0);
		}
		return result;
	}
}
