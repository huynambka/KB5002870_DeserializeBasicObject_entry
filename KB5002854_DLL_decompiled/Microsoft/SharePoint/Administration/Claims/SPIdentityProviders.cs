using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPIdentityProviders
{
	public static string Format(string type, string identifier)
	{
		if (string.IsNullOrEmpty(type))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "type");
		}
		string empty = string.Empty;
		if (type.Equals(SPIdentityProviderTypes.Windows, StringComparison.OrdinalIgnoreCase))
		{
			return SPIdentityProviderTypes.Windows;
		}
		if (type.Equals(SPIdentityProviderTypes.Trusted, StringComparison.OrdinalIgnoreCase))
		{
			if (string.IsNullOrEmpty(identifier))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "identifier");
			}
			return SPIdentityProviderTypes.Trusted + ':' + identifier;
		}
		if (type.Equals(SPIdentityProviderTypes.Forms, StringComparison.OrdinalIgnoreCase))
		{
			if (string.IsNullOrEmpty(identifier))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "identifier");
			}
			return SPIdentityProviderTypes.Forms + ':' + identifier;
		}
		throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerTypeArgument"), "type");
	}

	public static bool DoesIdentityProviderTypeRequireIdentifierstring(string identityProviderType)
	{
		if (identityProviderType == null)
		{
			throw new ArgumentNullException("identityProviderType");
		}
		if (string.IsNullOrEmpty(identityProviderType))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "identityProviderType");
		}
		bool flag = false;
		if (string.Equals(identityProviderType, SPIdentityProviderTypes.Windows, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (string.Equals(identityProviderType, SPIdentityProviderTypes.Trusted, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (string.Equals(identityProviderType, SPIdentityProviderTypes.Forms, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerTypeArgument"), "identityProviderType");
	}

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
		if (string.Equals(text, SPIdentityProviderTypes.Windows, StringComparison.OrdinalIgnoreCase))
		{
			return SPIdentityProviderTypes.Windows;
		}
		if (string.Equals(text, SPIdentityProviderTypes.Forms, StringComparison.OrdinalIgnoreCase))
		{
			return SPIdentityProviderTypes.Forms;
		}
		if (string.Equals(text, SPIdentityProviderTypes.Trusted, StringComparison.OrdinalIgnoreCase))
		{
			return SPIdentityProviderTypes.Trusted;
		}
		throw new ArgumentException(null, "value");
	}

	public static string GetIdentityProviderIdentifier(string value)
	{
		return SPOriginalIssuers.GetIssuerIdentifier(value);
	}
}
