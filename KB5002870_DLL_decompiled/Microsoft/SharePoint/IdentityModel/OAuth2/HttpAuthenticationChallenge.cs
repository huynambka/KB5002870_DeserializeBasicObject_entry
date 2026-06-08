using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class HttpAuthenticationChallenge
{
	private static readonly string[] EmptyTrustedIssuersList = new string[0];

	private string _scheme;

	private string _realm;

	private string[] _trustedIssuers = EmptyTrustedIssuersList;

	private Dictionary<string, string> _parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	public string Scheme => _scheme;

	public string Realm => _realm;

	internal IEnumerable<string> TrustedIssuers => _trustedIssuers;

	internal HttpAuthenticationChallenge(string scheme)
	{
		if (string.IsNullOrWhiteSpace(scheme))
		{
			throw new ArgumentNullException("scheme");
		}
		_scheme = scheme;
	}

	public string GetParameter(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		string value = null;
		_parameters.TryGetValue(name, out value);
		return value;
	}

	internal void AddParameter(string name, string value)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (!_parameters.ContainsKey(name))
		{
			_parameters.Add(name, value);
			if (string.Compare(name, "realm", StringComparison.OrdinalIgnoreCase) == 0)
			{
				_realm = value;
			}
			if (string.Compare(name, "trusted_issuers", StringComparison.OrdinalIgnoreCase) == 0)
			{
				_trustedIssuers = ParseTrustedIssuers(value);
			}
		}
	}

	private string[] ParseTrustedIssuers(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return EmptyTrustedIssuersList;
		}
		return value.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
	}
}
