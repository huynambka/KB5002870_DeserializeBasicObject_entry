using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPOriginalIssuers
{
	internal const char OriginalIssuerSeperator = ':';

	internal const int MaxOriginalIssuerLength = 50;

	public static bool Equals(string issuerOne, string issuerTwo)
	{
		bool flag = false;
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

	public static bool DoesIssuerTypeNeedIdentifier(SPOriginalIssuerType type)
	{
		bool flag = false;
		switch (type)
		{
		case SPOriginalIssuerType.SecurityTokenService:
		case SPOriginalIssuerType.Windows:
			return false;
		case SPOriginalIssuerType.ClaimProvider:
		case SPOriginalIssuerType.Forms:
		case SPOriginalIssuerType.TrustedProvider:
			return true;
		default:
			throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerTypeArgument"), "type");
		}
	}

	public static bool IsValidIssuer(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
		}
		bool flag = true;
		SPOriginalIssuerType issuerType = GetIssuerType(value);
		string issuerIdentifier = GetIssuerIdentifier(value);
		switch (issuerType)
		{
		case SPOriginalIssuerType.SecurityTokenService:
		case SPOriginalIssuerType.Windows:
			return true;
		case SPOriginalIssuerType.ClaimProvider:
		case SPOriginalIssuerType.Forms:
		case SPOriginalIssuerType.TrustedProvider:
			return IsValidIssuerIdentifier(issuerIdentifier);
		default:
			return false;
		}
	}

	public static string Format(SPOriginalIssuerType type)
	{
		string empty = string.Empty;
		if (type == SPOriginalIssuerType.SecurityTokenService || type == SPOriginalIssuerType.Windows)
		{
			return Enum.GetName(typeof(SPOriginalIssuerType), type);
		}
		throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerTypeArgument"), "type");
	}

	public static string Format(SPOriginalIssuerType type, string identifier)
	{
		string empty = string.Empty;
		switch (type)
		{
		case SPOriginalIssuerType.SecurityTokenService:
		case SPOriginalIssuerType.Windows:
			return Enum.GetName(typeof(SPOriginalIssuerType), type);
		case SPOriginalIssuerType.ClaimProvider:
		case SPOriginalIssuerType.Forms:
		case SPOriginalIssuerType.TrustedProvider:
			if (identifier == null)
			{
				throw new ArgumentNullException("identifier");
			}
			if (string.IsNullOrEmpty(identifier))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "identifier");
			}
			if (!IsValidIssuerIdentifier(identifier))
			{
				throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument"), "identifier");
			}
			return Enum.GetName(typeof(SPOriginalIssuerType), type) + new string(new char[1] { ':' }) + identifier;
		default:
			throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerTypeArgument"), "type");
		}
	}

	public static bool IsIssuerType(SPOriginalIssuerType type, string issuer)
	{
		if (issuer == null)
		{
			throw new ArgumentNullException("issuer");
		}
		if (string.IsNullOrEmpty(issuer))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "issuer");
		}
		bool result = false;
		SPOriginalIssuerType issuerType = GetIssuerType(issuer);
		if (issuerType == type)
		{
			result = true;
		}
		return result;
	}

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
		if (string.Equals(text, "LOCAL AUTHORITY", StringComparison.OrdinalIgnoreCase))
		{
			return SPOriginalIssuerType.Unknown;
		}
		if (string.Equals(text, "ClaimProvider", StringComparison.OrdinalIgnoreCase))
		{
			return SPOriginalIssuerType.ClaimProvider;
		}
		if (string.Equals(text, "Forms", StringComparison.OrdinalIgnoreCase))
		{
			return SPOriginalIssuerType.Forms;
		}
		if (string.Equals(text, "SecurityTokenService", StringComparison.OrdinalIgnoreCase))
		{
			return SPOriginalIssuerType.SecurityTokenService;
		}
		if (string.Equals(text, "TrustedProvider", StringComparison.OrdinalIgnoreCase))
		{
			return SPOriginalIssuerType.TrustedProvider;
		}
		if (string.Equals(text, "Windows", StringComparison.OrdinalIgnoreCase))
		{
			return SPOriginalIssuerType.Windows;
		}
		return SPOriginalIssuerType.Unknown;
	}

	internal static SPOriginalIssuerType GetOriginalIssuerTypeForIdentityProviderType(string identityProviderType)
	{
		if (string.IsNullOrEmpty(identityProviderType))
		{
			throw new ArgumentNullException("identityProviderType");
		}
		if (string.Equals(identityProviderType, SPIdentityProviderTypes.Windows, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(3526937u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPOriginalIssuers: Mapped identity provider '{0}' to Original issuer '{1}'.", identityProviderType, SPOriginalIssuerType.Windows.ToString());
			return SPOriginalIssuerType.Windows;
		}
		if (string.Equals(identityProviderType, SPIdentityProviderTypes.Forms, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(3526938u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPOriginalIssuers: Mapped identity provider '{0}' to Original issuer '{1}'.", identityProviderType, SPOriginalIssuerType.Forms.ToString());
			return SPOriginalIssuerType.Forms;
		}
		if (string.Equals(identityProviderType, SPIdentityProviderTypes.Trusted, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(3526939u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPOriginalIssuers: Mapped identity provider '{0}' to Original issuer '{1}'.", identityProviderType, SPOriginalIssuerType.TrustedProvider.ToString());
			return SPOriginalIssuerType.TrustedProvider;
		}
		ULS.SendTraceTag(3526940u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOriginalIssuers: Couldn't map '{0}' to a valid identity provider type.", identityProviderType);
		throw new ArgumentException(null, "identityProviderType");
	}

	public static bool IsValidIssuerIdentifier(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentNullException("value");
		}
		bool result = true;
		for (int i = 0; i < value.Length; i++)
		{
			if (!SPClaimEncodingManager.IsFormsEncodedClaimSafeCharacter(value[i]))
			{
				result = false;
				break;
			}
		}
		if (!value.Equals(value.Trim(), StringComparison.Ordinal))
		{
			result = false;
		}
		return result;
	}

	public static string GetIssuerIdentifier(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentNullException("value");
		}
		string text = null;
		int num = value.IndexOf(':');
		if (num != -1)
		{
			return value.Substring(num + 1);
		}
		return string.Empty;
	}
}
