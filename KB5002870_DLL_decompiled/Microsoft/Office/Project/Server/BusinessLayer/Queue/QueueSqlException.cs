using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[Serializable]
internal class QueueSqlException : QueueException
{
	public QueueSqlException()
	{
	}

	public QueueSqlException(string message)
		: base(message)
	{
	}

	public QueueSqlException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
