using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[Serializable]
internal class JobUIDNotUniqueException : QueueException
{
	public JobUIDNotUniqueException()
	{
	}

	public JobUIDNotUniqueException(string message)
		: base(message)
	{
	}

	public JobUIDNotUniqueException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
