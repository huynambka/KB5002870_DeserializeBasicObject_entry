using System;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPSymmetricKeyIssuerTokenResolver : SecurityTokenResolver
{
	private SecurityToken _issuerToken;

	private SPSymmetricKeyIssuerTokenResolver(SecurityToken securityToken)
	{
		_issuerToken = securityToken;
	}

	public static SPSymmetricKeyIssuerTokenResolver Create(SecurityToken securityToken)
	{
		if (securityToken == null)
		{
			throw new ArgumentNullException("securityToken");
		}
		if (securityToken.SecurityKeys == null || securityToken.SecurityKeys.Count < 1)
		{
			throw new ArgumentException(null, "securityToken");
		}
		ULS.SendTraceTag(3536897u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPSymmetricKeyIssuerTokenResolver: Created SymmetricKeyIssuerTokenResolver for issuerToken: '{0}' with '{1}' security keys.", securityToken, securityToken.SecurityKeys.Count);
		return new SPSymmetricKeyIssuerTokenResolver(securityToken);
	}

	protected override bool TryResolveSecurityKeyCore(SecurityKeyIdentifierClause keyIdentifierClause, out SecurityKey key)
	{
		key = _issuerToken.SecurityKeys[0];
		return true;
	}

	protected override bool TryResolveTokenCore(SecurityKeyIdentifierClause keyIdentifierClause, out SecurityToken token)
	{
		token = _issuerToken;
		return true;
	}

	protected override bool TryResolveTokenCore(SecurityKeyIdentifier keyIdentifier, out SecurityToken token)
	{
		token = _issuerToken;
		return true;
	}
}
