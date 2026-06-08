using System;

namespace Microsoft.OData.UriParser;

public sealed class EntityIdSegment
{
	public Uri Id { get; private set; }

	internal EntityIdSegment(Uri id)
	{
		Id = id;
	}
}
