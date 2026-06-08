using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

[Serializable]
public sealed class SearchObjectConcurrencyException : SearchObjectException
{
	internal SearchObjectConcurrencyException(LocStringId messageId)
		: base(messageId)
	{
	}

	internal SearchObjectConcurrencyException()
		: base(LocStringId.SearchObjectConcurrencyException)
	{
	}

	private SearchObjectConcurrencyException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
