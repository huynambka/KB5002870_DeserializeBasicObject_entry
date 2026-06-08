using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal class ConnectionRetryException : AccessServerMessageIdException
{
	internal ConnectionRetryException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}

	protected ConnectionRetryException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
