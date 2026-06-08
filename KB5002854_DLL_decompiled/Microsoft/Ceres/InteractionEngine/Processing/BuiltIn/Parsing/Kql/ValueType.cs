using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public struct ValueType
{
	public string strValue;

	public AstNode nodeValue;

	public AstArgumentsNode argumentsValue;

	public AstStringNode stringNodeValue;
}
