namespace Microsoft.OData.Edm.Vocabularies;

public class EdmDecimalConstant : EdmValue, IEdmDecimalConstantExpression, IEdmExpression, IEdmDecimalValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	private readonly decimal value;

	public decimal Value => value;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.DecimalConstant;

	public override EdmValueKind ValueKind => EdmValueKind.Decimal;

	public EdmDecimalConstant(decimal value)
		: this(null, value)
	{
	}

	public EdmDecimalConstant(IEdmDecimalTypeReference type, decimal value)
		: base(type)
	{
		this.value = value;
	}
}
