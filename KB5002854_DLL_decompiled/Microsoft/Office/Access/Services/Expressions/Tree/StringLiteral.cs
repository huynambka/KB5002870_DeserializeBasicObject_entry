namespace Microsoft.Office.Access.Services.Expressions.Tree;

internal class StringLiteral : Literal
{
	public string Value { get; private set; }

	public StringLiteral(string value)
	{
		Value = value;
	}

	public override bool TryPreEvaluateLiteral(out object value)
	{
		value = Value;
		return true;
	}
}
