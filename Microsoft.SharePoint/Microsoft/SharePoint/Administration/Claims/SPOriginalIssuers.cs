using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B4F RID: 6991
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPOriginalIssuers
	{
		// Token: 0x0601164E RID: 71246 RVA: 0x006C57F4 File Offset: 0x006C39F4
		public static bool Equals(string issuerOne, string issuerTwo)
		{
			if (issuerOne == null)
			{
				throw new ArgumentNullException("issuerOne");
			}
			if (issuerTwo == null)
			{
				throw new ArgumentNullException("issuerTwo");
			}
			return string.Equals(issuerOne, issuerTwo, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x0601164F RID: 71247 RVA: 0x006C582C File Offset: 0x006C3A2C
		public static bool DoesIssuerTypeNeedIdentifier(SPOriginalIssuerType type)
		{
			if (type != SPOriginalIssuerType.ClaimProvider && type != SPOriginalIssuerType.Forms)
			{
				switch (type)
				{
				case SPOriginalIssuerType.SecurityTokenService:
				case SPOriginalIssuerType.Windows:
					return false;
				case SPOriginalIssuerType.TrustedProvider:
					goto IL_0031;
				}
				throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerTypeArgument", new object[0]), "type");
			}
			IL_0031:
			return true;
		}

		// Token: 0x06011650 RID: 71248 RVA: 0x006C588C File Offset: 0x006C3A8C
		public static bool IsValidIssuer(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
			}
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(value);
			string issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(value);
			SPOriginalIssuerType sporiginalIssuerType = issuerType;
			if (sporiginalIssuerType != SPOriginalIssuerType.ClaimProvider && sporiginalIssuerType != SPOriginalIssuerType.Forms)
			{
				switch (sporiginalIssuerType)
				{
				case SPOriginalIssuerType.SecurityTokenService:
				case SPOriginalIssuerType.Windows:
					return true;
				case SPOriginalIssuerType.TrustedProvider:
					goto IL_0070;
				}
				return false;
			}
			IL_0070:
			return SPOriginalIssuers.IsValidIssuerIdentifier(issuerIdentifier);
		}

		// Token: 0x06011651 RID: 71249 RVA: 0x006C5918 File Offset: 0x006C3B18
		public static string Format(SPOriginalIssuerType type)
		{
			string empty = string.Empty;
			if (type == SPOriginalIssuerType.SecurityTokenService || type == SPOriginalIssuerType.Windows)
			{
				return Enum.GetName(typeof(SPOriginalIssuerType), type);
			}
			throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerTypeArgument", new object[0]), "type");
		}

		// Token: 0x06011652 RID: 71250 RVA: 0x006C596C File Offset: 0x006C3B6C
		public static string Format(SPOriginalIssuerType type, string identifier)
		{
			string empty = string.Empty;
			if (type != SPOriginalIssuerType.ClaimProvider && type != SPOriginalIssuerType.Forms)
			{
				switch (type)
				{
				case SPOriginalIssuerType.SecurityTokenService:
				case SPOriginalIssuerType.Windows:
					return Enum.GetName(typeof(SPOriginalIssuerType), type);
				case SPOriginalIssuerType.TrustedProvider:
					goto IL_004F;
				}
				throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerTypeArgument", new object[0]), "type");
			}
			IL_004F:
			if (identifier == null)
			{
				throw new ArgumentNullException("identifier");
			}
			if (string.IsNullOrEmpty(identifier))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "identifier");
			}
			if (!SPOriginalIssuers.IsValidIssuerIdentifier(identifier))
			{
				throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument", new object[0]), "identifier");
			}
			return Enum.GetName(typeof(SPOriginalIssuerType), type) + new string(new char[] { ':' }) + identifier;
		}

		// Token: 0x06011653 RID: 71251 RVA: 0x006C5A68 File Offset: 0x006C3C68
		public static bool IsIssuerType(SPOriginalIssuerType type, string issuer)
		{
			if (issuer == null)
			{
				throw new ArgumentNullException("issuer");
			}
			if (string.IsNullOrEmpty(issuer))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "issuer");
			}
			bool flag = false;
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(issuer);
			if (issuerType == type)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06011654 RID: 71252 RVA: 0x006C5AB8 File Offset: 0x006C3CB8
		public static SPOriginalIssuerType GetIssuerType(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value");
			}
			if (value == "CN=SharePoint Security Token Service, OU=SharePoint, O=Microsoft, C=US")
			{
				return SPOriginalIssuerType.Unknown;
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
			SPOriginalIssuerType sporiginalIssuerType;
			if (string.Equals(text, "LOCAL AUTHORITY", StringComparison.OrdinalIgnoreCase))
			{
				sporiginalIssuerType = SPOriginalIssuerType.Unknown;
			}
			else if (string.Equals(text, "ClaimProvider", StringComparison.OrdinalIgnoreCase))
			{
				sporiginalIssuerType = SPOriginalIssuerType.ClaimProvider;
			}
			else if (string.Equals(text, "Forms", StringComparison.OrdinalIgnoreCase))
			{
				sporiginalIssuerType = SPOriginalIssuerType.Forms;
			}
			else if (string.Equals(text, "SecurityTokenService", StringComparison.OrdinalIgnoreCase))
			{
				sporiginalIssuerType = SPOriginalIssuerType.SecurityTokenService;
			}
			else if (string.Equals(text, "TrustedProvider", StringComparison.OrdinalIgnoreCase))
			{
				sporiginalIssuerType = SPOriginalIssuerType.TrustedProvider;
			}
			else if (string.Equals(text, "Windows", StringComparison.OrdinalIgnoreCase))
			{
				sporiginalIssuerType = SPOriginalIssuerType.Windows;
			}
			else
			{
				sporiginalIssuerType = SPOriginalIssuerType.Unknown;
			}
			return sporiginalIssuerType;
		}

		// Token: 0x06011655 RID: 71253 RVA: 0x006C5B88 File Offset: 0x006C3D88
		internal static SPOriginalIssuerType GetOriginalIssuerTypeForIdentityProviderType(string identityProviderType)
		{
			if (string.IsNullOrEmpty(identityProviderType))
			{
				throw new ArgumentNullException("identityProviderType");
			}
			if (string.Equals(identityProviderType, SPIdentityProviderTypes.Windows, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(3526937U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPOriginalIssuers: Mapped identity provider '{0}' to Original issuer '{1}'.", new object[]
				{
					identityProviderType,
					SPOriginalIssuerType.Windows.ToString()
				});
				return SPOriginalIssuerType.Windows;
			}
			if (string.Equals(identityProviderType, SPIdentityProviderTypes.Forms, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(3526938U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPOriginalIssuers: Mapped identity provider '{0}' to Original issuer '{1}'.", new object[]
				{
					identityProviderType,
					SPOriginalIssuerType.Forms.ToString()
				});
				return SPOriginalIssuerType.Forms;
			}
			if (string.Equals(identityProviderType, SPIdentityProviderTypes.Trusted, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(3526939U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPOriginalIssuers: Mapped identity provider '{0}' to Original issuer '{1}'.", new object[]
				{
					identityProviderType,
					SPOriginalIssuerType.TrustedProvider.ToString()
				});
				return SPOriginalIssuerType.TrustedProvider;
			}
			ULS.SendTraceTag(3526940U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOriginalIssuers: Couldn't map '{0}' to a valid identity provider type.", new object[] { identityProviderType });
			throw new ArgumentException(null, "identityProviderType");
		}

		// Token: 0x06011656 RID: 71254 RVA: 0x006C5CA4 File Offset: 0x006C3EA4
		public static bool IsValidIssuerIdentifier(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value");
			}
			bool flag = true;
			for (int i = 0; i < value.Length; i++)
			{
				if (!SPClaimEncodingManager.IsFormsEncodedClaimSafeCharacter(value[i]))
				{
					flag = false;
					break;
				}
			}
			if (!value.Equals(value.Trim(), StringComparison.Ordinal))
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06011657 RID: 71255 RVA: 0x006C5CFC File Offset: 0x006C3EFC
		public static string GetIssuerIdentifier(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value");
			}
			int num = value.IndexOf(':');
			string text;
			if (num != -1)
			{
				text = value.Substring(num + 1);
			}
			else
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0400B769 RID: 46953
		internal const char OriginalIssuerSeperator = ':';

		// Token: 0x0400B76A RID: 46954
		internal const int MaxOriginalIssuerLength = 50;
	}
}
