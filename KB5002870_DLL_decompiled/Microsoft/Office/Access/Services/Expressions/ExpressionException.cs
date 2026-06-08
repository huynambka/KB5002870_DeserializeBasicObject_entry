using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.Expressions;

[Serializable]
internal class ExpressionException : ApplicationDesignException
{
	public ExpressionException(string message)
		: base(message)
	{
	}

	public ExpressionException(AccessServerMessageId messageId)
		: base(messageId)
	{
	}

	protected ExpressionException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
