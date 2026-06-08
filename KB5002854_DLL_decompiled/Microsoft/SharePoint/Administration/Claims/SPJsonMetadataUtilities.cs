using System;
using System.IdentityModel.Tokens;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

internal static class SPJsonMetadataUtilities
{
	internal static X509Certificate2 GetRootCertificate(X509Certificate2 certificate)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		using (new SPMonitoredScope("SPCertificateValidator.GetRootCertificate"))
		{
			X509ChainPolicy x509ChainPolicy = BuildX509ChainPolicy();
			x509ChainPolicy.VerificationFlags = X509VerificationFlags.AllowUnknownCertificateAuthority | X509VerificationFlags.IgnoreEndRevocationUnknown | X509VerificationFlags.IgnoreCertificateAuthorityRevocationUnknown;
			X509Chain x509Chain = new X509Chain(useMachineContext: true);
			x509Chain.ChainPolicy = x509ChainPolicy;
			if (!x509Chain.Build(certificate))
			{
				string chainBuildExceptionMessage = GetChainBuildExceptionMessage(x509Chain);
				throw new SecurityTokenValidationException(chainBuildExceptionMessage);
			}
			X509Certificate2 result = null;
			if (x509Chain.ChainElements != null && 0 < x509Chain.ChainElements.Count)
			{
				X509ChainElement x509ChainElement = x509Chain.ChainElements[x509Chain.ChainElements.Count - 1];
				if (x509ChainElement == null)
				{
					throw new SecurityTokenValidationException(SPResource.GetString("Cert_CertificateRootElementNotFound"));
				}
				result = x509ChainElement.Certificate;
			}
			return result;
		}
	}

	private static X509ChainPolicy BuildX509ChainPolicy()
	{
		X509ChainPolicy x509ChainPolicy = new X509ChainPolicy();
		x509ChainPolicy.VerificationFlags = X509VerificationFlags.AllowUnknownCertificateAuthority | X509VerificationFlags.IgnoreEndRevocationUnknown | X509VerificationFlags.IgnoreCertificateAuthorityRevocationUnknown;
		SPTrustedRootAuthorityManager local = SPTrustedRootAuthorityManager.Local;
		if (null != local)
		{
			try
			{
				foreach (X509Certificate2 rootCertificate in local.RootCertificates)
				{
					ULS.SendTraceTag(2360606u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding X.509 certificate thumbprint '{0}' to root authority trust", rootCertificate.Thumbprint);
					x509ChainPolicy.ExtraStore.Add(rootCertificate);
				}
			}
			catch (Exception ex)
			{
				ULSEvent.eventWSS_CertificateValidationPolicyRefreshFailure.Send(ex.Message);
				ULS.SendTraceTag(2360607u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to add trusted root certificates to validation policy: {0}", ex);
			}
		}
		return x509ChainPolicy;
	}

	private static string GetChainBuildExceptionMessage(X509Chain chain)
	{
		if (chain == null)
		{
			throw new ArgumentNullException("chain");
		}
		StringBuilder stringBuilder = new StringBuilder();
		X509ChainStatus[] chainStatus = chain.ChainStatus;
		for (int i = 0; i < chainStatus.Length; i++)
		{
			X509ChainStatus x509ChainStatus = chainStatus[i];
			stringBuilder.AppendFormat("{0}: {1}", x509ChainStatus.Status, x509ChainStatus.StatusInformation);
		}
		return stringBuilder.ToString();
	}
}
