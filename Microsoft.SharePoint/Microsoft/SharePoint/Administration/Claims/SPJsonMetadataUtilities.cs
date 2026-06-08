using System;
using System.IdentityModel.Tokens;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B59 RID: 7001
	internal static class SPJsonMetadataUtilities
	{
		// Token: 0x0601165F RID: 71263 RVA: 0x006C5D84 File Offset: 0x006C3F84
		internal static X509Certificate2 GetRootCertificate(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			X509Certificate2 x509Certificate2;
			using (new SPMonitoredScope("SPCertificateValidator.GetRootCertificate"))
			{
				X509ChainPolicy x509ChainPolicy = SPJsonMetadataUtilities.BuildX509ChainPolicy();
				x509ChainPolicy.VerificationFlags = X509VerificationFlags.AllowUnknownCertificateAuthority | X509VerificationFlags.IgnoreEndRevocationUnknown | X509VerificationFlags.IgnoreCertificateAuthorityRevocationUnknown;
				X509Chain x509Chain = new X509Chain(true);
				x509Chain.ChainPolicy = x509ChainPolicy;
				if (!x509Chain.Build(certificate))
				{
					string chainBuildExceptionMessage = SPJsonMetadataUtilities.GetChainBuildExceptionMessage(x509Chain);
					throw new SecurityTokenValidationException(chainBuildExceptionMessage);
				}
				X509Certificate2 x509Certificate = null;
				if (x509Chain.ChainElements != null && 0 < x509Chain.ChainElements.Count)
				{
					X509ChainElement x509ChainElement = x509Chain.ChainElements[x509Chain.ChainElements.Count - 1];
					if (x509ChainElement == null)
					{
						throw new SecurityTokenValidationException(SPResource.GetString("Cert_CertificateRootElementNotFound", new object[0]));
					}
					x509Certificate = x509ChainElement.Certificate;
				}
				x509Certificate2 = x509Certificate;
			}
			return x509Certificate2;
		}

		// Token: 0x06011660 RID: 71264 RVA: 0x006C5E58 File Offset: 0x006C4058
		private static X509ChainPolicy BuildX509ChainPolicy()
		{
			X509ChainPolicy x509ChainPolicy = new X509ChainPolicy();
			x509ChainPolicy.VerificationFlags = X509VerificationFlags.AllowUnknownCertificateAuthority | X509VerificationFlags.IgnoreEndRevocationUnknown | X509VerificationFlags.IgnoreCertificateAuthorityRevocationUnknown;
			SPTrustedRootAuthorityManager local = SPTrustedRootAuthorityManager.Local;
			if (null != local)
			{
				try
				{
					foreach (X509Certificate2 x509Certificate in local.RootCertificates)
					{
						ULS.SendTraceTag(2360606U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding X.509 certificate thumbprint '{0}' to root authority trust", new object[] { x509Certificate.Thumbprint });
						x509ChainPolicy.ExtraStore.Add(x509Certificate);
					}
				}
				catch (Exception ex)
				{
					ULSEvent.eventWSS_CertificateValidationPolicyRefreshFailure.Send(ex.Message);
					ULS.SendTraceTag(2360607U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to add trusted root certificates to validation policy: {0}", new object[] { ex });
				}
			}
			return x509ChainPolicy;
		}

		// Token: 0x06011661 RID: 71265 RVA: 0x006C5F44 File Offset: 0x006C4144
		private static string GetChainBuildExceptionMessage(X509Chain chain)
		{
			if (chain == null)
			{
				throw new ArgumentNullException("chain");
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (X509ChainStatus x509ChainStatus in chain.ChainStatus)
			{
				stringBuilder.AppendFormat("{0}: {1}", x509ChainStatus.Status, x509ChainStatus.StatusInformation);
			}
			return stringBuilder.ToString();
		}
	}
}
