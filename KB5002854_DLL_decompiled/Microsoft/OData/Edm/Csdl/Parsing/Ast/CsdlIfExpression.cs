namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlIfExpression : CsdlExpressionBase
{
	private readonly CsdlExpressionBase test;

	private readonly CsdlExpressionBase ifTrue;

	private readonly CsdlExpressionBase ifFalse;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.If;

	public CsdlExpressionBase Test => test;

	public CsdlExpressionBase IfTrue => ifTrue;

	public CsdlExpressionBase IfFalse => ifFalse;

	public CsdlIfExpression(CsdlExpressionBase test, CsdlExpressionBase ifTrue, CsdlExpressionBase ifFalse, CsdlLocation location)
		: base(location)
	{
		this.test = test;
		this.ifTrue = ifTrue;
		this.ifFalse = ifFalse;
	}
}
