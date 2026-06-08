namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal abstract class CsdlExpressionBase : CsdlElement
{
	public abstract EdmExpressionKind ExpressionKind { get; }

	public CsdlExpressionBase(CsdlLocation location)
		: base(location)
	{
	}
}
