using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Client;

[Serializable]
public class VersionConflictException : ClientServiceException
{
	public VersionConflictException()
	{
	}

	public VersionConflictException(string message)
		: base(message)
	{
	}

	public VersionConflictException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected VersionConflictException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}
}
