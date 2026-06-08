using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
internal class ServiceUnavailableException : SyncException
{
	internal ServiceUnavailableException()
		: base(503)
	{
	}

	protected ServiceUnavailableException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
