namespace Microsoft.Office.Access.Services.Expressions.Tree;

internal class DatePartLiteral : Literal
{
	public DatePartLiteralValue Value { get; private set; }

	public DatePartLiteral(DatePartLiteralValue value)
	{
		Value = value;
	}

	public override bool TryPreEvaluateLiteral(out object value)
	{
		value = null;
		return false;
	}
}
