namespace Microsoft.OData.Edm.Vocabularies;

public class EdmBooleanConstant : EdmValue, IEdmBooleanConstantExpression, IEdmExpression, IEdmBooleanValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	private readonly bool value;

	public bool Value => value;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.BooleanConstant;

	public override EdmValueKind ValueKind => EdmValueKind.Boolean;

	public EdmBooleanConstant(bool value)
		: this(null, value)
	{
	}

	public EdmBooleanConstant(IEdmPrimitiveTypeReference type, bool value)
		: base(type)
	{
		this.value = value;
	}
}
