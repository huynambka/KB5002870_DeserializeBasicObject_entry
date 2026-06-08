using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.UriParser;

internal sealed class FunctionCallParser : IFunctionCallParser
{
	private readonly ExpressionLexer lexer;

	private readonly UriQueryExpressionParser parser;

	public UriQueryExpressionParser UriQueryExpressionParser => parser;

	public ExpressionLexer Lexer => lexer;

	public FunctionCallParser(ExpressionLexer lexer, UriQueryExpressionParser parser)
	{
		ExceptionUtils.CheckArgumentNotNull(lexer, "lexer");
		ExceptionUtils.CheckArgumentNotNull(parser, "parser");
		this.lexer = lexer;
		this.parser = parser;
	}

	public QueryToken ParseIdentifierAsFunction(QueryToken parent)
	{
		string name;
		if (Lexer.PeekNextToken().Kind == ExpressionTokenKind.Dot)
		{
			name = Lexer.ReadDottedIdentifier(acceptStar: false);
		}
		else
		{
			name = Lexer.CurrentToken.Text;
			Lexer.NextToken();
		}
		FunctionParameterToken[] arguments = ParseArgumentListOrEntityKeyList();
		return new FunctionCallToken(name, arguments, parent);
	}

	public FunctionParameterToken[] ParseArgumentListOrEntityKeyList()
	{
		if (Lexer.CurrentToken.Kind != ExpressionTokenKind.OpenParen)
		{
			throw new ODataException(Strings.UriQueryExpressionParser_OpenParenExpected(Lexer.CurrentToken.Position, Lexer.ExpressionText));
		}
		Lexer.NextToken();
		FunctionParameterToken[] result = ((Lexer.CurrentToken.Kind != ExpressionTokenKind.CloseParen) ? ParseArguments() : FunctionParameterToken.EmptyParameterList);
		if (Lexer.CurrentToken.Kind != ExpressionTokenKind.CloseParen)
		{
			throw new ODataException(Strings.UriQueryExpressionParser_CloseParenOrCommaExpected(Lexer.CurrentToken.Position, Lexer.ExpressionText));
		}
		Lexer.NextToken();
		return result;
	}

	public FunctionParameterToken[] ParseArguments()
	{
		if (TryReadArgumentsAsNamedValues(out var argList))
		{
			return argList.ToArray();
		}
		return ReadArgumentsAsPositionalValues().ToArray();
	}

	private List<FunctionParameterToken> ReadArgumentsAsPositionalValues()
	{
		List<FunctionParameterToken> list = new List<FunctionParameterToken>();
		while (true)
		{
			list.Add(new FunctionParameterToken(null, parser.ParseExpression()));
			if (Lexer.CurrentToken.Kind != ExpressionTokenKind.Comma)
			{
				break;
			}
			Lexer.NextToken();
		}
		return list;
	}

	private bool TryReadArgumentsAsNamedValues(out ICollection<FunctionParameterToken> argList)
	{
		if (parser.TrySplitFunctionParameters(out argList))
		{
			if (argList.Select((FunctionParameterToken t) => t.ParameterName).Distinct().Count() != argList.Count)
			{
				throw new ODataException(Strings.FunctionCallParser_DuplicateParameterOrEntityKeyName);
			}
			return true;
		}
		return false;
	}
}
