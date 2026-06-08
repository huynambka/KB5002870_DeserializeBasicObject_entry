namespace Microsoft.Office.Access.Services.Expressions.Tree;

internal class DecimalLiteral : Literal
{
	public decimal Value { get; private set; }

	public DecimalLiteral(decimal value)
	{
		Value = value;
	}

	public override bool TryPreEvaluateLiteral(out object value)
	{
		value = Value;
		return true;
	}
}
