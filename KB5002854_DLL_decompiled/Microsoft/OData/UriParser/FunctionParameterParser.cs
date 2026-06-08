using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.UriParser;

internal static class FunctionParameterParser
{
	internal static bool TrySplitFunctionParameters(this UriQueryExpressionParser parser, out ICollection<FunctionParameterToken> splitParameters)
	{
		return parser.TrySplitOperationParameters(ExpressionTokenKind.CloseParen, out splitParameters);
	}

	internal static bool TrySplitOperationParameters(string parenthesisExpression, ODataUriParserConfiguration configuration, out ICollection<FunctionParameterToken> splitParameters)
	{
		ExpressionLexer lexer = new ExpressionLexer(parenthesisExpression, moveToFirstToken: true, useSemicolonDelimeter: false, parsingFunctionParameters: true);
		UriQueryExpressionParser parser = new UriQueryExpressionParser(configuration.Settings.FilterLimit, lexer);
		bool result = parser.TrySplitOperationParameters(ExpressionTokenKind.End, out splitParameters);
		if (splitParameters.Select((FunctionParameterToken t) => t.ParameterName).Distinct().Count() != splitParameters.Count)
		{
			throw new ODataException(Strings.FunctionCallParser_DuplicateParameterOrEntityKeyName);
		}
		return result;
	}

	private static bool TrySplitOperationParameters(this UriQueryExpressionParser parser, ExpressionTokenKind endTokenKind, out ICollection<FunctionParameterToken> splitParameters)
	{
		ExpressionLexer lexer = parser.Lexer;
		List<FunctionParameterToken> list = (List<FunctionParameterToken>)(splitParameters = new List<FunctionParameterToken>());
		ExpressionToken currentToken = lexer.CurrentToken;
		if (currentToken.Kind == endTokenKind)
		{
			return true;
		}
		if (currentToken.Kind != ExpressionTokenKind.Identifier || lexer.PeekNextToken().Kind != ExpressionTokenKind.Equal)
		{
			return false;
		}
		while (currentToken.Kind != endTokenKind)
		{
			lexer.ValidateToken(ExpressionTokenKind.Identifier);
			string identifier = lexer.CurrentToken.GetIdentifier();
			lexer.NextToken();
			lexer.ValidateToken(ExpressionTokenKind.Equal);
			lexer.NextToken();
			QueryToken valueToken = parser.ParseExpression();
			list.Add(new FunctionParameterToken(identifier, valueToken));
			currentToken = lexer.CurrentToken;
			if (currentToken.Kind == ExpressionTokenKind.Comma)
			{
				lexer.NextToken();
				currentToken = lexer.CurrentToken;
				if (currentToken.Kind == endTokenKind)
				{
					throw new ODataException(Strings.ExpressionLexer_SyntaxError(lexer.Position, lexer.ExpressionText));
				}
			}
		}
		return true;
	}
}
