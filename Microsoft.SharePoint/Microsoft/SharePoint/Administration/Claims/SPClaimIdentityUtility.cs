using System;
using System.Security.Principal;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B1E RID: 6942
	public static class SPClaimIdentityUtility
	{
		// Token: 0x06011417 RID: 70679 RVA: 0x006B2468 File Offset: 0x006B0668
		public static bool IsClaimsIdentity(IIdentity identity)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790477U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "identity", identity);
			SPClaimIdentityTests spclaimIdentityTests = SPClaimIdentityTests.ClaimsIdentity;
			return SPClaimIdentityUtility.IsClaimsIdentity(identity, spclaimIdentityTests);
		}

		// Token: 0x06011418 RID: 70680 RVA: 0x006B249C File Offset: 0x006B069C
		public static bool IsClaimsIdentity(IIdentity identity, SPClaimIdentityTests tests)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790478U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "identity", identity);
			SPArgumentHelper.LogAndThrowOnDefaultValue<SPClaimIdentityTests>(TaggingUtilities.ReserveTag(36790479U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "tests", tests);
			return SPClaimIdentityUtility.IsIdfxClaimsIdentity(identity, tests);
		}

		// Token: 0x06011419 RID: 70681 RVA: 0x006B24E8 File Offset: 0x006B06E8
		private static bool IsIdfxClaimsIdentity(IIdentity identity, SPClaimIdentityTests tests)
		{
			bool flag = true;
			IClaimsIdentity claimsIdentity = identity as IClaimsIdentity;
			if (SPClaimIdentityTests.ClaimsIdentity == (tests & SPClaimIdentityTests.ClaimsIdentity) && claimsIdentity == null)
			{
				flag = false;
			}
			else if (SPClaimIdentityTests.ClaimsCount == (tests & SPClaimIdentityTests.ClaimsCount) && (claimsIdentity.Claims == null || claimsIdentity.Claims.Count == 0))
			{
				flag = false;
			}
			else if (SPClaimIdentityTests.BootstrapToken == (tests & SPClaimIdentityTests.BootstrapToken) && claimsIdentity.BootstrapToken == null)
			{
				flag = false;
			}
			else if (SPClaimIdentityTests.LocallyIssued == (tests & SPClaimIdentityTests.LocallyIssued) && !string.Equals(claimsIdentity.Claims[0].Issuer, "SharePoint", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601141A RID: 70682 RVA: 0x006B2568 File Offset: 0x006B0768
		public static string GetDisplayName(IIdentity identity)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790482U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "identity", identity);
			string text = null;
			bool flag = false;
			IClaimsIdentity claimsIdentity = identity as IClaimsIdentity;
			if (claimsIdentity != null)
			{
				text = claimsIdentity.GetDisplayName();
				flag = true;
			}
			if (!flag)
			{
				text = identity.Name;
			}
			return text;
		}

		// Token: 0x0601141B RID: 70683 RVA: 0x006B25B4 File Offset: 0x006B07B4
		public static SPTrustedLoginProvider GetTrustedLoginProvider(IIdentity identity)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790485U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "identity", identity);
			SPTrustedLoginProvider sptrustedLoginProvider = null;
			bool flag = false;
			IClaimsIdentity claimsIdentity = identity as IClaimsIdentity;
			if (claimsIdentity != null)
			{
				sptrustedLoginProvider = claimsIdentity.GetTrustedLoginProvider();
				flag = true;
			}
			if (!flag)
			{
				ULS.SendTraceTag(36790488U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The identity is not claims identity.");
				throw new ArgumentOutOfRangeException("identity");
			}
			return sptrustedLoginProvider;
		}

		// Token: 0x0601141C RID: 70684 RVA: 0x006B2618 File Offset: 0x006B0818
		public static string GetSingleClaimValue(IIdentity identity, string claimType)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790489U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "identity", identity);
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(36790490U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimType", claimType);
			string text = null;
			bool flag = false;
			IClaimsIdentity claimsIdentity = identity as IClaimsIdentity;
			if (claimsIdentity != null)
			{
				if (claimsIdentity.Claims != null)
				{
					Claim singleClaim = claimsIdentity.Claims.GetSingleClaim(claimType);
					if (singleClaim != null)
					{
						text = singleClaim.Value;
					}
				}
				flag = true;
			}
			if (!flag)
			{
				ULS.SendTraceTag(36790493U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The identity is not claims identity.");
				throw new ArgumentOutOfRangeException("identity");
			}
			return text;
		}

		// Token: 0x0601141D RID: 70685 RVA: 0x006B26B0 File Offset: 0x006B08B0
		public static string GetSingleClaimValue(IIdentity identity, string claimType, string originalIssuer)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790494U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "identity", identity);
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(36790495U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimType", claimType);
			string text = null;
			bool flag = false;
			IClaimsIdentity claimsIdentity = identity as IClaimsIdentity;
			if (claimsIdentity != null)
			{
				if (claimsIdentity.Claims != null)
				{
					Claim singleClaim = claimsIdentity.Claims.GetSingleClaim(claimType, originalIssuer);
					if (singleClaim != null)
					{
						text = singleClaim.Value;
					}
				}
				flag = true;
			}
			if (!flag)
			{
				ULS.SendTraceTag(36790498U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The identity is not claims identity.");
				throw new ArgumentOutOfRangeException("identity");
			}
			return text;
		}

		// Token: 0x0601141E RID: 70686 RVA: 0x006B2748 File Offset: 0x006B0948
		public static bool IsClaimsWindowsUser(IIdentity identity)
		{
			bool flag;
			if (!SPClaimIdentityUtility.IsClaimsIdentity(identity, SPClaimIdentityTests.LocallyIssued))
			{
				flag = false;
			}
			else
			{
				string singleClaimValue = SPClaimIdentityUtility.GetSingleClaimValue(identity, SPClaimTypes.IdentityProvider);
				if (singleClaimValue == null)
				{
					ULS.SendTraceTag(36790499U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The identity does not have an identity provider claim.");
					flag = false;
				}
				else
				{
					flag = SPClaim.EqualClaimValues(singleClaimValue, SPIdentityProviderTypes.Windows);
				}
			}
			return flag;
		}
	}
}
