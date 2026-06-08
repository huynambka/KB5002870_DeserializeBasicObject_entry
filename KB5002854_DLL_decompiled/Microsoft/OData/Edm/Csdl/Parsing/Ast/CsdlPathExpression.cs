namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlPathExpression : CsdlExpressionBase
{
	private readonly string path;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.Path;

	public string Path => path;

	public CsdlPathExpression(string path, CsdlLocation location)
		: base(location)
	{
		this.path = path;
	}
}
