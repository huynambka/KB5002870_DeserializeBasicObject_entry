using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

[Serializable]
public sealed class MaximumUserSegmentsExceededException : SearchObjectException
{
	internal MaximumUserSegmentsExceededException(LocStringId messageId)
		: base(messageId)
	{
	}

	internal MaximumUserSegmentsExceededException()
		: base(LocStringId.MaximumUserSegmentsExceededException)
	{
	}

	private MaximumUserSegmentsExceededException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
