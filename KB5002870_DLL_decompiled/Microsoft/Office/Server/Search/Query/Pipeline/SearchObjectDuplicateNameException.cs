using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

[Serializable]
public sealed class SearchObjectDuplicateNameException : SearchObjectException
{
	internal SearchObjectDuplicateNameException(LocStringId messageId)
		: base(messageId)
	{
	}

	internal SearchObjectDuplicateNameException()
		: base(LocStringId.SearchObjectDuplicateNameException)
	{
	}

	private SearchObjectDuplicateNameException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
