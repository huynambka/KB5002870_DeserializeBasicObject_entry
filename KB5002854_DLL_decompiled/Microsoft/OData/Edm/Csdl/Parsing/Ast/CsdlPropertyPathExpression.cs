namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlPropertyPathExpression : CsdlPathExpression
{
	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.PropertyPath;

	public CsdlPropertyPathExpression(string path, CsdlLocation location)
		: base(path, location)
	{
	}
}
