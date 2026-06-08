using System;
using Microsoft.IdentityModel.Protocols.WSTrust;

namespace Microsoft.SharePoint.IdentityModel;

internal abstract class SPOriginalIssuerBuilder
{
	public RequestSecurityToken RequestToken { get; protected set; }

	protected SPOriginalIssuerBuilder(RequestSecurityToken token)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		RequestToken = token;
	}

	public abstract string GetOriginalIssuer(string args = null);
}
