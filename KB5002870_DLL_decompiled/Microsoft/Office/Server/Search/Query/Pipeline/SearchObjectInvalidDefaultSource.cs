using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

[Serializable]
public sealed class SearchObjectInvalidDefaultSource : SearchObjectException
{
	internal SearchObjectInvalidDefaultSource(LocStringId messageId)
		: base(messageId)
	{
	}

	internal SearchObjectInvalidDefaultSource()
		: base(LocStringId.SearchObjectInvalidDefaultSource)
	{
	}

	private SearchObjectInvalidDefaultSource(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
