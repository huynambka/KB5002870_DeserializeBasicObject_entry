using System;
using System.Globalization;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B18 RID: 6936
	internal static class SPClaimExtensions
	{
		// Token: 0x060113FD RID: 70653 RVA: 0x006B1BA8 File Offset: 0x006AFDA8
		internal static SPClaim CreateSPClaim(this Claim self)
		{
			return new SPClaim(self.ClaimType, self.Value, self.ValueType, self.OriginalIssuer);
		}

		// Token: 0x060113FE RID: 70654 RVA: 0x006B1BC8 File Offset: 0x006AFDC8
		internal static Claim Clone(this Claim self, string originalIssuer)
		{
			Claim claim = new Claim(self.ClaimType, self.Value, self.ValueType, self.Issuer, originalIssuer);
			foreach (string text in self.Properties.Keys)
			{
				claim.Properties.Add(text, self.Properties[text]);
			}
			return claim;
		}

		// Token: 0x060113FF RID: 70655 RVA: 0x006B1C4C File Offset: 0x006AFE4C
		internal static bool TryGetValueAsFileTimeUtc(this Claim claim, out DateTime? dateTimeUtc)
		{
			dateTimeUtc = null;
			bool flag = false;
			long num = 0L;
			if (string.IsNullOrEmpty(claim.Value))
			{
				ULS.SendTraceTag(6113473U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Monitorable, "TryGetValueAsFileTimeUtc: IDFXClaims.Claim value was null or empty. Value: '{0}'.", new object[] { claim.Value ?? "Null" });
				flag = false;
			}
			else if (!long.TryParse(claim.Value, out num))
			{
				ULS.SendTraceTag(6113474U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Monitorable, "TryGetValueAsFileTimeUtc: Failed to parse the value of the claim to a filetime. IDFXClaims.Claim value: '{0}'.", new object[] { claim.Value });
				flag = false;
			}
			else
			{
				try
				{
					dateTimeUtc = new DateTime?(DateTime.FromFileTimeUtc(num));
					flag = true;
					ULS.SendTraceTag(6113475U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "TryGetValueAsFileTimeUtc: Successfully parsed time from claim value. Time: '{0}' Kind: '{1}'.", new object[]
					{
						dateTimeUtc.Value.ToString(),
						dateTimeUtc.Value.Kind.ToString()
					});
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6113476U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Monitorable, "TryGetValueAsFileTimeUtc: Failed to parse filetime to a valid DateTime. IDFXClaims.Claim value: '{0}' FileTime: '{1}' Exception: '{2}'.", new object[]
					{
						claim.Value,
						num.ToString(CultureInfo.InvariantCulture),
						ex.ToString()
					});
					dateTimeUtc = null;
					flag = false;
				}
			}
			return flag;
		}
	}
}
