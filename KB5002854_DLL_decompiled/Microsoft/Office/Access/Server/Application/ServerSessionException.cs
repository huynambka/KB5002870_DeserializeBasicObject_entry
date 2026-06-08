using System;

namespace Microsoft.Office.Access.Server.Application;

internal sealed class ServerSessionException : BaseServerSessionException
{
	private AccessServerMessage m_message;

	private bool m_isEcsException;

	internal bool IsEcsException => m_isEcsException;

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

	internal static ServerSessionException MakeEcsException(AccessServerMessage message)
	{
		ServerSessionException ex = new ServerSessionException(message, null);
		ex.m_isEcsException = true;
		return ex;
	}
}
