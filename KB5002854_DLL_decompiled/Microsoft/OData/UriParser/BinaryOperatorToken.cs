namespace Microsoft.OData.UriParser;

internal sealed class BinaryOperatorToken : QueryToken
{
	private readonly BinaryOperatorKind operatorKind;

	private readonly QueryToken left;

	private readonly QueryToken right;

	public override QueryTokenKind Kind => QueryTokenKind.BinaryOperator;

	public BinaryOperatorKind OperatorKind => operatorKind;

	public QueryToken Left => left;

	public QueryToken Right => right;

	public BinaryOperatorToken(BinaryOperatorKind operatorKind, QueryToken left, QueryToken right)
	{
		ExceptionUtils.CheckArgumentNotNull(left, "left");
		ExceptionUtils.CheckArgumentNotNull(right, "right");
		this.operatorKind = operatorKind;
		this.left = left;
		this.right = right;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
