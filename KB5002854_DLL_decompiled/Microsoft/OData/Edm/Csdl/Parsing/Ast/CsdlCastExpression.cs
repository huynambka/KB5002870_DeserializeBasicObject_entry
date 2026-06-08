namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlCastExpression : CsdlExpressionBase
{
	private readonly CsdlTypeReference type;

	private readonly CsdlExpressionBase operand;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.Cast;

	public CsdlTypeReference Type => type;

	public CsdlExpressionBase Operand => operand;

	public CsdlCastExpression(CsdlTypeReference type, CsdlExpressionBase operand, CsdlLocation location)
		: base(location)
	{
		this.type = type;
		this.operand = operand;
	}
}
