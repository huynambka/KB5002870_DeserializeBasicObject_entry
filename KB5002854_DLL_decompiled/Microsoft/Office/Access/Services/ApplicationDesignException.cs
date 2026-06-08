using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal class ApplicationDesignException : AccessServerMessageIdException
{
	public override bool CanReturnMessageToClient => true;

	internal ApplicationDesignException(string message)
		: base(message)
	{
	}

	internal ApplicationDesignException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}

	internal ApplicationDesignException(AccessServerMessageId messageId, Exception innerException, params object[] args)
		: base(messageId, innerException, args)
	{
	}

	protected ApplicationDesignException(AccessServerMessage message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected ApplicationDesignException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
