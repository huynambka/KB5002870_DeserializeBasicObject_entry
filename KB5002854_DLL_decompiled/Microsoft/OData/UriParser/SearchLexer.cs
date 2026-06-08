using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace Microsoft.OData.UriParser;

[DebuggerDisplay("SearchLexer ({text} @ {textPos} [{token}])")]
internal sealed class SearchLexer : ExpressionLexer
{
	private const char EscapeChar = '\\';

	private const string EscapeSequenceSet = "\\\"";

	internal static readonly Regex InvalidWordPattern = new Regex("([^\\p{L}\\p{Nl}])");

	private static readonly HashSet<string> KeyWords = new HashSet<string>(StringComparer.Ordinal) { "AND", "OR", "NOT" };

	private bool isEscape;

	internal SearchLexer(string expression)
		: base(expression, moveToFirstToken: true, useSemicolonDelimeter: false)
	{
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "This parser method is all about the switch statement and would be harder to maintain if it were broken up.")]
	protected override ExpressionToken NextTokenImplementation(out Exception error)
	{
		error = null;
		ParseWhitespace();
		int num = textPos;
		ExpressionTokenKind kind;
		switch (ch)
		{
		case '(':
			NextChar();
			kind = ExpressionTokenKind.OpenParen;
			break;
		case ')':
			NextChar();
			kind = ExpressionTokenKind.CloseParen;
			break;
		case '"':
		{
			char value = ch.Value;
			AdvanceToNextOccuranceOfWithEscape(value);
			if (textPos == TextLen)
			{
				throw ExpressionLexer.ParseError(Strings.ExpressionLexer_UnterminatedStringLiteral(textPos, Text));
			}
			NextChar();
			kind = ExpressionTokenKind.StringLiteral;
			break;
		}
		default:
			if (textPos == TextLen)
			{
				kind = ExpressionTokenKind.End;
				break;
			}
			kind = ExpressionTokenKind.Identifier;
			do
			{
				NextChar();
			}
			while (ch.HasValue && IsValidSearchTermChar(ch.Value));
			break;
		}
		token.Kind = kind;
		token.Text = Text.Substring(num, textPos - num);
		token.Position = num;
		if (token.Kind == ExpressionTokenKind.StringLiteral)
		{
			token.Text = token.Text.Substring(1, token.Text.Length - 2).Replace("\\\\", "\\").Replace("\\\"", "\"");
			if (string.IsNullOrEmpty(token.Text))
			{
				throw ExpressionLexer.ParseError(Strings.ExpressionToken_IdentifierExpected(token.Position));
			}
		}
		if (token.Kind == ExpressionTokenKind.Identifier && !KeyWords.Contains(token.Text))
		{
			Match match = InvalidWordPattern.Match(token.Text);
			if (match.Success)
			{
				int index = match.Groups[0].Index;
				throw ExpressionLexer.ParseError(Strings.ExpressionLexer_InvalidCharacter(token.Text[index], token.Position + index, Text));
			}
			token.Kind = ExpressionTokenKind.StringLiteral;
		}
		return token;
	}

	private static bool IsValidSearchTermChar(char val)
	{
		if (!char.IsWhiteSpace(val))
		{
			return val != ')';
		}
		return false;
	}

	private void NextCharWithEscape()
	{
		isEscape = false;
		NextChar();
		if (ch == '\\')
		{
			isEscape = true;
			NextChar();
			if (!ch.HasValue || "\\\"".IndexOf(ch.Value) < 0)
			{
				throw ExpressionLexer.ParseError(Strings.ExpressionLexer_InvalidEscapeSequence(ch, textPos, Text));
			}
		}
	}

	private void AdvanceToNextOccuranceOfWithEscape(char endingValue)
	{
		NextCharWithEscape();
		while (ch.HasValue)
		{
			char? c = ch;
			if (c.GetValueOrDefault() != endingValue || !c.HasValue || isEscape)
			{
				NextCharWithEscape();
				continue;
			}
			break;
		}
	}
}
