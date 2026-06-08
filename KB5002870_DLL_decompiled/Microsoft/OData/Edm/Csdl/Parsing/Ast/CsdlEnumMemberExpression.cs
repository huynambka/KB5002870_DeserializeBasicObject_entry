namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlEnumMemberExpression : CsdlExpressionBase
{
	private readonly string enumMemberPath;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.EnumMember;

	public string EnumMemberPath => enumMemberPath;

	public CsdlEnumMemberExpression(string enumMemberPath, CsdlLocation location)
		: base(location)
	{
		this.enumMemberPath = enumMemberPath;
	}
}
