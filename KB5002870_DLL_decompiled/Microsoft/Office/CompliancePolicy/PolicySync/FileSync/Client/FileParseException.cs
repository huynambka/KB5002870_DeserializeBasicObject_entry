using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

[Serializable]
public class FileParseException : FileSyncClientException
{
	public FileParseException(string message)
		: base(message, null)
	{
	}

	public FileParseException(string format, params object[] args)
		: base(string.Format(format, args), null)
	{
	}

	public FileParseException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected FileParseException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
	}
}
