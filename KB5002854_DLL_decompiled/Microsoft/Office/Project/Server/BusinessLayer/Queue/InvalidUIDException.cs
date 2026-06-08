using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[Serializable]
internal class InvalidUIDException : QueueException
{
	public InvalidUIDException()
	{
	}

	public InvalidUIDException(string message)
		: base(message)
	{
	}

	public InvalidUIDException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
