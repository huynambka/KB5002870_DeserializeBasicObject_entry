using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql;

public struct ValueType
{
	public string strValue;

	public long intValue;

	public AstNode nodeValue;

	public AstArgumentsNode argumentsValue;

	public AstParameterNode parameterValue;

	public AstScopeNode scopeValue;

	public AstStringNode stringNodeValue;
}
