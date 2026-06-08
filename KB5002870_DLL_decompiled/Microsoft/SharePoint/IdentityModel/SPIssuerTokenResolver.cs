using System;
using System.Collections.ObjectModel;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.Security.Cryptography.X509Certificates;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.IdentityModel;

public class SPIssuerTokenResolver : SecurityTokenResolver
{
	private static Guid SkipValidatingTokenAgainstBadgerIssuer = new Guid("1dc9a989-63bb-444b-9634-ca1b282d56ef");

	protected override bool TryResolveSecurityKeyCore(SecurityKeyIdentifierClause keyIdentifierClause, out SecurityKey key)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(0u), ULSCat.msoulscat_WSS_Token, "keyIdentifierClause", keyIdentifierClause);
		bool flag = false;
		SecurityToken token = null;
		key = null;
		if (keyIdentifierClause is EncryptedKeyIdentifierClause)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)10, "The key identifier clause is an encrypted key identifier which we don't support.");
			return false;
		}
		if (!TryResolveToken(keyIdentifierClause, out token))
		{
			if (keyIdentifierClause.CanCreateKey)
			{
				ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)10, "The key identifier clause is embeded key which we don't support.");
				return false;
			}
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)10, "The key identifier clause could not be resolved.");
			return false;
		}
		if (token == null)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)10, "Token validation succeeded but is null.");
			return false;
		}
		if (token.SecurityKeys == null)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)10, "Token validation succeeded but security keys are null.");
			return false;
		}
		if (token.SecurityKeys.Count != 1)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)10, "The key identifier clause resolved token does not have a single key. Count: '{0}'.", new object[1] { token.SecurityKeys.Count });
			return false;
		}
		ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)100, "The key identifier clause resulve successfully.");
		key = token.SecurityKeys[0];
		return true;
	}

	protected override bool TryResolveTokenCore(SecurityKeyIdentifier keyIdentifier, out SecurityToken token)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20547477u), ULSCat.msoulscat_WSS_Token, "keyIdentifier", keyIdentifier);
		bool flag = false;
		token = null;
		if (keyIdentifier.Count != 1)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)10, "The key identifier does not have a single key. Count: '{0}'.", new object[1] { keyIdentifier.Count });
			return false;
		}
		if (!TryResolveToken(keyIdentifier[0], out token))
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)10, "Could not validate security key identifier. KeyIdentifier: '{0}'.", new object[1] { keyIdentifier.ToString() });
			return false;
		}
		ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)100, "Validated key identifier. KeyIdentifier: '{0}'.", new object[1] { keyIdentifier.ToString() });
		return true;
	}

	private bool TryResolveTokenCoreWithAccessProvider(IAccessProvider provider, SecurityKeyIdentifierClause keyIdentifierClause, out SecurityToken token)
	{
		X509Certificate2 signingCertificate = provider.SigningCertificate;
		if (TryResolveTokenCoreWithCertificate(signingCertificate, keyIdentifierClause, out token))
		{
			ULS.SendTraceTag(20547480u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)100, "Validated key identifier clause using primary certificate. CertificateName: '{0}'.", new object[1] { ((signingCertificate.SubjectName != null) ? signingCertificate.SubjectName.Name : null) ?? string.Empty });
			ULS.SendTraceTag(20547481u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)200, "Validated key identifier clause using primary certificate. CertificateInfo: '{0}'.", new object[1] { signingCertificate.ToString() });
			return true;
		}
		foreach (X509Certificate2 item in (ReadOnlyCollection<X509Certificate2>)(object)provider.AdditionalSigningCertificates)
		{
			if (TryResolveTokenCoreWithCertificate(item, keyIdentifierClause, out token))
			{
				ULS.SendTraceTag(20547482u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)100, "Validated key identifier clause using additional certificate. Certificate: '{0}'.", new object[1] { ((item.SubjectName != null) ? item.SubjectName.Name : null) ?? string.Empty });
				ULS.SendTraceTag(20547483u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)200, "Validated key identifier clause using additional certificate. CertificateInfo: '{0}'.", new object[1] { item.ToString() });
				return true;
			}
		}
		token = null;
		return false;
	}

	private bool TryResolveTokenCoreWithCertificate(X509Certificate2 certificate, SecurityKeyIdentifierClause keyIdentifierClause, out SecurityToken token)
	{
		if (keyIdentifierClause is X509ThumbprintKeyIdentifierClause x509ThumbprintKeyIdentifierClause && x509ThumbprintKeyIdentifierClause.Matches(certificate))
		{
			token = new X509SecurityToken(certificate);
			return true;
		}
		if (keyIdentifierClause is X509IssuerSerialKeyIdentifierClause x509IssuerSerialKeyIdentifierClause && x509IssuerSerialKeyIdentifierClause.Matches(certificate))
		{
			token = new X509SecurityToken(certificate);
			return true;
		}
		if (keyIdentifierClause is X509SubjectKeyIdentifierClause x509SubjectKeyIdentifierClause && x509SubjectKeyIdentifierClause.Matches(certificate))
		{
			token = new X509SecurityToken(certificate);
			return true;
		}
		if (keyIdentifierClause is X509RawDataKeyIdentifierClause x509RawDataKeyIdentifierClause && x509RawDataKeyIdentifierClause.Matches(certificate))
		{
			token = new X509SecurityToken(certificate);
			return true;
		}
		token = null;
		return false;
	}

	protected override bool TryResolveTokenCore(SecurityKeyIdentifierClause keyIdentifierClause, out SecurityToken token)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20547484u), ULSCat.msoulscat_WSS_Token, "keyIdentifierClause", keyIdentifierClause);
		token = null;
		if (!SPClaimsUtility.IsEnableOldHashedProofTokenFormat() && keyIdentifierClause is SPHashedProofSecretKeyIdentifierClause)
		{
			SPHashedProofSecretKeyIdentifierClause sPHashedProofSecretKeyIdentifierClause = keyIdentifierClause as SPHashedProofSecretKeyIdentifierClause;
			token = new SPHashedProofSecretSecurityToken(sPHashedProofSecretKeyIdentifierClause.GetKeyBytes());
			return true;
		}
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		foreach (SPTrustedLoginProvider item in (SPPersistedObjectCollection<SPTrustedLoginProvider>)(object)local.TrustedLoginProviders)
		{
			if (TryResolveTokenCoreWithAccessProvider((IAccessProvider)(object)item, keyIdentifierClause, out token))
			{
				ULS.SendTraceTag(20547485u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)100, "Validated key identifier clause using trusted login provider. KeyIdentifierClause: '{0}', LoginProvider: '{1}'.", new object[2]
				{
					keyIdentifierClause.ToString(),
					((SPPersistedObject)item).Name
				});
				return true;
			}
		}
		foreach (SPTrustedSecurityTokenService item2 in (SPPersistedObjectCollection<SPTrustedSecurityTokenService>)(object)local.TrustedSecurityTokenServices)
		{
			if (!SPKillSwitch.IsActivated(SkipValidatingTokenAgainstBadgerIssuer, "1/30/2018", "SkipValidatingTokenAgainstBadgerIssuer") && string.Equals(((SPPersistedObject)item2).Name, "Badger-Trust", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(35734034u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)100, "Skip validating token against Badger trusted issuer. KeyIdentifierClause: '{0}', ServiceName: '{1}'.", new object[2]
				{
					keyIdentifierClause.ToString(),
					((SPPersistedObject)item2).Name
				});
			}
			else if (TryResolveTokenCoreWithAccessProvider((IAccessProvider)(object)item2, keyIdentifierClause, out token))
			{
				ULS.SendTraceTag(20547486u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)100, "Validated key identifier clause using trusted security token service. KeyIdentifierClause: '{0}', ServiceName: '{1}'.", new object[2]
				{
					keyIdentifierClause.ToString(),
					((SPPersistedObject)item2).Name
				});
				return true;
			}
		}
		if (TryResolveTokenCoreWithAccessProvider((IAccessProvider)(object)local.LocalLoginProvider, keyIdentifierClause, out token))
		{
			ULS.SendTraceTag(20547487u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)100, "Validated key identifier clause using local data. KeyIdentifierClause: '{0}'.", new object[1] { keyIdentifierClause.ToString() });
			return true;
		}
		ULS.SendTraceTag(20547488u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Token, (ULSTraceLevel)10, "Could not validate security key identifier clause. KeyIdentifierClause: '{0}'.", new object[1] { keyIdentifierClause.ToString() });
		return false;
	}
}
