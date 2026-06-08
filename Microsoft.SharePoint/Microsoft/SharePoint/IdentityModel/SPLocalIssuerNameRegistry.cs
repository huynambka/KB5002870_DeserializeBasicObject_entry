using System;
using System.IdentityModel.Tokens;
using System.Security.Cryptography.X509Certificates;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B5B RID: 7003
	internal class SPLocalIssuerNameRegistry : Microsoft.IdentityModel.Tokens.IssuerNameRegistry
	{
		// Token: 0x06011666 RID: 71270 RVA: 0x006C6057 File Offset: 0x006C4257
		internal SPLocalIssuerNameRegistry()
		{
		}

		// Token: 0x06011667 RID: 71271 RVA: 0x006C6060 File Offset: 0x006C4260
		public override string GetIssuerName(SecurityToken securityToken)
		{
			return this.GetIssuerName(securityToken, null);
		}

		// Token: 0x06011668 RID: 71272 RVA: 0x006C607C File Offset: 0x006C427C
		public override string GetIssuerName(SecurityToken securityToken, string requestedIssuerName)
		{
			X509SecurityToken x509SecurityToken = securityToken as X509SecurityToken;
			if (x509SecurityToken == null)
			{
				throw new ArgumentException(null, "securityToken");
			}
			IAccessProvider localLoginProviderOrThrow = SPSecurityTokenServiceManager.Local.LocalLoginProviderOrThrow;
			if (!SPKillSwitch.IsActivated(SPLocalIssuerNameRegistry.UseAdditionalSigningCertificates, "02/27/2017", "AuthZenUseAdditionalSigningCertificatesForProofToken."))
			{
				if (localLoginProviderOrThrow.SigningCertificate.Equals(x509SecurityToken.Certificate))
				{
					ULS.SendTraceTag(21845638U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPPassiveIssuerNameRegistry: Certificate matched with Signing Certificate of Local Issuer.");
					return localLoginProviderOrThrow.Name;
				}
				if (localLoginProviderOrThrow.AdditionalSigningCertificates == null)
				{
					ULS.SendTraceTag(21845639U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPPassiveIssuerNameRegistry: No additional certificate found for Local Issuer.");
					throw new SecurityTokenException(SPResource.GetString("IssuerIsNotTrusted", new object[0]));
				}
				foreach (X509Certificate2 x509Certificate in localLoginProviderOrThrow.AdditionalSigningCertificates)
				{
					if (x509Certificate != null && x509Certificate.Equals(x509SecurityToken.Certificate))
					{
						ULS.SendTraceTag(21845640U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPPassiveIssuerNameRegistry: Certificate matched with additional signing certificates of Local Issuer.");
						return localLoginProviderOrThrow.Name;
					}
				}
				ULS.SendTraceTag(21845641U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPPassiveIssuerNameRegistry: No certificate matched with Local Issuer.");
				throw new SecurityTokenException(SPResource.GetString("IssuerIsNotTrusted", new object[0]));
			}
			else
			{
				if (!localLoginProviderOrThrow.SigningCertificate.Equals(x509SecurityToken.Certificate))
				{
					throw new SecurityTokenException(SPResource.GetString("IssuerIsNotTrusted", new object[0]));
				}
				return localLoginProviderOrThrow.Name;
			}
		}

		// Token: 0x0400B777 RID: 46967
		private static readonly Guid UseAdditionalSigningCertificates = new Guid("17187308-266d-4836-bf86-25218f9935ac");
	}
}
