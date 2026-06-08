using System.Collections.Generic;

namespace Microsoft.OData.UriParser;

internal sealed class SelectToken : QueryToken
{
	private readonly IEnumerable<PathSegmentToken> properties;

	public override QueryTokenKind Kind => QueryTokenKind.Select;

	public IEnumerable<PathSegmentToken> Properties => properties;

	public SelectToken(IEnumerable<PathSegmentToken> properties)
	{
		this.properties = ((properties != null) ? new ReadOnlyEnumerableForUriParser<PathSegmentToken>(properties) : new ReadOnlyEnumerableForUriParser<PathSegmentToken>(new List<PathSegmentToken>()));
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
