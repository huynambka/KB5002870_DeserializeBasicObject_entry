using System.Collections.Generic;

namespace Microsoft.OData.UriParser;

internal sealed class ExpandToken : QueryToken
{
	private readonly IEnumerable<ExpandTermToken> expandTerms;

	public override QueryTokenKind Kind => QueryTokenKind.Expand;

	public IEnumerable<ExpandTermToken> ExpandTerms => expandTerms;

	public ExpandToken(IEnumerable<ExpandTermToken> expandTerms)
	{
		this.expandTerms = new ReadOnlyEnumerableForUriParser<ExpandTermToken>(expandTerms ?? ((IEnumerable<ExpandTermToken>)new ExpandTermToken[0]));
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
