using System;
using System.Runtime.Serialization;
using Microsoft.Office.Server.DistributedCaching;

namespace Microsoft.Office.Server.FeedCache;

[Serializable]
internal class FeedCacheException : SPDistributedCacheException
{
	internal FeedCacheException(string message)
	{
	}

	internal FeedCacheException(string message, Exception innerException)
	{
	}

	protected FeedCacheException(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}
}
