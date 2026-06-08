using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal sealed class InvalidValueForFieldException : AccessServerMessageIdException
{
	internal InvalidValueForFieldException(string fieldName)
		: base(AccessServerMessageId.InvalidValueForField, fieldName)
	{
	}

	internal InvalidValueForFieldException(Exception inner, string fieldName)
		: base(AccessServerMessageId.InvalidValueForField, inner, fieldName)
	{
	}

	private InvalidValueForFieldException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
