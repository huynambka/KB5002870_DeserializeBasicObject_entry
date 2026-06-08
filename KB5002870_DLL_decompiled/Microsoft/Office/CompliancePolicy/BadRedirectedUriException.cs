using System;

namespace Microsoft.Office.CompliancePolicy;

[Serializable]
public class BadRedirectedUriException : Exception
{
	public BadRedirectedUriException(string uri, Exception innerException)
		: base($"Bad redirect URI: {uri}.", innerException)
	{
	}
}
