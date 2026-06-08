namespace Microsoft.OData.Edm.Vocabularies;

public class EdmCastExpression : EdmElement, IEdmCastExpression, IEdmExpression, IEdmElement
{
	private readonly IEdmExpression operand;

	private readonly IEdmTypeReference type;

	public IEdmExpression Operand => operand;

	public IEdmTypeReference Type => type;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.Cast;

	public EdmCastExpression(IEdmExpression operand, IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(operand, "operand");
		EdmUtil.CheckArgumentNull(type, "type");
		this.operand = operand;
		this.type = type;
	}
}
