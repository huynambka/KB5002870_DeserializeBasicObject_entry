namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlNavigationPropertyPathExpression : CsdlPathExpression
{
	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.NavigationPropertyPath;

	public CsdlNavigationPropertyPathExpression(string path, CsdlLocation location)
		: base(path, location)
	{
	}
}
