using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsPropertyPathExpression : CsdlSemanticsPathExpression
{
	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.PropertyPath;

	public CsdlSemanticsPropertyPathExpression(CsdlPathExpression expression, IEdmEntityType bindingContext, CsdlSemanticsSchema schema)
		: base(expression, bindingContext, schema)
	{
	}
}
