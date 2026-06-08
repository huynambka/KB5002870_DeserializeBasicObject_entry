namespace Microsoft.Office.Access.Services.Expressions.Tree;

internal class BitLiteral : Literal
{
	public bool Value { get; private set; }

	public BitLiteral(bool value)
	{
		Value = value;
	}

	public override bool TryPreEvaluateLiteral(out object value)
	{
		value = Value;
		return true;
	}
}
