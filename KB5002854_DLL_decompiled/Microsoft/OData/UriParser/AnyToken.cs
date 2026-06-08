namespace Microsoft.OData.UriParser;

internal sealed class AnyToken : LambdaToken
{
	public override QueryTokenKind Kind => QueryTokenKind.Any;

	public AnyToken(QueryToken expression, string parameter, QueryToken parent)
		: base(expression, parameter, parent)
	{
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
