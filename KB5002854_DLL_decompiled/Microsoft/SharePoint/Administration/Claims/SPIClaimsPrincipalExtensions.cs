using System;
using Microsoft.IdentityModel.Claims;

namespace Microsoft.SharePoint.Administration.Claims;

internal static class SPIClaimsPrincipalExtensions
{
	internal static SPOriginalIssuerType GetOriginalIssuerType(this IClaimsPrincipal self)
	{
		if (self == null)
		{
			throw new ArgumentNullException("self");
		}
		string originalIssueName = null;
		return self.GetOriginalIssuerType(out originalIssueName);
	}

	internal static SPOriginalIssuerType GetOriginalIssuerType(this IClaimsPrincipal self, out string originalIssueName)
	{
		if (self == null)
		{
			throw new ArgumentNullException("self");
		}
		if (self.Identities == null || self.Identities.Count == 0)
		{
			throw new ArgumentException(null, "self");
		}
		if (1 != self.Identities.Count)
		{
			throw new ArgumentException(null, "self");
		}
		return self.Identities[0].GetOriginalIssuerType(out originalIssueName);
	}

	internal static SPTrustedLoginProvider GetTrustedLoginProvider(this IClaimsPrincipal self)
	{
		if (self == null)
		{
			throw new ArgumentNullException("self");
		}
		if (self.Identities == null || self.Identities.Count == 0)
		{
			throw new ArgumentException(null, "self");
		}
		if (1 != self.Identities.Count)
		{
			throw new ArgumentException(null, "self");
		}
		return self.Identities[0].GetTrustedLoginProvider();
	}
}
