namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlLabeledExpressionReferenceExpression : CsdlExpressionBase
{
	private readonly string label;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.LabeledExpressionReference;

	public string Label => label;

	public CsdlLabeledExpressionReferenceExpression(string label, CsdlLocation location)
		: base(location)
	{
		this.label = label;
	}
}
