namespace Microsoft.OData.UriParser;

internal sealed class AllToken : LambdaToken
{
	public override QueryTokenKind Kind => QueryTokenKind.All;

	public AllToken(QueryToken expression, string parameter, QueryToken parent)
		: base(expression, parameter, parent)
	{
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
