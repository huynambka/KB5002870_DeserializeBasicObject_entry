using System;
using System.IdentityModel.Tokens;
using System.Web;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.SharePoint.IdentityModel;

internal class SPPassiveIssuerNameRegistry : IssuerNameRegistry
{
	internal SPPassiveIssuerNameRegistry()
	{
	}

	private static IssuerNameRegistry GetIssuerNameRegistryForContext(Uri context)
	{
		IssuerNameRegistry val = null;
		if (null != context && context.AbsolutePath.IndexOf("_trust", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return SPIssuerNameRegistry.LoginIssuerNameRegistry;
		}
		return SPIssuerNameRegistry.LocalIssuerNameRegistry;
	}

	public override string GetIssuerName(SecurityToken securityToken)
	{
		Uri context = null;
		if (HttpContext.Current != null)
		{
			context = HttpContext.Current.Request.Url;
		}
		return GetIssuerNameRegistryForContext(context).GetIssuerName(securityToken);
	}

	public override string GetIssuerName(SecurityToken securityToken, string requestedIssuerName)
	{
		Uri context = null;
		if (HttpContext.Current != null)
		{
			context = HttpContext.Current.Request.Url;
		}
		return GetIssuerNameRegistryForContext(context).GetIssuerName(securityToken, requestedIssuerName);
	}
}
