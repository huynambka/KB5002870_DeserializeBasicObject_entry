namespace Microsoft.Office.Access.Services.Expressions.Tree;

internal class TypeLiteral : Literal
{
	public TypeLiteralValue Value { get; private set; }

	public TypeLiteral(TypeLiteralValue value)
	{
		Value = value;
	}

	public override bool TryPreEvaluateLiteral(out object value)
	{
		value = null;
		return false;
	}
}
