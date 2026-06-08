using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

[Serializable]
public sealed class SearchObjectReadOnlyDatabaseException : SearchObjectException
{
	internal SearchObjectReadOnlyDatabaseException(LocStringId messageId)
		: base(messageId)
	{
	}

	internal SearchObjectReadOnlyDatabaseException()
		: base(LocStringId.SearchObjectReadOnlyDatabaseException)
	{
	}

	private SearchObjectReadOnlyDatabaseException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
