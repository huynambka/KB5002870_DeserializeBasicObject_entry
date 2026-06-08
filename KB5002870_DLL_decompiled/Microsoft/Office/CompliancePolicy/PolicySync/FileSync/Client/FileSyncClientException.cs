using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

[Serializable]
public class FileSyncClientException : Exception
{
	public FileSyncClientException(string message)
		: base(message, null)
	{
	}

	public FileSyncClientException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected FileSyncClientException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
	}
}
