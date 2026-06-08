using System;
using System.Security.Principal;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B30 RID: 6960
	public static class SPClaimPrincipalUtility
	{
		// Token: 0x060114C6 RID: 70854 RVA: 0x006BA724 File Offset: 0x006B8924
		public static bool IsClaimsPrincipal(IPrincipal principal)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790528U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "principal", principal);
			SPClaimPrincipalTests spclaimPrincipalTests = SPClaimPrincipalTests.ClaimsPrincipal;
			return SPClaimPrincipalUtility.IsClaimsPrincipal(principal, spclaimPrincipalTests);
		}

		// Token: 0x060114C7 RID: 70855 RVA: 0x006BA758 File Offset: 0x006B8958
		public static bool IsClaimsPrincipal(IPrincipal principal, SPClaimPrincipalTests tests)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790529U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "principal", principal);
			SPArgumentHelper.LogAndThrowOnDefaultValue<SPClaimPrincipalTests>(TaggingUtilities.ReserveTag(36790530U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "tests", tests);
			return SPClaimPrincipalUtility.IsIdfxClaimsPrincipal(principal, tests);
		}

		// Token: 0x060114C8 RID: 70856 RVA: 0x006BA7A4 File Offset: 0x006B89A4
		private static bool IsIdfxClaimsPrincipal(IPrincipal principal, SPClaimPrincipalTests tests)
		{
			bool flag = true;
			IClaimsPrincipal claimsPrincipal = principal as IClaimsPrincipal;
			if (SPClaimPrincipalTests.ClaimsPrincipal == (tests & SPClaimPrincipalTests.ClaimsPrincipal) && claimsPrincipal == null)
			{
				flag = false;
			}
			else if (SPClaimPrincipalTests.ClaimsIdentity == (tests & SPClaimPrincipalTests.ClaimsIdentity) && principal.Identity is IClaimsIdentity)
			{
				flag = false;
			}
			else if (SPClaimPrincipalTests.ClaimsIdentityCount == (tests & SPClaimPrincipalTests.ClaimsIdentityCount) && (claimsPrincipal.Identities == null || 1 != claimsPrincipal.Identities.Count))
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060114C9 RID: 70857 RVA: 0x006BA800 File Offset: 0x006B8A00
		public static SPTrustedLoginProvider GetTrustedLoginProvider(IPrincipal principal)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36790533U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "principal", principal);
			SPTrustedLoginProvider sptrustedLoginProvider = null;
			bool flag = false;
			IClaimsPrincipal claimsPrincipal = principal as IClaimsPrincipal;
			if (claimsPrincipal != null)
			{
				sptrustedLoginProvider = claimsPrincipal.GetTrustedLoginProvider();
				flag = true;
			}
			if (!flag)
			{
				ULS.SendTraceTag(36790536U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The princiapl is not claims principal.");
				throw new ArgumentOutOfRangeException("principal");
			}
			return sptrustedLoginProvider;
		}
	}
}
