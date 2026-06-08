namespace Microsoft.OData.UriParser.Aggregation;

internal sealed class AggregateExpressionToken : QueryToken
{
	private readonly QueryToken expression;

	private readonly AggregationMethod method;

	private readonly string alias;

	public override QueryTokenKind Kind => QueryTokenKind.AggregateExpression;

	public AggregationMethod Method => method;

	public QueryToken Expression => expression;

	public string Alias => alias;

	public AggregateExpressionToken(QueryToken expression, AggregationMethod withVerb, string alias)
	{
		ExceptionUtils.CheckArgumentNotNull(expression, "expression");
		ExceptionUtils.CheckArgumentNotNull(alias, "alias");
		this.expression = expression;
		method = withVerb;
		this.alias = alias;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
