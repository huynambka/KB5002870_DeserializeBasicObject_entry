using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsNavigationPropertyPathExpression : CsdlSemanticsPathExpression
{
	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.NavigationPropertyPath;

	public CsdlSemanticsNavigationPropertyPathExpression(CsdlPathExpression expression, IEdmEntityType bindingContext, CsdlSemanticsSchema schema)
		: base(expression, bindingContext, schema)
	{
	}
}
