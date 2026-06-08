namespace Microsoft.OData.Edm.Vocabularies;

public class EdmLabeledExpression : EdmElement, IEdmLabeledExpression, IEdmNamedElement, IEdmExpression, IEdmElement
{
	private readonly string name;

	private readonly IEdmExpression expression;

	public string Name => name;

	public IEdmExpression Expression => expression;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.Labeled;

	public EdmLabeledExpression(string name, IEdmExpression expression)
	{
		EdmUtil.CheckArgumentNull(name, "name");
		EdmUtil.CheckArgumentNull(expression, "expression");
		this.name = name;
		this.expression = expression;
	}
}
