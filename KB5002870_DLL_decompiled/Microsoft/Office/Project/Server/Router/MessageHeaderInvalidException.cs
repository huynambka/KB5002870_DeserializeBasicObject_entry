using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Router;

[Serializable]
public class MessageHeaderInvalidException : Exception
{
	public MessageHeaderInvalidException()
	{
	}

	public MessageHeaderInvalidException(string message)
		: base(message)
	{
	}

	public MessageHeaderInvalidException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected MessageHeaderInvalidException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
