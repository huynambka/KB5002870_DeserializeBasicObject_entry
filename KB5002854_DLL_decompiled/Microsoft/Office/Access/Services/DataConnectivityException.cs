using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal class DataConnectivityException : AccessServerMessageIdException
{
	internal DataConnectivityException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}

	protected DataConnectivityException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
