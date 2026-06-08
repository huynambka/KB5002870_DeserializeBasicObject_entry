using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class OAuth2EndpointIdentity
{
	private static readonly char[] ReservedPrincipalNameChars = new char[2] { '@', '/' };

	private string _value;

	private OAuth2EndpointIdentity(string value)
	{
		_value = value;
	}

	public static OAuth2EndpointIdentity Create(string realm, string clientId, Uri address)
	{
		ValidateNameArgument("realm", realm);
		ValidateNameArgument("clientId", clientId);
		string value = null;
		if (null != address)
		{
			value = address.Authority;
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new ArgumentException("Address does not specify a valid URI authority.", "address");
			}
		}
		ValidateNameArgument("address", value);
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrWhiteSpace(clientId))
		{
			stringBuilder.Append(clientId);
		}
		if (!string.IsNullOrWhiteSpace(value))
		{
			stringBuilder.Append('/');
			stringBuilder.Append(value);
		}
		if (!string.IsNullOrWhiteSpace(realm))
		{
			stringBuilder.Append('@');
			stringBuilder.Append(realm);
		}
		return new OAuth2EndpointIdentity(stringBuilder.ToString());
	}

	private static void ValidateNameArgument(string argument, string value)
	{
		if (value == null || 0 > value.IndexOfAny(ReservedPrincipalNameChars))
		{
			return;
		}
		throw new ArgumentException("Argument contains invalid characters.", argument);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override string ToString()
	{
		return _value;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override int GetHashCode()
	{
		return _value.GetHashCode();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		OAuth2EndpointIdentity oAuth2EndpointIdentity = obj as OAuth2EndpointIdentity;
		if (oAuth2EndpointIdentity != null)
		{
			return _value == oAuth2EndpointIdentity._value;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public bool Equals(OAuth2EndpointIdentity other)
	{
		if (other != null)
		{
			return _value == other._value;
		}
		return false;
	}

	public static bool operator ==(OAuth2EndpointIdentity a, OAuth2EndpointIdentity b)
	{
		if (!object.ReferenceEquals(a, b))
		{
			if ((object)a != null && (object)b != null)
			{
				return a._value == b._value;
			}
			return false;
		}
		return true;
	}

	public static bool operator !=(OAuth2EndpointIdentity a, OAuth2EndpointIdentity b)
	{
		return !(a == b);
	}
}
