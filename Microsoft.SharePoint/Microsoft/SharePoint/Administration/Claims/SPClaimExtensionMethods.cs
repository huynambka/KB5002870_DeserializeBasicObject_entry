using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B15 RID: 6933
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class SPClaimExtensionMethods
	{
		// Token: 0x060113F2 RID: 70642 RVA: 0x006B1544 File Offset: 0x006AF744
		public static bool NameEquals(this IClaimsIdentity self, object claimsIdentity)
		{
			IClaimsIdentity claimsIdentity2 = claimsIdentity as IClaimsIdentity;
			return self != null && claimsIdentity2 != null && self.Name.Equals(claimsIdentity2.Name, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x060113F3 RID: 70643 RVA: 0x006B1574 File Offset: 0x006AF774
		public static string GetDisplayName(this IClaimsIdentity self)
		{
			if (self == null)
			{
				return null;
			}
			if (string.IsNullOrEmpty(self.Name))
			{
				return self.Name;
			}
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			string userIdentifierEncodedClaim = local.GetUserIdentifierEncodedClaim(self);
			return local.DecodeClaim(userIdentifierEncodedClaim).Value;
		}

		// Token: 0x060113F4 RID: 70644 RVA: 0x006B15B8 File Offset: 0x006AF7B8
		internal static SPOriginalIssuerType GetOriginalIssuerType(this IClaimsIdentity self)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			string text = null;
			return self.GetOriginalIssuerType(out text);
		}

		// Token: 0x060113F5 RID: 70645 RVA: 0x006B15E0 File Offset: 0x006AF7E0
		internal static SPOriginalIssuerType GetOriginalIssuerType(this IClaimsIdentity self, out string originalIssueName)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			SPClaim spclaim;
			if ((spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(self.Name)) == null)
			{
				ULS.SendTraceTag(5325900U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "User is unknown type. Identity Name '{0}'.", new object[] { self.Name });
				throw new ArgumentException(null, "self");
			}
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer);
			originalIssueName = SPOriginalIssuers.GetIssuerIdentifier(spclaim.OriginalIssuer);
			return issuerType;
		}

		// Token: 0x060113F6 RID: 70646 RVA: 0x006B165C File Offset: 0x006AF85C
		internal static SPTrustedLoginProvider GetTrustedLoginProvider(this IClaimsIdentity self)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			SPTrustedLoginProvider sptrustedLoginProvider = null;
			string text = null;
			SPOriginalIssuerType originalIssuerType = self.GetOriginalIssuerType(out text);
			if (SPOriginalIssuerType.TrustedProvider != originalIssuerType)
			{
				ULS.SendTraceTag(5325901U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "IDFXClaims.Claim identity is not from a trusted login provider. Identity Name '{0}'.", new object[] { self.Name });
			}
			else
			{
				SPSecurityTokenServiceManager local;
				if (null == (local = SPSecurityTokenServiceManager.Local))
				{
					ULS.SendTraceTag(5325902U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not get SPSecurityTokenServiceManager. Identity Name '{0}'.", new object[] { self.Name });
					throw new InvalidOperationException();
				}
				if (null == (sptrustedLoginProvider = local.TrustedLoginProviders.GetProviderByName(text)))
				{
					ULS.SendTraceTag(5325903U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "No trusted login provider matches name. Identity Name '{0}', Login Provider Name '{1}'.", new object[] { self.Name, text });
					throw new InvalidOperationException();
				}
				ULS.SendTraceTag(5325904U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Found trusted login provider. Identity Name '{0}', Login Provider Name '{1}'.", new object[] { self.Name, text });
			}
			return sptrustedLoginProvider;
		}

		// Token: 0x060113F7 RID: 70647 RVA: 0x006B1774 File Offset: 0x006AF974
		internal static string GetIssuerName(this IClaimsIdentity self)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			string text = null;
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			foreach (Claim claim in self.Claims)
			{
				hashSet.Add(claim.Issuer);
			}
			if (hashSet.Count == 1)
			{
				text = hashSet.ElementAt<string>(0);
			}
			return text;
		}
	}
}
