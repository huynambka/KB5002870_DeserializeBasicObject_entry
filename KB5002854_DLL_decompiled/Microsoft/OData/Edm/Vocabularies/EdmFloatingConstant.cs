namespace Microsoft.OData.Edm.Vocabularies;

public class EdmFloatingConstant : EdmValue, IEdmFloatingConstantExpression, IEdmExpression, IEdmFloatingValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	private readonly double value;

	public double Value => value;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.FloatingConstant;

	public override EdmValueKind ValueKind => EdmValueKind.Floating;

	public EdmFloatingConstant(double value)
		: this(null, value)
	{
	}

	public EdmFloatingConstant(IEdmPrimitiveTypeReference type, double value)
		: base(type)
	{
		this.value = value;
	}
}
