using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
internal class ScopeDoesNotExistException : SyncException
{
	internal ScopeDoesNotExistException()
		: base(4023)
	{
	}

	protected ScopeDoesNotExistException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
