using System;

namespace Microsoft.Office.Server.Discovery;

[Serializable]
public sealed class DiscoveryDuplicateSourceException : DiscoveryException
{
	public DiscoveryDuplicateSourceException()
	{
	}

	public DiscoveryDuplicateSourceException(string message)
		: base(message)
	{
	}

	public DiscoveryDuplicateSourceException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
