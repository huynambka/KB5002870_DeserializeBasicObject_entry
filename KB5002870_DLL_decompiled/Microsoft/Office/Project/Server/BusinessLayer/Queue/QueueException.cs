using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[Serializable]
internal class QueueException : Exception
{
	public QueueException()
	{
	}

	public QueueException(string message)
		: base(message)
	{
	}

	public QueueException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
