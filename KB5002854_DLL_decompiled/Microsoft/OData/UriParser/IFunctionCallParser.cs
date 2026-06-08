namespace Microsoft.OData.UriParser;

internal interface IFunctionCallParser
{
	ExpressionLexer Lexer { get; }

	QueryToken ParseIdentifierAsFunction(QueryToken parent);
}
