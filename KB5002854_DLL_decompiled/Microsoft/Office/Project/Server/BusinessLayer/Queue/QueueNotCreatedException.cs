using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[Serializable]
public class QueueNotCreatedException : Exception
{
	public QueueNotCreatedException()
	{
	}

	public QueueNotCreatedException(string message)
		: base(message)
	{
	}

	public QueueNotCreatedException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected QueueNotCreatedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
