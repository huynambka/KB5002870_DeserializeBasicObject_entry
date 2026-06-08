using System;
using System.Security;
using Microsoft.IdentityModel.SecurityTokenService;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPSymmetricKeyClaimHandler
{
	private X509EncryptingCredentials _credentials;

	public SPSymmetricKeyClaimHandler(X509EncryptingCredentials credentials)
	{
		_credentials = credentials;
	}

	public SPSymmetricKeyClaim GenerateSymmetricKey()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		SecureString secureString = SPApplicationSecretManager.GenerateSecret(32);
		string s = SPSecureString.ToString(secureString);
		return new SPSymmetricKeyClaim(Convert.FromBase64String(s), _credentials);
	}
}
