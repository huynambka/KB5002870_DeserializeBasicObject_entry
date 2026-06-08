namespace Microsoft.OData.Edm.Vocabularies;

public class EdmDateConstant : EdmValue, IEdmDateConstantExpression, IEdmExpression, IEdmDateValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	private readonly Date value;

	public Date Value => value;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.DateConstant;

	public override EdmValueKind ValueKind => EdmValueKind.Date;

	public EdmDateConstant(Date value)
		: this(null, value)
	{
	}

	public EdmDateConstant(IEdmPrimitiveTypeReference type, Date value)
		: base(type)
	{
		this.value = value;
	}
}
