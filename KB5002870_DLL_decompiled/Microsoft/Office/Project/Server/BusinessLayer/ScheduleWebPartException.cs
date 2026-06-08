using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class ScheduleWebPartException : Exception
{
	internal ScheduleWebPartException(string message)
		: base(message)
	{
	}

	protected ScheduleWebPartException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
