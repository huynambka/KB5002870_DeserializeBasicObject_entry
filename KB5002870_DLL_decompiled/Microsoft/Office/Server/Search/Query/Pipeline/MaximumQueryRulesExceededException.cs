using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

[Serializable]
public sealed class MaximumQueryRulesExceededException : SearchObjectException
{
	internal MaximumQueryRulesExceededException(LocStringId messageId)
		: base(messageId)
	{
	}

	internal MaximumQueryRulesExceededException()
		: base(LocStringId.MaximumQueryRulesExceededException)
	{
	}

	private MaximumQueryRulesExceededException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
