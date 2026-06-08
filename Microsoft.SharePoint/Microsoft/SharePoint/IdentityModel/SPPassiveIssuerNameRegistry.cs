using System;
using System.IdentityModel.Tokens;
using System.Web;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B5A RID: 7002
	internal class SPPassiveIssuerNameRegistry : Microsoft.IdentityModel.Tokens.IssuerNameRegistry
	{
		// Token: 0x06011662 RID: 71266 RVA: 0x006C5FAC File Offset: 0x006C41AC
		internal SPPassiveIssuerNameRegistry()
		{
		}

		// Token: 0x06011663 RID: 71267 RVA: 0x006C5FB4 File Offset: 0x006C41B4
		private static Microsoft.IdentityModel.Tokens.IssuerNameRegistry GetIssuerNameRegistryForContext(Uri context)
		{
			Microsoft.IdentityModel.Tokens.IssuerNameRegistry issuerNameRegistry;
			if (null != context && context.AbsolutePath.IndexOf("_trust", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				issuerNameRegistry = SPIssuerNameRegistry.LoginIssuerNameRegistry;
			}
			else
			{
				issuerNameRegistry = SPIssuerNameRegistry.LocalIssuerNameRegistry;
			}
			return issuerNameRegistry;
		}

		// Token: 0x06011664 RID: 71268 RVA: 0x006C5FF0 File Offset: 0x006C41F0
		public override string GetIssuerName(SecurityToken securityToken)
		{
			Uri uri = null;
			if (HttpContext.Current != null)
			{
				uri = HttpContext.Current.Request.Url;
			}
			return SPPassiveIssuerNameRegistry.GetIssuerNameRegistryForContext(uri).GetIssuerName(securityToken);
		}

		// Token: 0x06011665 RID: 71269 RVA: 0x006C6024 File Offset: 0x006C4224
		public override string GetIssuerName(SecurityToken securityToken, string requestedIssuerName)
		{
			Uri uri = null;
			if (HttpContext.Current != null)
			{
				uri = HttpContext.Current.Request.Url;
			}
			return SPPassiveIssuerNameRegistry.GetIssuerNameRegistryForContext(uri).GetIssuerName(securityToken, requestedIssuerName);
		}
	}
}
