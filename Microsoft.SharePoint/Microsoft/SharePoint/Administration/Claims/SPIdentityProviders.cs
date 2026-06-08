using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B4D RID: 6989
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPIdentityProviders
	{
		// Token: 0x0601164A RID: 71242 RVA: 0x006C55C4 File Offset: 0x006C37C4
		public static string Format(string type, string identifier)
		{
			if (string.IsNullOrEmpty(type))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "type");
			}
			string text = string.Empty;
			if (type.Equals(SPIdentityProviderTypes.Windows, StringComparison.OrdinalIgnoreCase))
			{
				text = SPIdentityProviderTypes.Windows;
			}
			else if (type.Equals(SPIdentityProviderTypes.Trusted, StringComparison.OrdinalIgnoreCase))
			{
				if (string.IsNullOrEmpty(identifier))
				{
					throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "identifier");
				}
				text = SPIdentityProviderTypes.Trusted + ':' + identifier;
			}
			else
			{
				if (!type.Equals(SPIdentityProviderTypes.Forms, StringComparison.OrdinalIgnoreCase))
				{
					throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerTypeArgument", new object[0]), "type");
				}
				if (string.IsNullOrEmpty(identifier))
				{
					throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "identifier");
				}
				text = SPIdentityProviderTypes.Forms + ':' + identifier;
			}
			return text;
		}

		// Token: 0x0601164B RID: 71243 RVA: 0x006C56BC File Offset: 0x006C38BC
		public static bool DoesIdentityProviderTypeRequireIdentifierstring(string identityProviderType)
		{
			if (identityProviderType == null)
			{
				throw new ArgumentNullException("identityProviderType");
			}
			if (string.IsNullOrEmpty(identityProviderType))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "identityProviderType");
			}
			bool flag;
			if (string.Equals(identityProviderType, SPIdentityProviderTypes.Windows, StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
			}
			else if (string.Equals(identityProviderType, SPIdentityProviderTypes.Trusted, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			else
			{
				if (!string.Equals(identityProviderType, SPIdentityProviderTypes.Forms, StringComparison.OrdinalIgnoreCase))
				{
					throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerTypeArgument", new object[0]), "identityProviderType");
				}
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601164C RID: 71244 RVA: 0x006C5750 File Offset: 0x006C3950
		public static string GetIdentityProviderType(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value");
			}
			int num = value.IndexOf(':');
			string text = value;
			if (num != -1)
			{
				text = value.Substring(0, num);
			}
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentException(null, "value");
			}
			string text2;
			if (string.Equals(text, SPIdentityProviderTypes.Windows, StringComparison.OrdinalIgnoreCase))
			{
				text2 = SPIdentityProviderTypes.Windows;
			}
			else if (string.Equals(text, SPIdentityProviderTypes.Forms, StringComparison.OrdinalIgnoreCase))
			{
				text2 = SPIdentityProviderTypes.Forms;
			}
			else
			{
				if (!string.Equals(text, SPIdentityProviderTypes.Trusted, StringComparison.OrdinalIgnoreCase))
				{
					throw new ArgumentException(null, "value");
				}
				text2 = SPIdentityProviderTypes.Trusted;
			}
			return text2;
		}

		// Token: 0x0601164D RID: 71245 RVA: 0x006C57EB File Offset: 0x006C39EB
		public static string GetIdentityProviderIdentifier(string value)
		{
			return SPOriginalIssuers.GetIssuerIdentifier(value);
		}
	}
}
