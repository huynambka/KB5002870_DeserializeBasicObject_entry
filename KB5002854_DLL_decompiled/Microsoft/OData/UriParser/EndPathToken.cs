namespace Microsoft.OData.UriParser;

internal sealed class EndPathToken : PathToken
{
	private readonly string identifier;

	private QueryToken nextToken;

	public override QueryTokenKind Kind => QueryTokenKind.EndPath;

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

	public override string Identifier => identifier;

	public EndPathToken(string identifier, QueryToken nextToken)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(identifier, "Identifier");
		this.identifier = identifier;
		this.nextToken = nextToken;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
