using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

[Serializable]
public sealed class SearchObjectExpressionException : SearchObjectException
{
	internal SearchObjectExpressionException(LocStringId messageId)
		: base(messageId)
	{
	}

	internal SearchObjectExpressionException()
		: base(LocStringId.SearchObjectExpressionCompileException)
	{
	}

	private SearchObjectExpressionException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
