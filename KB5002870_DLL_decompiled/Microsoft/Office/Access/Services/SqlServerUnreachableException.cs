using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal class SqlServerUnreachableException : AccessServerMessageIdException
{
	internal SqlServerUnreachableException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}

	protected SqlServerUnreachableException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
