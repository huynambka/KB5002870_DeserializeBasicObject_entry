using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Streaming;

namespace Microsoft.Excel.Streaming.OAuth2;

public sealed class HttpAuthenticationChallenge
{
	private static readonly string[] EmptyTrustedIssuersList = new string[0];

	private string[] _trustedIssuers = EmptyTrustedIssuersList;

	private string _scheme;

	private Dictionary<string, string> _parameters;

	public string Scheme => _scheme;

	public string Realm => GetParameter("realm");

	internal IEnumerable<string> TrustedIssuers => _trustedIssuers;

	internal HttpAuthenticationChallenge(string scheme)
	{
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::HttpAuthenticationChallenge Ctor");
		if (string.IsNullOrWhiteSpace(scheme))
		{
			throw new ArgumentNullException("scheme");
		}
		_scheme = scheme;
		_parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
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
