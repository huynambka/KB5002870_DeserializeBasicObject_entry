using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

[Serializable]
public class AsyncRetryException : FileSyncClientException
{
	public AsyncRetryException(string message)
		: base(message, null)
	{
	}

	public AsyncRetryException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected AsyncRetryException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
	}
}
