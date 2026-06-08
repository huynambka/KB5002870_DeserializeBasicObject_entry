using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Router;

[Serializable]
public class MessageHeaderNotFoundException : Exception
{
	private string messageHeaderName;

	public string MessageHeaderName => messageHeaderName;

	public MessageHeaderNotFoundException()
	{
	}

	public MessageHeaderNotFoundException(string messageHeaderName)
	{
		this.messageHeaderName = messageHeaderName;
	}

	public MessageHeaderNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected MessageHeaderNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
