namespace Microsoft.Office.Access.Services.Expressions.Tree;

internal class IntegerLiteral : Literal
{
	public int Value { get; private set; }

	public IntegerLiteral(int value)
	{
		Value = value;
	}

	public override bool TryPreEvaluateLiteral(out object value)
	{
		value = Value;
		return true;
	}
}
