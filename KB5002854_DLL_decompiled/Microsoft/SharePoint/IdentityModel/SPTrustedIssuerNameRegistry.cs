using System;
using System.IdentityModel.Tokens;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel.Security.Tokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal class SPTrustedIssuerNameRegistry<T> : IssuerNameRegistry where T : SPTrustedProviderBase
{
	private SPTrustedProviderCollection<T> m_TrustedIssuerCollection;

	public SPTrustedIssuerNameRegistry(SPTrustedProviderCollection<T> trustedIssuers)
	{
		if (trustedIssuers == null)
		{
			throw new ArgumentNullException("trustedIssuers");
		}
		m_TrustedIssuerCollection = trustedIssuers;
	}

	public override string GetIssuerName(SecurityToken securityToken, string requestedIssuerName)
	{
		using (new SPMonitoredScope("SPTrustedIssuerNameRegistry.GetIssuerName"))
		{
			if (!SPFarm.CheckFlag((ServerDebugFlags)53011) && securityToken is BinarySecretSecurityToken)
			{
				return "00000003-0000-0ff1-ce00-000000000000";
			}
			if (!(securityToken is X509SecurityToken x509SecurityToken))
			{
				throw new ArgumentException(null, "securityToken");
			}
			IAccessProvider localLoginProviderOrThrow = SPSecurityTokenServiceManager.Local.LocalLoginProviderOrThrow;
			if (CertificateMatchesIssuer(localLoginProviderOrThrow, x509SecurityToken.Certificate))
			{
				return localLoginProviderOrThrow.Name;
			}
			localLoginProviderOrThrow = ((requestedIssuerName != null) ? m_TrustedIssuerCollection.GetProviderBySigningCertificate(x509SecurityToken.Certificate, requestedIssuerName) : m_TrustedIssuerCollection.GetProviderBySigningCertificate(x509SecurityToken.Certificate));
			if (localLoginProviderOrThrow == null)
			{
				throw new SecurityTokenException(SPResource.GetString("IssuerIsNotTrusted"));
			}
			return localLoginProviderOrThrow.Name;
		}
	}

	public override string GetIssuerName(SecurityToken securityToken)
	{
		return ((IssuerNameRegistry)this).GetIssuerName(securityToken, (string)null);
	}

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
		foreach (X509Certificate2 additionalSigningCertificate in issuer.AdditionalSigningCertificates)
		{
			if (additionalSigningCertificate.Equals(certificate))
			{
				return true;
			}
		}
		return false;
	}
}
