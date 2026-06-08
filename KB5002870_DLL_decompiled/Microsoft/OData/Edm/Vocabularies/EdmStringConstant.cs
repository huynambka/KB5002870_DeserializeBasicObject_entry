namespace Microsoft.OData.Edm.Vocabularies;

public class EdmStringConstant : EdmValue, IEdmStringConstantExpression, IEdmExpression, IEdmStringValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	private readonly string value;

	public string Value => value;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.StringConstant;

	public override EdmValueKind ValueKind => EdmValueKind.String;

	public EdmStringConstant(string value)
		: this(null, value)
	{
	}

	public EdmStringConstant(IEdmStringTypeReference type, string value)
		: base(type)
	{
		EdmUtil.CheckArgumentNull(value, "value");
		this.value = value;
	}
}
