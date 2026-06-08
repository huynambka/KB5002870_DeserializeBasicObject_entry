using System;
using System.IdentityModel.Tokens;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel.Security.Tokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B90 RID: 7056
	internal class SPTrustedIssuerNameRegistry<T> : Microsoft.IdentityModel.Tokens.IssuerNameRegistry where T : SPTrustedProviderBase
	{
		// Token: 0x0601190A RID: 71946 RVA: 0x006D0AAB File Offset: 0x006CECAB
		public SPTrustedIssuerNameRegistry(SPTrustedProviderCollection<T> trustedIssuers)
		{
			if (trustedIssuers == null)
			{
				throw new ArgumentNullException("trustedIssuers");
			}
			this.m_TrustedIssuerCollection = trustedIssuers;
		}

		// Token: 0x0601190B RID: 71947 RVA: 0x006D0AC8 File Offset: 0x006CECC8
		public override string GetIssuerName(SecurityToken securityToken, string requestedIssuerName)
		{
			string text;
			using (new SPMonitoredScope("SPTrustedIssuerNameRegistry.GetIssuerName"))
			{
				if (!SPFarm.CheckFlag(ServerDebugFlags.EnableOldHashedProofTokenFormat) && securityToken is BinarySecretSecurityToken)
				{
					text = "00000003-0000-0ff1-ce00-000000000000";
				}
				else
				{
					X509SecurityToken x509SecurityToken = securityToken as X509SecurityToken;
					if (x509SecurityToken == null)
					{
						throw new ArgumentException(null, "securityToken");
					}
					IAccessProvider accessProvider = SPSecurityTokenServiceManager.Local.LocalLoginProviderOrThrow;
					if (this.CertificateMatchesIssuer(accessProvider, x509SecurityToken.Certificate))
					{
						text = accessProvider.Name;
					}
					else
					{
						if (requestedIssuerName == null)
						{
							accessProvider = this.m_TrustedIssuerCollection.GetProviderBySigningCertificate(x509SecurityToken.Certificate);
						}
						else
						{
							accessProvider = this.m_TrustedIssuerCollection.GetProviderBySigningCertificate(x509SecurityToken.Certificate, requestedIssuerName);
						}
						if (accessProvider == null)
						{
							throw new SecurityTokenException(SPResource.GetString("IssuerIsNotTrusted", new object[0]));
						}
						text = accessProvider.Name;
					}
				}
			}
			return text;
		}

		// Token: 0x0601190C RID: 71948 RVA: 0x006D0BAC File Offset: 0x006CEDAC
		public override string GetIssuerName(SecurityToken securityToken)
		{
			return this.GetIssuerName(securityToken, null);
		}

		// Token: 0x0601190D RID: 71949 RVA: 0x006D0BB8 File Offset: 0x006CEDB8
		private bool CertificateMatchesIssuer(IAccessProvider issuer, X509Certificate2 certificate)
		{
			if (issuer == null)
			{
				throw new ArgumentNullException("issuer");
			}
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (issuer.SigningCertificate.Equals(certificate))
			{
				return true;
			}
			foreach (X509Certificate2 x509Certificate in issuer.AdditionalSigningCertificates)
			{
				if (x509Certificate.Equals(certificate))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400B8D0 RID: 47312
		private SPTrustedProviderCollection<T> m_TrustedIssuerCollection;
	}
}
