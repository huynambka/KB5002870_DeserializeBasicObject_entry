using System;

namespace Microsoft.OData.UriParser;

internal sealed class SelectExpandTermParser
{
	private readonly ExpressionLexer lexer;

	private readonly int maxPathLength;

	private readonly bool isSelect;

	internal SelectExpandTermParser(ExpressionLexer lexer, int maxPathLength, bool isSelect)
	{
		this.lexer = lexer;
		this.maxPathLength = maxPathLength;
		this.isSelect = isSelect;
	}

	internal PathSegmentToken ParseTerm(bool allowRef = false)
	{
		PathSegmentToken pathSegmentToken = ParseSegment(null, allowRef);
		if (pathSegmentToken != null)
		{
			int num = 1;
			CheckPathLength(num);
			while (lexer.CurrentToken.Kind == ExpressionTokenKind.Slash)
			{
				lexer.NextToken();
				if (num > 1 && lexer.CurrentToken.Kind == ExpressionTokenKind.End)
				{
					break;
				}
				pathSegmentToken = ParseSegment(pathSegmentToken, allowRef);
				if (pathSegmentToken != null)
				{
					CheckPathLength(++num);
				}
			}
			return pathSegmentToken;
		}
		return null;
	}

	private void CheckPathLength(int pathLength)
	{
		if (pathLength > maxPathLength)
		{
			throw new ODataException(Strings.UriQueryExpressionParser_TooDeep);
		}
	}

	private PathSegmentToken ParseSegment(PathSegmentToken previousSegment, bool allowRef)
	{
		if (lexer.CurrentToken.Text.StartsWith("$", StringComparison.Ordinal) && (!allowRef || lexer.CurrentToken.Text != "$ref"))
		{
			throw new ODataException(Strings.UriSelectParser_SystemTokenInSelectExpand(lexer.CurrentToken.Text, lexer.ExpressionText));
		}
		if (!isSelect)
		{
			if (previousSegment != null && previousSegment.Identifier == "*" && lexer.CurrentToken.GetIdentifier() != "$ref")
			{
				throw new ODataException(Strings.ExpressionToken_OnlyRefAllowWithStarInExpand);
			}
			if (previousSegment != null && previousSegment.Identifier == "$ref")
			{
				throw new ODataException(Strings.ExpressionToken_NoPropAllowedAfterRef);
			}
		}
		string identifier;
		if (lexer.PeekNextToken().Kind == ExpressionTokenKind.Dot)
		{
			identifier = lexer.ReadDottedIdentifier(isSelect);
		}
		else if (lexer.CurrentToken.Kind == ExpressionTokenKind.Star)
		{
			if (lexer.PeekNextToken().Kind == ExpressionTokenKind.Slash && isSelect)
			{
				throw new ODataException(Strings.ExpressionToken_IdentifierExpected(lexer.Position));
			}
			if (previousSegment != null && !isSelect)
			{
				throw new ODataException(Strings.ExpressionToken_NoSegmentAllowedBeforeStarInExpand);
			}
			identifier = lexer.CurrentToken.Text;
			lexer.NextToken();
		}
		else
		{
			identifier = lexer.CurrentToken.GetIdentifier();
			lexer.NextToken();
		}
		return new NonSystemToken(identifier, null, previousSegment);
	}
}
