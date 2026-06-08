using System;
using System.IdentityModel.Tokens;
using System.Security.Cryptography.X509Certificates;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.IdentityModel;

internal class SPLocalIssuerNameRegistry : IssuerNameRegistry
{
	private static readonly Guid UseAdditionalSigningCertificates = new Guid("17187308-266d-4836-bf86-25218f9935ac");

	internal SPLocalIssuerNameRegistry()
	{
	}

	public override string GetIssuerName(SecurityToken securityToken)
	{
		string text = null;
		return ((IssuerNameRegistry)this).GetIssuerName(securityToken, (string)null);
	}

	public override string GetIssuerName(SecurityToken securityToken, string requestedIssuerName)
	{
		if (!(securityToken is X509SecurityToken x509SecurityToken))
		{
			throw new ArgumentException(null, "securityToken");
		}
		IAccessProvider localLoginProviderOrThrow = SPSecurityTokenServiceManager.Local.LocalLoginProviderOrThrow;
		if (!SPKillSwitch.IsActivated(UseAdditionalSigningCertificates, "02/27/2017", "AuthZenUseAdditionalSigningCertificatesForProofToken."))
		{
			if (localLoginProviderOrThrow.SigningCertificate.Equals(x509SecurityToken.Certificate))
			{
				ULS.SendTraceTag(21845638u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPPassiveIssuerNameRegistry: Certificate matched with Signing Certificate of Local Issuer.");
				return localLoginProviderOrThrow.Name;
			}
			if (localLoginProviderOrThrow.AdditionalSigningCertificates == null)
			{
				ULS.SendTraceTag(21845639u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPPassiveIssuerNameRegistry: No additional certificate found for Local Issuer.");
				throw new SecurityTokenException(SPResource.GetString("IssuerIsNotTrusted"));
			}
			foreach (X509Certificate2 additionalSigningCertificate in localLoginProviderOrThrow.AdditionalSigningCertificates)
			{
				if (additionalSigningCertificate != null && additionalSigningCertificate.Equals(x509SecurityToken.Certificate))
				{
					ULS.SendTraceTag(21845640u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPPassiveIssuerNameRegistry: Certificate matched with additional signing certificates of Local Issuer.");
					return localLoginProviderOrThrow.Name;
				}
			}
			ULS.SendTraceTag(21845641u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPPassiveIssuerNameRegistry: No certificate matched with Local Issuer.");
			throw new SecurityTokenException(SPResource.GetString("IssuerIsNotTrusted"));
		}
		if (!localLoginProviderOrThrow.SigningCertificate.Equals(x509SecurityToken.Certificate))
		{
			throw new SecurityTokenException(SPResource.GetString("IssuerIsNotTrusted"));
		}
		return localLoginProviderOrThrow.Name;
	}
}
