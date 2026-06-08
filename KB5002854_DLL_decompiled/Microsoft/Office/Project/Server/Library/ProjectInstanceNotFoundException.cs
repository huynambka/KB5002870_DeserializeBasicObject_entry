using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
public class ProjectInstanceNotFoundException : Exception
{
	public ProjectInstanceNotFoundException()
	{
	}

	public ProjectInstanceNotFoundException(string message)
		: base(message)
	{
	}

	public ProjectInstanceNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected ProjectInstanceNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
