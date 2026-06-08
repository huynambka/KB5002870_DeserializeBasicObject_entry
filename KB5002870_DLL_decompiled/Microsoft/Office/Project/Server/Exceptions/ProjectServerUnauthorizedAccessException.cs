using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Exceptions;

[Serializable]
public class ProjectServerUnauthorizedAccessException : UnauthorizedAccessException
{
	public ProjectServerUnauthorizedAccessException()
	{
	}

	public ProjectServerUnauthorizedAccessException(string message)
		: base(message)
	{
	}

	public ProjectServerUnauthorizedAccessException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected ProjectServerUnauthorizedAccessException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
