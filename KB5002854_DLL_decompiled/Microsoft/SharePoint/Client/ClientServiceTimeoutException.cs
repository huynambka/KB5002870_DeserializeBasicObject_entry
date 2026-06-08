using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Client;

[Serializable]
public sealed class ClientServiceTimeoutException : TimeoutException
{
	public ClientServiceTimeoutException()
	{
	}

	public ClientServiceTimeoutException(string message)
		: base(message)
	{
	}

	public ClientServiceTimeoutException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private ClientServiceTimeoutException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}
}
