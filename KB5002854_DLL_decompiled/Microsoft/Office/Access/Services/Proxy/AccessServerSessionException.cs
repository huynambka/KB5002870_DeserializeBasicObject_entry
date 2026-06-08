using System;

namespace Microsoft.Office.Access.Services.Proxy;

[Serializable]
internal class AccessServerSessionException : BaseServerSessionException
{
	private AccessServerMessage m_message;

	internal AccessServerMessage AccessServerMessage => m_message;

	internal AccessServerSessionException(AccessServerMessage message, Exception innerException)
		: base(message.Description, innerException)
	{
		m_message = message;
	}

	internal AccessServerSessionException(AccessServerMessageId messageId, params object[] args)
		: this(messageId, null, args)
	{
	}

	internal AccessServerSessionException(AccessServerMessageId messageId, Exception innerException, params object[] args)
		: this(new AccessServerMessage(messageId, args), innerException)
	{
	}

	internal static AccessServerSessionException MakeAdsException(AccessServerMessage message)
	{
		return new AccessServerSessionException(message, null);
	}

	internal static bool IsServerSessionException(Exception ex)
	{
		if (ex is BaseServerSessionException || ex is InvalidSessionIdException)
		{
			return true;
		}
		return false;
	}
}
