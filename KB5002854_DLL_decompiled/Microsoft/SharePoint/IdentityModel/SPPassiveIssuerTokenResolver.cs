using System;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.Security.Cryptography.X509Certificates;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel.Pages;

namespace Microsoft.SharePoint.IdentityModel;

[Obsolete("Not in use.", false)]
public class SPPassiveIssuerTokenResolver : SecurityTokenResolver
{
	private bool TryResolveTokenCoreWithAccessProvider(IAccessProvider provider, SecurityKeyIdentifierClause keyIdentifierClause, out SecurityToken token)
	{
		X509Certificate2 signingCertificate = provider.SigningCertificate;
		if (keyIdentifierClause is X509ThumbprintKeyIdentifierClause x509ThumbprintKeyIdentifierClause && x509ThumbprintKeyIdentifierClause.Matches(signingCertificate))
		{
			token = new X509SecurityToken(signingCertificate);
			return true;
		}
		if (keyIdentifierClause is X509IssuerSerialKeyIdentifierClause x509IssuerSerialKeyIdentifierClause && x509IssuerSerialKeyIdentifierClause.Matches(signingCertificate))
		{
			token = new X509SecurityToken(signingCertificate);
			return true;
		}
		if (keyIdentifierClause is X509SubjectKeyIdentifierClause x509SubjectKeyIdentifierClause && x509SubjectKeyIdentifierClause.Matches(signingCertificate))
		{
			token = new X509SecurityToken(signingCertificate);
			return true;
		}
		if (keyIdentifierClause is X509RawDataKeyIdentifierClause x509RawDataKeyIdentifierClause && x509RawDataKeyIdentifierClause.Matches(signingCertificate))
		{
			token = new X509SecurityToken(signingCertificate);
			return true;
		}
		token = null;
		return false;
	}

	protected override bool TryResolveSecurityKeyCore(SecurityKeyIdentifierClause keyIdentifierClause, out SecurityKey key)
	{
		if (keyIdentifierClause == null)
		{
			throw new ArgumentNullException("keyIdentifierClause");
		}
		bool flag = false;
		SecurityToken token = null;
		key = null;
		if (keyIdentifierClause is EncryptedKeyIdentifierClause)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "The key identifier clause is an encrypted key identifier which we don't support.");
			return false;
		}
		if (!TryResolveToken(keyIdentifierClause, out token))
		{
			if (keyIdentifierClause.CanCreateKey)
			{
				ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "The key identifier clause is embeded key which we don't support.");
				return false;
			}
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "The key identifier clause could not be resolved.");
			return false;
		}
		if (token == null)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token validation succeeded but is null.");
			return false;
		}
		if (token.SecurityKeys == null)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token validation succeeded but security keys are null.");
			return false;
		}
		if (token.SecurityKeys.Count != 1)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "The key identifier clause resolved token does not have a single key. Count: '{0}'.", new object[1] { token.SecurityKeys.Count });
			return false;
		}
		ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "The key identifier clause resulve successfully.");
		key = token.SecurityKeys[0];
		return true;
	}

	protected override bool TryResolveTokenCore(SecurityKeyIdentifier keyIdentifier, out SecurityToken token)
	{
		if (keyIdentifier == null)
		{
			throw new ArgumentNullException("keyIdentifier");
		}
		bool flag = false;
		token = null;
		if (keyIdentifier.Count != 1)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "The key identifier does not have a single key. Count: '{0}'.", new object[1] { keyIdentifier.Count });
			return false;
		}
		if (!TryResolveToken(keyIdentifier[0], out token))
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Could not validate security key identifier. KeyIdentifier: '{0}'.", new object[1] { keyIdentifier.ToString() });
			return false;
		}
		ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Validated key identifier. KeyIdentifier: '{0}'.", new object[1] { keyIdentifier.ToString() });
		return true;
	}

	protected override bool TryResolveTokenCore(SecurityKeyIdentifierClause keyIdentifierClause, out SecurityToken token)
	{
		if (keyIdentifierClause == null)
		{
			throw new ArgumentNullException("keyIdentifierClause");
		}
		bool flag = false;
		token = null;
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		if (TrustedProviderSignInPage.IsTrustedPageRequest())
		{
			foreach (SPTrustedLoginProvider item in (SPPersistedObjectCollection<SPTrustedLoginProvider>)(object)local.TrustedLoginProviders)
			{
				if (TryResolveTokenCoreWithAccessProvider((IAccessProvider)(object)item, keyIdentifierClause, out token))
				{
					ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "The key identifier clause matches a trusted provider. Name: '{0}'.", new object[1] { ((SPPersistedObject)item).Name });
					flag = true;
					break;
				}
			}
		}
		if (!flag && TryResolveTokenCoreWithAccessProvider((IAccessProvider)(object)local.LocalLoginProvider, keyIdentifierClause, out token))
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "The key identifier clause matches the local provider.");
			flag = true;
		}
		return flag;
	}
}
