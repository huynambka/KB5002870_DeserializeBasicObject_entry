using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

[Serializable]
public sealed class SearchObjectDatabaseException : SearchObjectException
{
	internal SearchObjectDatabaseException(LocStringId messageId)
		: base(messageId)
	{
	}

	internal SearchObjectDatabaseException()
		: base(LocStringId.SearchObjectDatabaseException)
	{
	}

	private SearchObjectDatabaseException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
