using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class ScheduleWebPartLoadException : ScheduleWebPartException
{
	internal ScheduleWebPartLoadException(string message)
		: base(message)
	{
	}

	protected ScheduleWebPartLoadException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
