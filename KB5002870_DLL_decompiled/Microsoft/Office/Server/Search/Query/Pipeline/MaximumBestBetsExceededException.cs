using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

[Serializable]
public sealed class MaximumBestBetsExceededException : SearchObjectException
{
	internal MaximumBestBetsExceededException(LocStringId messageId)
		: base(messageId)
	{
	}

	internal MaximumBestBetsExceededException()
		: base(LocStringId.MaximumBestBetsExceededException)
	{
	}

	private MaximumBestBetsExceededException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
