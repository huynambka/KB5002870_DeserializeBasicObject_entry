using System;
using Microsoft.IdentityModel.Claims;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B16 RID: 6934
	internal static class SPIClaimsPrincipalExtensions
	{
		// Token: 0x060113F8 RID: 70648 RVA: 0x006B17F4 File Offset: 0x006AF9F4
		internal static SPOriginalIssuerType GetOriginalIssuerType(this IClaimsPrincipal self)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			string text = null;
			return self.GetOriginalIssuerType(out text);
		}

		// Token: 0x060113F9 RID: 70649 RVA: 0x006B181C File Offset: 0x006AFA1C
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

		// Token: 0x060113FA RID: 70650 RVA: 0x006B1888 File Offset: 0x006AFA88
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
}
