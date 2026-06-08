using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal class AccessServerMessageIdException : EcsRecoverableException
{
	private AccessServerMessage m_exceptionMessage;

	internal AccessServerMessage ExceptionMessage => m_exceptionMessage;

	public virtual bool CanReturnMessageToClient => false;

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

	protected AccessServerMessageIdException(AccessServerMessageId exceptionMessageId, Exception innerException, KeyValuePair<string, string>[] data, params object[] args)
		: this(new AccessServerMessage(exceptionMessageId, data, args), innerException)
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
