namespace Microsoft.OData.UriParser;

internal sealed class UnaryOperatorToken : QueryToken
{
	private readonly UnaryOperatorKind operatorKind;

	private readonly QueryToken operand;

	public override QueryTokenKind Kind => QueryTokenKind.UnaryOperator;

	public UnaryOperatorKind OperatorKind => operatorKind;

	public QueryToken Operand => operand;

	public UnaryOperatorToken(UnaryOperatorKind operatorKind, QueryToken operand)
	{
		ExceptionUtils.CheckArgumentNotNull(operand, "operand");
		this.operatorKind = operatorKind;
		this.operand = operand;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
