using System.Collections.Generic;

namespace Microsoft.OData.UriParser;

internal sealed class InnerPathToken : PathToken
{
	private readonly string identifier;

	private readonly IEnumerable<NamedValue> namedValues;

	private QueryToken nextToken;

	public override QueryTokenKind Kind => QueryTokenKind.InnerPath;

	public override string Identifier => identifier;

	public override QueryToken NextToken
	{
		get
		{
			return nextToken;
		}
		set
		{
			nextToken = value;
		}
	}

	public IEnumerable<NamedValue> NamedValues => namedValues;

	public InnerPathToken(string identifier, QueryToken nextToken, IEnumerable<NamedValue> namedValues)
	{
		ExceptionUtils.CheckArgumentNotNull(identifier, "Identifier");
		this.identifier = identifier;
		this.nextToken = nextToken;
		this.namedValues = ((namedValues == null) ? null : new ReadOnlyEnumerableForUriParser<NamedValue>(namedValues));
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
