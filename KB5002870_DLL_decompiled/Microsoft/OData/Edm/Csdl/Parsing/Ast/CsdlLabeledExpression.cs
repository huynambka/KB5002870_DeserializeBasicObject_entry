namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlLabeledExpression : CsdlExpressionBase
{
	private readonly string label;

	private readonly CsdlExpressionBase element;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.Labeled;

	public string Label => label;

	public CsdlExpressionBase Element => element;

	public CsdlLabeledExpression(string label, CsdlExpressionBase element, CsdlLocation location)
		: base(location)
	{
		this.label = label;
		this.element = element;
	}
}
