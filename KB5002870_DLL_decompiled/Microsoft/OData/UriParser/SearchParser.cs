using System;

namespace Microsoft.OData.UriParser;

internal sealed class SearchParser
{
	private readonly int maxDepth;

	private int recursionDepth;

	private ExpressionLexer lexer;

	internal SearchParser(int maxDepth)
	{
		this.maxDepth = maxDepth;
	}

	internal QueryToken ParseSearch(string expressionText)
	{
		recursionDepth = 0;
		lexer = new SearchLexer(expressionText);
		QueryToken result = ParseExpression();
		lexer.ValidateToken(ExpressionTokenKind.End);
		return result;
	}

	private static Exception ParseError(string message)
	{
		return new ODataException(message);
	}

	private QueryToken ParseExpression()
	{
		RecurseEnter();
		QueryToken result = ParseLogicalOr();
		RecurseLeave();
		return result;
	}

	private QueryToken ParseLogicalOr()
	{
		RecurseEnter();
		QueryToken queryToken = ParseLogicalAnd();
		while (TokenIdentifierIs("OR"))
		{
			lexer.NextToken();
			QueryToken right = ParseLogicalAnd();
			queryToken = new BinaryOperatorToken(BinaryOperatorKind.Or, queryToken, right);
		}
		RecurseLeave();
		return queryToken;
	}

	private QueryToken ParseLogicalAnd()
	{
		RecurseEnter();
		QueryToken queryToken = ParseUnary();
		while (TokenIdentifierIs("AND") || TokenIdentifierIs("NOT") || lexer.CurrentToken.Kind == ExpressionTokenKind.StringLiteral || lexer.CurrentToken.Kind == ExpressionTokenKind.OpenParen)
		{
			if (TokenIdentifierIs("AND"))
			{
				lexer.NextToken();
			}
			QueryToken right = ParseUnary();
			queryToken = new BinaryOperatorToken(BinaryOperatorKind.And, queryToken, right);
		}
		RecurseLeave();
		return queryToken;
	}

	private QueryToken ParseUnary()
	{
		RecurseEnter();
		if (TokenIdentifierIs("NOT"))
		{
			lexer.NextToken();
			QueryToken operand = ParseUnary();
			RecurseLeave();
			return new UnaryOperatorToken(UnaryOperatorKind.Not, operand);
		}
		RecurseLeave();
		return ParsePrimary();
	}

	private QueryToken ParsePrimary()
	{
		QueryToken queryToken = null;
		RecurseEnter();
		switch (lexer.CurrentToken.Kind)
		{
		case ExpressionTokenKind.OpenParen:
			queryToken = ParseParenExpression();
			break;
		case ExpressionTokenKind.StringLiteral:
			queryToken = new StringLiteralToken(lexer.CurrentToken.Text);
			lexer.NextToken();
			break;
		default:
			throw new ODataException(Strings.UriQueryExpressionParser_ExpressionExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
		}
		RecurseLeave();
		return queryToken;
	}

	private QueryToken ParseParenExpression()
	{
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.OpenParen)
		{
			throw ParseError(Strings.UriQueryExpressionParser_OpenParenExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
		}
		lexer.NextToken();
		QueryToken result = ParseExpression();
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.CloseParen)
		{
			throw ParseError(Strings.UriQueryExpressionParser_CloseParenOrOperatorExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
		}
		lexer.NextToken();
		return result;
	}

	private bool TokenIdentifierIs(string id)
	{
		return lexer.CurrentToken.IdentifierIs(id, enableCaseInsensitive: false);
	}

	private void RecurseEnter()
	{
		recursionDepth++;
		if (recursionDepth > maxDepth)
		{
			throw new ODataException(Strings.UriQueryExpressionParser_TooDeep);
		}
	}

	private void RecurseLeave()
	{
		recursionDepth--;
	}
}
