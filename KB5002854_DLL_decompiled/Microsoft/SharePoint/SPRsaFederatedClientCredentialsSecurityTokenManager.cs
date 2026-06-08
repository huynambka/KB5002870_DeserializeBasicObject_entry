using System;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class SPRsaFederatedClientCredentialsSecurityTokenManager : FederatedClientCredentialsSecurityTokenManager
{
	public SPRsaFederatedClientCredentialsSecurityTokenManager(FederatedClientCredentials federatedClientCredentials)
		: base(federatedClientCredentials)
	{
	}

	public override SecurityTokenProvider CreateSecurityTokenProvider(SecurityTokenRequirement tokenRequirement)
	{
		if (!(((ClientCredentialsSecurityTokenManager)this).ClientCredentials is SPRsaFederatedClientCredentials sPRsaFederatedClientCredentials))
		{
			ULS.SendTraceTag(24749196u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The ClientCredentials property is not a SPRsaFederatedClientCredentials object so throwing.");
			throw new InvalidOperationException("Invalid client credentials");
		}
		if (tokenRequirement.TokenType == "http://schemas.microsoft.com/ws/2006/05/identitymodel/tokens/Rsa" && tokenRequirement.KeyType == SecurityKeyType.AsymmetricKey && sPRsaFederatedClientCredentials != null && sPRsaFederatedClientCredentials.RsaSecurityToken != null)
		{
			return new SPRsaSecurityTokenProvider(sPRsaFederatedClientCredentials.RsaSecurityToken);
		}
		return ((FederatedClientCredentialsSecurityTokenManager)this).CreateSecurityTokenProvider(tokenRequirement);
	}
}
