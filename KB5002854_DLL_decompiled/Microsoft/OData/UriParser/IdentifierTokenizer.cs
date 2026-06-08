using System;
using System.Collections.Generic;

namespace Microsoft.OData.UriParser;

internal sealed class IdentifierTokenizer
{
	private readonly ExpressionLexer lexer;

	private readonly HashSet<string> parameters;

	private readonly IFunctionCallParser functionCallParser;

	public IdentifierTokenizer(HashSet<string> parameters, IFunctionCallParser functionCallParser)
	{
		ExceptionUtils.CheckArgumentNotNull(parameters, "parameters");
		ExceptionUtils.CheckArgumentNotNull(functionCallParser, "functionCallParser");
		lexer = functionCallParser.Lexer;
		this.parameters = parameters;
		this.functionCallParser = functionCallParser;
	}

	public QueryToken ParseIdentifier(QueryToken parent)
	{
		lexer.ValidateToken(ExpressionTokenKind.Identifier);
		if (lexer.ExpandIdentifierAsFunction())
		{
			return functionCallParser.ParseIdentifierAsFunction(parent);
		}
		if (lexer.PeekNextToken().Kind == ExpressionTokenKind.Dot)
		{
			string identifier = lexer.ReadDottedIdentifier(acceptStar: false);
			return new DottedIdentifierToken(identifier, parent);
		}
		return ParseMemberAccess(parent);
	}

	public QueryToken ParseMemberAccess(QueryToken instance)
	{
		if (lexer.CurrentToken.Text == "*")
		{
			return ParseStarMemberAccess(instance);
		}
		string identifier = lexer.CurrentToken.GetIdentifier();
		if (instance == null && parameters.Contains(identifier))
		{
			lexer.NextToken();
			return new RangeVariableToken(identifier);
		}
		lexer.NextToken();
		return new EndPathToken(identifier, instance);
	}

	public QueryToken ParseStarMemberAccess(QueryToken instance)
	{
		if (lexer.CurrentToken.Text != "*")
		{
			throw ParseError(Strings.UriQueryExpressionParser_CannotCreateStarTokenFromNonStar(lexer.CurrentToken.Text));
		}
		lexer.NextToken();
		return new StarToken(instance);
	}

	private static Exception ParseError(string message)
	{
		return new ODataException(message);
	}
}
