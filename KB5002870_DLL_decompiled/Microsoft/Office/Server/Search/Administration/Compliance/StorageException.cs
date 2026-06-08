using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration.Compliance;

[Serializable]
public class StorageException : ComplianceException
{
	public StorageException()
	{
	}

	public StorageException(string message)
		: base(message)
	{
	}

	public StorageException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected StorageException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
