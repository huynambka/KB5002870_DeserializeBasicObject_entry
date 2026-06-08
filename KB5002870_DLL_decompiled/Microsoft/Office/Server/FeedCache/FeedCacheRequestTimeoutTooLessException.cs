using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.FeedCache;

[Serializable]
internal class FeedCacheRequestTimeoutTooLessException : TimeoutException
{
	internal FeedCacheRequestTimeoutTooLessException(string message)
	{
	}

	protected FeedCacheRequestTimeoutTooLessException(SerializationInfo serInfo, StreamingContext streamingContext)
	{
	}
}
