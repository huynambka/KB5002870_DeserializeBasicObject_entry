namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlIsTypeExpression : CsdlExpressionBase
{
	private readonly CsdlTypeReference type;

	private readonly CsdlExpressionBase operand;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.IsType;

	public CsdlTypeReference Type => type;

	public CsdlExpressionBase Operand => operand;

	public CsdlIsTypeExpression(CsdlTypeReference type, CsdlExpressionBase operand, CsdlLocation location)
		: base(location)
	{
		this.type = type;
		this.operand = operand;
	}
}
