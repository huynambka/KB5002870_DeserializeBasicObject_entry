using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.BusinessData.Infrastructure;

[Serializable]
internal sealed class NullExceptionHelper : IExceptionHelper, ISerializable
{
	internal NullExceptionHelper()
	{
	}

	internal NullExceptionHelper(SerializationInfo info, StreamingContext context)
	{
	}

	public string GetLocalizedMessage(StandardExceptionMessageTags tag)
	{
		return string.Empty;
	}

	public void TraceMessage(string traceMessage)
	{
	}

	public void LogEvent(string message)
	{
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}
