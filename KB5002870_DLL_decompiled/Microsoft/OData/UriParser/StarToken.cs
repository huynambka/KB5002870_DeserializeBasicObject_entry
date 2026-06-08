namespace Microsoft.OData.UriParser;

internal sealed class StarToken : PathToken
{
	private QueryToken nextToken;

	public override QueryTokenKind Kind => QueryTokenKind.Star;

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

	public override string Identifier => "*";

	public StarToken(QueryToken nextToken)
	{
		this.nextToken = nextToken;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
