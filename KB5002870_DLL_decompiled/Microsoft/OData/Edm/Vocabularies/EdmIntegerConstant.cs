namespace Microsoft.OData.Edm.Vocabularies;

public class EdmIntegerConstant : EdmValue, IEdmIntegerConstantExpression, IEdmExpression, IEdmIntegerValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	private readonly long value;

	public long Value => value;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.IntegerConstant;

	public override EdmValueKind ValueKind => EdmValueKind.Integer;

	public EdmIntegerConstant(long value)
		: this(null, value)
	{
		this.value = value;
	}

	public EdmIntegerConstant(IEdmPrimitiveTypeReference type, long value)
		: base(type)
	{
		this.value = value;
	}
}
