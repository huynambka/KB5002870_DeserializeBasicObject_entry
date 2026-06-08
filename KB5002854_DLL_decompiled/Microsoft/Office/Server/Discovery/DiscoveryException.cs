using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Discovery;

[Serializable]
public class DiscoveryException : SPException
{
	public DiscoveryException()
	{
	}

	public DiscoveryException(string message)
		: base(message)
	{
	}

	public DiscoveryException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
