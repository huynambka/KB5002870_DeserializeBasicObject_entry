using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Server;

[Serializable]
internal class AccessServerMessageIdException : EcsRecoverableException
{
	private AccessServerMessage m_exceptionMessage;

	internal AccessServerMessage ExceptionMessage => m_exceptionMessage;

	protected AccessServerMessageIdException()
		: this(string.Empty, null)
	{
	}

	protected AccessServerMessageIdException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	protected AccessServerMessageIdException(string message)
		: this(message, null)
	{
	}

	protected AccessServerMessageIdException(string message, Exception innerException)
		: base(message, innerException)
	{
		m_exceptionMessage = new AccessServerMessage(AccessServerMessageId.InternalError);
	}

	protected AccessServerMessageIdException(AccessServerMessageId exceptionMessageId, params object[] args)
		: this(exceptionMessageId, null, args)
	{
	}

	protected AccessServerMessageIdException(AccessServerMessageId exceptionMessageId, Exception innerException, params object[] args)
		: this(new AccessServerMessage(exceptionMessageId, args), innerException)
	{
	}

	protected AccessServerMessageIdException(AccessServerMessage exceptionMessage, Exception innerException)
		: base(exceptionMessage.Description, innerException)
	{
		m_exceptionMessage = exceptionMessage;
	}

	public override object Clone()
	{
		return new AccessServerMessageIdException(Message, this);
	}
}
