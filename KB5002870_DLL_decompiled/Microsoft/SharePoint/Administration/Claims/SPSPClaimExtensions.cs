using Microsoft.IdentityModel.Claims;

namespace Microsoft.SharePoint.Administration.Claims;

internal static class SPSPClaimExtensions
{
	internal static Claim CreateClaim(this SPClaim self)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		return new Claim(self.ClaimType, self.Value, self.ValueType, (string)null, self.OriginalIssuer);
	}
}
