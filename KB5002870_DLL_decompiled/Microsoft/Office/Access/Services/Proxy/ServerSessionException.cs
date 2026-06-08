using System;

namespace Microsoft.Office.Access.Services.Proxy;

[Serializable]
internal sealed class ServerSessionException : BaseServerSessionException
{
	private AccessServerMessage m_message;

	internal AccessServerMessage AccessServerMessage => m_message;

	internal ServerSessionException(AccessServerMessageId messageId, params object[] args)
		: this(messageId, null, args)
	{
	}

	internal ServerSessionException(AccessServerMessageId messageId, Exception innerException, params object[] args)
		: this(new AccessServerMessage(messageId, args), innerException)
	{
	}

	internal ServerSessionException(AccessServerMessage message, Exception innerException)
		: base(message.Description, innerException)
	{
		m_message = message;
	}
}
