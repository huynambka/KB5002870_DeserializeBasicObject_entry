using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Client;

[Serializable]
public class ApiBlockedException : ClientServiceException
{
	public ApiBlockedException()
	{
	}

	public ApiBlockedException(string message)
		: base(message)
	{
	}

	public ApiBlockedException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected ApiBlockedException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}
}
