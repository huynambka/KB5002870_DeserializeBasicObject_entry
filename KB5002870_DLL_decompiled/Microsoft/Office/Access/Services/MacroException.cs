using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal class MacroException : ApplicationDesignException
{
	internal MacroException(AccessServerMessageId messageId)
		: base(messageId)
	{
	}

	internal MacroException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}

	internal MacroException(AccessServerMessageId messageId, Exception innerException)
		: base(messageId, innerException)
	{
	}

	internal MacroException(AccessServerMessageId messageId, Exception innerException, params object[] args)
		: base(messageId, innerException, args)
	{
	}

	internal MacroException(AccessServerMessage message, Exception ex)
		: base(message, ex)
	{
	}

	protected MacroException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
