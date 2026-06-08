using System;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.ServiceModel.Description;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal sealed class SPRsaFederatedClientCredentials : FederatedClientCredentials
{
	private RsaSecurityToken m_RsaSecurityToken;

	public RsaSecurityToken RsaSecurityToken => m_RsaSecurityToken;

	public SPRsaFederatedClientCredentials(RsaSecurityToken rsaSecurityToken)
	{
		if (rsaSecurityToken == null)
		{
			ULS.SendTraceTag(24749194u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The rsaSecurityToken is null so throwing.");
			throw new ArgumentNullException("rsaSecurityToken");
		}
		m_RsaSecurityToken = rsaSecurityToken;
	}

	public SPRsaFederatedClientCredentials(ClientCredentials other)
		: base(other)
	{
		if (!(other is SPRsaFederatedClientCredentials sPRsaFederatedClientCredentials))
		{
			ULS.SendTraceTag(24749195u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The other is not a SPRsaFederatedClientCredentials object so throwing.");
			throw new ArgumentOutOfRangeException("other");
		}
		m_RsaSecurityToken = sPRsaFederatedClientCredentials.RsaSecurityToken;
	}

	public override SecurityTokenManager CreateSecurityTokenManager()
	{
		return (SecurityTokenManager)(object)new SPRsaFederatedClientCredentialsSecurityTokenManager((FederatedClientCredentials)(object)this);
	}

	protected override ClientCredentials CloneCore()
	{
		return (ClientCredentials)(object)new SPRsaFederatedClientCredentials((ClientCredentials)(object)this);
	}
}
