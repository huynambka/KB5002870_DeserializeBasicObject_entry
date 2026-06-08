using System;
using Microsoft.IdentityModel.Claims;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B19 RID: 6937
	internal static class SPSPClaimExtensions
	{
		// Token: 0x06011400 RID: 70656 RVA: 0x006B1DB8 File Offset: 0x006AFFB8
		internal static Claim CreateClaim(this SPClaim self)
		{
			return new Claim(self.ClaimType, self.Value, self.ValueType, null, self.OriginalIssuer);
		}
	}
}
