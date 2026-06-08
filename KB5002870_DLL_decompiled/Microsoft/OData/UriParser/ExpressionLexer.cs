using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

[DebuggerDisplay("ExpressionLexer ({text} @ {textPos} [{token}])")]
internal class ExpressionLexer
{
	private sealed class UnicodeCategoryEqualityComparer : IEqualityComparer<UnicodeCategory>
	{
		public bool Equals(UnicodeCategory x, UnicodeCategory y)
		{
			return x == y;
		}

		public int GetHashCode(UnicodeCategory obj)
		{
			return (int)obj;
		}
	}

	protected readonly string Text;

	protected readonly int TextLen;

	protected int textPos;

	protected char? ch;

	protected ExpressionToken token;

	private static readonly HashSet<UnicodeCategory> AdditionalUnicodeCategoriesForIdentifier = new HashSet<UnicodeCategory>(new UnicodeCategoryEqualityComparer())
	{
		UnicodeCategory.LetterNumber,
		UnicodeCategory.NonSpacingMark,
		UnicodeCategory.SpacingCombiningMark,
		UnicodeCategory.ConnectorPunctuation,
		UnicodeCategory.Format
	};

	private readonly bool useSemicolonDelimeter;

	private readonly bool parsingFunctionParameters;

	private bool ignoreWhitespace;

	internal ExpressionToken CurrentToken
	{
		get
		{
			return token;
		}
		set
		{
			token = value;
		}
	}

	internal string ExpressionText => Text;

	internal int Position => token.Position;

	protected bool IsValidWhiteSpace
	{
		get
		{
			if (((int?)ch).HasValue)
			{
				return char.IsWhiteSpace(ch.Value);
			}
			return false;
		}
	}

	private bool IsValidDigit
	{
		get
		{
			if (((int?)ch).HasValue)
			{
				return char.IsDigit(ch.Value);
			}
			return false;
		}
	}

	private bool IsValidStartingCharForIdentifier
	{
		get
		{
			if (((int?)ch).HasValue)
			{
				if (!char.IsLetter(ch.Value) && ch != '_' && ch != '$')
				{
					return PlatformHelper.GetUnicodeCategory(ch.Value) == UnicodeCategory.LetterNumber;
				}
				return true;
			}
			return false;
		}
	}

	private bool IsValidNonStartingCharForIdentifier
	{
		get
		{
			if (((int?)ch).HasValue)
			{
				if (!char.IsLetterOrDigit(ch.Value))
				{
					return AdditionalUnicodeCategoriesForIdentifier.Contains(PlatformHelper.GetUnicodeCategory(ch.Value));
				}
				return true;
			}
			return false;
		}
	}

	internal ExpressionLexer(string expression, bool moveToFirstToken, bool useSemicolonDelimeter)
		: this(expression, moveToFirstToken, useSemicolonDelimeter, parsingFunctionParameters: false)
	{
	}

	internal ExpressionLexer(string expression, bool moveToFirstToken, bool useSemicolonDelimeter, bool parsingFunctionParameters)
	{
		ignoreWhitespace = true;
		Text = expression;
		TextLen = Text.Length;
		this.useSemicolonDelimeter = useSemicolonDelimeter;
		this.parsingFunctionParameters = parsingFunctionParameters;
		SetTextPos(0);
		if (moveToFirstToken)
		{
			NextToken();
		}
	}

	internal bool TryPeekNextToken(out ExpressionToken resultToken, out Exception error)
	{
		int num = textPos;
		char? c = ch;
		ExpressionToken expressionToken = token;
		resultToken = NextTokenImplementation(out error);
		textPos = num;
		ch = c;
		token = expressionToken;
		return error == null;
	}

	internal ExpressionToken NextToken()
	{
		Exception error = null;
		ExpressionToken result = NextTokenImplementation(out error);
		if (error != null)
		{
			throw error;
		}
		return result;
	}

	internal string ReadDottedIdentifier(bool acceptStar)
	{
		ValidateToken(ExpressionTokenKind.Identifier);
		StringBuilder stringBuilder = null;
		string text = CurrentToken.Text;
		NextToken();
		while (CurrentToken.Kind == ExpressionTokenKind.Dot)
		{
			NextToken();
			if (CurrentToken.Kind != ExpressionTokenKind.Identifier && CurrentToken.Kind != ExpressionTokenKind.QuotedLiteral)
			{
				if (CurrentToken.Kind != ExpressionTokenKind.Star)
				{
					throw ParseError(Strings.ExpressionLexer_SyntaxError(textPos, Text));
				}
				if (!acceptStar || (PeekNextToken().Kind != ExpressionTokenKind.End && PeekNextToken().Kind != ExpressionTokenKind.Comma))
				{
					throw ParseError(Strings.ExpressionLexer_SyntaxError(textPos, Text));
				}
			}
			if (stringBuilder == null)
			{
				stringBuilder = new StringBuilder(text, text.Length + 1 + CurrentToken.Text.Length);
			}
			stringBuilder.Append('.');
			stringBuilder.Append(CurrentToken.Text);
			NextToken();
		}
		if (stringBuilder != null)
		{
			text = stringBuilder.ToString();
		}
		return text;
	}

	internal ExpressionToken PeekNextToken()
	{
		TryPeekNextToken(out var resultToken, out var error);
		if (error != null)
		{
			throw error;
		}
		return resultToken;
	}

	internal bool ExpandIdentifierAsFunction()
	{
		ExpressionTokenKind kind = token.Kind;
		if (kind != ExpressionTokenKind.Identifier)
		{
			return false;
		}
		int num = textPos;
		char? c = ch;
		ExpressionToken expressionToken = token;
		bool flag = ignoreWhitespace;
		ignoreWhitespace = false;
		int position = token.Position;
		while (MoveNextWhenMatch(ExpressionTokenKind.Dot) && MoveNextWhenMatch(ExpressionTokenKind.Identifier))
		{
		}
		bool flag2 = CurrentToken.Kind == ExpressionTokenKind.Identifier && PeekNextToken().Kind == ExpressionTokenKind.OpenParen;
		if (flag2)
		{
			token.Text = Text.Substring(position, textPos - position);
			token.Position = position;
		}
		else
		{
			textPos = num;
			ch = c;
			token = expressionToken;
		}
		ignoreWhitespace = flag;
		return flag2;
	}

	internal void ValidateToken(ExpressionTokenKind t)
	{
		if (token.Kind != t)
		{
			throw ParseError(Strings.ExpressionLexer_SyntaxError(textPos, Text));
		}
	}

	internal string AdvanceThroughExpandOption()
	{
		int num = textPos;
		string result;
		while (true)
		{
			if (ch == '\'')
			{
				AdvanceToNextOccuranceOf('\'');
			}
			if (ch == '(')
			{
				NextChar();
				AdvanceThroughBalancedParentheticalExpression();
				continue;
			}
			if (ch == ';' || ch == ')')
			{
				result = Text.Substring(num, textPos - num);
				break;
			}
			if (!((int?)ch).HasValue)
			{
				result = Text.Substring(num);
				break;
			}
			NextChar();
		}
		NextToken();
		return result;
	}

	internal string AdvanceThroughBalancedParentheticalExpression()
	{
		int position = Position;
		AdvanceThroughBalancedExpression('(', ')');
		return Text.Substring(position, textPos - position);
	}

	protected static Exception ParseError(string message)
	{
		return new ODataException(message);
	}

	protected void NextChar()
	{
		if (textPos < TextLen)
		{
			textPos++;
			if (textPos < TextLen)
			{
				ch = Text[textPos];
				return;
			}
		}
		ch = null;
	}

	protected void ParseWhitespace()
	{
		while (IsValidWhiteSpace)
		{
			NextChar();
		}
	}

	protected void AdvanceToNextOccuranceOf(char endingValue)
	{
		NextChar();
		while (ch.HasValue && ch != endingValue)
		{
			NextChar();
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "This parser method is all about the switch statement and would be harder to maintain if it were broken up.")]
	protected virtual ExpressionToken NextTokenImplementation(out Exception error)
	{
		error = null;
		if (ignoreWhitespace)
		{
			ParseWhitespace();
		}
		int num = textPos;
		ExpressionTokenKind expressionTokenKind;
		switch (ch)
		{
		case '(':
			NextChar();
			expressionTokenKind = ExpressionTokenKind.OpenParen;
			break;
		case ')':
			NextChar();
			expressionTokenKind = ExpressionTokenKind.CloseParen;
			break;
		case ',':
			NextChar();
			expressionTokenKind = ExpressionTokenKind.Comma;
			break;
		case '-':
		{
			bool flag = textPos + 1 < TextLen;
			if (flag && char.IsDigit(Text[textPos + 1]))
			{
				expressionTokenKind = ParseFromDigit();
				if (ExpressionLexerUtils.IsNumeric(expressionTokenKind))
				{
					break;
				}
				SetTextPos(num);
			}
			else if (flag && Text[num + 1] == "INF"[0])
			{
				NextChar();
				ParseIdentifier();
				string text = Text.Substring(num + 1, textPos - num - 1);
				if (ExpressionLexerUtils.IsInfinityLiteralDouble(text))
				{
					expressionTokenKind = ExpressionTokenKind.DoubleLiteral;
					break;
				}
				if (ExpressionLexerUtils.IsInfinityLiteralSingle(text))
				{
					expressionTokenKind = ExpressionTokenKind.SingleLiteral;
					break;
				}
				SetTextPos(num);
			}
			NextChar();
			expressionTokenKind = ExpressionTokenKind.Minus;
			break;
		}
		case '=':
			NextChar();
			expressionTokenKind = ExpressionTokenKind.Equal;
			break;
		case '/':
			NextChar();
			expressionTokenKind = ExpressionTokenKind.Slash;
			break;
		case '?':
			NextChar();
			expressionTokenKind = ExpressionTokenKind.Question;
			break;
		case '.':
			NextChar();
			expressionTokenKind = ExpressionTokenKind.Dot;
			break;
		case '\'':
		{
			char value = ch.Value;
			do
			{
				AdvanceToNextOccuranceOf(value);
				if (textPos == TextLen)
				{
					error = ParseError(Strings.ExpressionLexer_UnterminatedStringLiteral(textPos, Text));
				}
				NextChar();
			}
			while (ch.HasValue && ch.Value == value);
			expressionTokenKind = ExpressionTokenKind.StringLiteral;
			break;
		}
		case '*':
			NextChar();
			expressionTokenKind = ExpressionTokenKind.Star;
			break;
		case ':':
			NextChar();
			expressionTokenKind = ExpressionTokenKind.Colon;
			break;
		case '{':
			NextChar();
			AdvanceThroughBalancedExpression('{', '}');
			expressionTokenKind = ExpressionTokenKind.BracedExpression;
			break;
		case '[':
			NextChar();
			AdvanceThroughBalancedExpression('[', ']');
			expressionTokenKind = ExpressionTokenKind.BracketedExpression;
			break;
		default:
			if (IsValidWhiteSpace)
			{
				ParseWhitespace();
				expressionTokenKind = ExpressionTokenKind.Unknown;
			}
			else if (IsValidStartingCharForIdentifier)
			{
				ParseIdentifier();
				char? c = ch;
				expressionTokenKind = ((c != '-' || !c.HasValue || !TryParseGuid(num)) ? ExpressionTokenKind.Identifier : ExpressionTokenKind.GuidLiteral);
			}
			else if (IsValidDigit)
			{
				expressionTokenKind = ParseFromDigit();
			}
			else if (textPos == TextLen)
			{
				expressionTokenKind = ExpressionTokenKind.End;
			}
			else if (useSemicolonDelimeter && ch == ';')
			{
				NextChar();
				expressionTokenKind = ExpressionTokenKind.SemiColon;
			}
			else if (parsingFunctionParameters && ch == '@')
			{
				NextChar();
				if (textPos == TextLen)
				{
					error = ParseError(Strings.ExpressionLexer_SyntaxError(textPos, Text));
					expressionTokenKind = ExpressionTokenKind.Unknown;
				}
				else if (!IsValidStartingCharForIdentifier)
				{
					error = ParseError(Strings.ExpressionLexer_InvalidCharacter(ch, textPos, Text));
					expressionTokenKind = ExpressionTokenKind.Unknown;
				}
				else
				{
					ParseIdentifier();
					expressionTokenKind = ExpressionTokenKind.ParameterAlias;
				}
			}
			else
			{
				error = ParseError(Strings.ExpressionLexer_InvalidCharacter(ch, textPos, Text));
				expressionTokenKind = ExpressionTokenKind.Unknown;
			}
			break;
		}
		token.Kind = expressionTokenKind;
		token.Text = Text.Substring(num, textPos - num);
		token.Position = num;
		HandleTypePrefixedLiterals();
		return token;
	}

	private bool MoveNextWhenMatch(ExpressionTokenKind id)
	{
		if (id == PeekNextToken().Kind)
		{
			NextToken();
			return true;
		}
		return false;
	}

	private void HandleTypePrefixedLiterals()
	{
		if (token.Kind != ExpressionTokenKind.Identifier)
		{
			return;
		}
		if (ch == '\'')
		{
			IEdmTypeReference edmTypeByCustomLiteralPrefix = CustomUriLiteralPrefixes.GetEdmTypeByCustomLiteralPrefix(token.Text);
			if (edmTypeByCustomLiteralPrefix != null)
			{
				token.SetCustomEdmTypeLiteral(edmTypeByCustomLiteralPrefix);
			}
			else
			{
				token.Kind = GetBuiltInTypesLiteralPrefixWithQuotedValue(token.Text);
			}
			HandleQuotedValues();
		}
		else
		{
			ExpressionTokenKind? builtInTypesLiteralPrefix = GetBuiltInTypesLiteralPrefix(token.Text);
			if (builtInTypesLiteralPrefix.HasValue)
			{
				token.Kind = builtInTypesLiteralPrefix.Value;
			}
		}
	}

	private void HandleQuotedValues()
	{
		int position = token.Position;
		while (true)
		{
			NextChar();
			if (!ch.HasValue || ch == '\'')
			{
				if (!((int?)ch).HasValue)
				{
					throw ParseError(Strings.ExpressionLexer_UnterminatedLiteral(textPos, Text));
				}
				NextChar();
				if (!ch.HasValue || ch != '\'')
				{
					break;
				}
			}
		}
		token.Text = Text.Substring(position, textPos - position);
	}

	private static ExpressionTokenKind? GetBuiltInTypesLiteralPrefix(string tokenText)
	{
		if (ExpressionLexerUtils.IsInfinityOrNaNDouble(tokenText))
		{
			return ExpressionTokenKind.DoubleLiteral;
		}
		if (ExpressionLexerUtils.IsInfinityOrNanSingle(tokenText))
		{
			return ExpressionTokenKind.SingleLiteral;
		}
		switch (tokenText)
		{
		case "true":
		case "false":
			return ExpressionTokenKind.BooleanLiteral;
		case "null":
			return ExpressionTokenKind.NullLiteral;
		default:
			return null;
		}
	}

	private ExpressionTokenKind GetBuiltInTypesLiteralPrefixWithQuotedValue(string tokenText)
	{
		if (string.Equals(tokenText, "duration", StringComparison.OrdinalIgnoreCase))
		{
			return ExpressionTokenKind.DurationLiteral;
		}
		if (string.Equals(tokenText, "binary", StringComparison.OrdinalIgnoreCase))
		{
			return ExpressionTokenKind.BinaryLiteral;
		}
		if (string.Equals(tokenText, "geography", StringComparison.OrdinalIgnoreCase))
		{
			return ExpressionTokenKind.GeographyLiteral;
		}
		if (string.Equals(tokenText, "geometry", StringComparison.OrdinalIgnoreCase))
		{
			return ExpressionTokenKind.GeometryLiteral;
		}
		if (string.Equals(tokenText, "null", StringComparison.OrdinalIgnoreCase))
		{
			throw ParseError(Strings.ExpressionLexer_SyntaxError(textPos, Text));
		}
		return ExpressionTokenKind.QuotedLiteral;
	}

	private ExpressionTokenKind ParseFromDigit()
	{
		int num = textPos;
		char value = ch.Value;
		NextChar();
		ExpressionTokenKind result;
		if (value == '0' && (ch == 'x' || ch == 'X'))
		{
			result = ExpressionTokenKind.BinaryLiteral;
			do
			{
				NextChar();
			}
			while (ch.HasValue && UriParserHelper.IsCharHexDigit(ch.Value));
		}
		else
		{
			result = ExpressionTokenKind.IntegerLiteral;
			while (IsValidDigit)
			{
				NextChar();
			}
			if (ch == '-')
			{
				if (TryParseDate(num))
				{
					return ExpressionTokenKind.DateLiteral;
				}
				if (TryParseDateTimeoffset(num))
				{
					return ExpressionTokenKind.DateTimeOffsetLiteral;
				}
				if (TryParseGuid(num))
				{
					return ExpressionTokenKind.GuidLiteral;
				}
			}
			char? c = ch;
			if (c == ':' && c.HasValue && TryParseTimeOfDay(num))
			{
				return ExpressionTokenKind.TimeOfDayLiteral;
			}
			if (ch.HasValue && char.IsLetter(ch.Value) && TryParseGuid(num))
			{
				return ExpressionTokenKind.GuidLiteral;
			}
			if (ch == '.')
			{
				result = ExpressionTokenKind.DoubleLiteral;
				NextChar();
				ValidateDigit();
				do
				{
					NextChar();
				}
				while (IsValidDigit);
			}
			if (ch == 'E' || ch == 'e')
			{
				result = ExpressionTokenKind.DoubleLiteral;
				NextChar();
				if (ch == '+' || ch == '-')
				{
					NextChar();
				}
				ValidateDigit();
				do
				{
					NextChar();
				}
				while (IsValidDigit);
			}
			if (ch == 'M' || ch == 'm')
			{
				result = ExpressionTokenKind.DecimalLiteral;
				NextChar();
			}
			else if (ch == 'd' || ch == 'D')
			{
				result = ExpressionTokenKind.DoubleLiteral;
				NextChar();
			}
			else if (ch == 'L' || ch == 'l')
			{
				result = ExpressionTokenKind.Int64Literal;
				NextChar();
			}
			else if (ch == 'f' || ch == 'F')
			{
				result = ExpressionTokenKind.SingleLiteral;
				NextChar();
			}
			else
			{
				string numericStr = Text.Substring(num, textPos - num);
				result = MakeBestGuessOnNoSuffixStr(numericStr, result);
			}
		}
		return result;
	}

	private bool TryParseGuid(int tokenPos)
	{
		int index = textPos;
		string text = ParseLiteral(tokenPos);
		if (UriUtils.TryUriStringToGuid(text, out var _))
		{
			return true;
		}
		textPos = index;
		ch = Text[index];
		return false;
	}

	private bool TryParseDateTimeoffset(int tokenPos)
	{
		int index = textPos;
		string text = ParseLiteral(tokenPos);
		if (UriUtils.ConvertUriStringToDateTimeOffset(text, out var _))
		{
			return true;
		}
		textPos = index;
		ch = Text[index];
		return false;
	}

	private bool TryParseDate(int tokenPos)
	{
		int index = textPos;
		string text = ParseLiteral(tokenPos);
		if (UriUtils.TryUriStringToDate(text, out var _))
		{
			return true;
		}
		textPos = index;
		ch = Text[index];
		return false;
	}

	private bool TryParseTimeOfDay(int tokenPos)
	{
		int index = textPos;
		string text = ParseLiteral(tokenPos);
		if (UriUtils.TryUriStringToTimeOfDay(text, out var _))
		{
			return true;
		}
		textPos = index;
		ch = Text[index];
		return false;
	}

	private string ParseLiteral(int tokenPos)
	{
		do
		{
			NextChar();
		}
		while (ch.HasValue && ch != ',' && ch != ')' && ch != ' ');
		if (!((int?)ch).HasValue)
		{
			NextChar();
		}
		return Text.Substring(tokenPos, textPos - tokenPos);
	}

	private static ExpressionTokenKind MakeBestGuessOnNoSuffixStr(string numericStr, ExpressionTokenKind guessedKind)
	{
		int result = 0;
		long result2 = 0L;
		float result3 = 0f;
		double result4 = 0.0;
		decimal result5 = 0m;
		if (guessedKind == ExpressionTokenKind.IntegerLiteral)
		{
			if (int.TryParse(numericStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
			{
				return ExpressionTokenKind.IntegerLiteral;
			}
			if (long.TryParse(numericStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
			{
				return ExpressionTokenKind.Int64Literal;
			}
		}
		bool flag = float.TryParse(numericStr, NumberStyles.Float, CultureInfo.InvariantCulture, out result3);
		bool flag2 = double.TryParse(numericStr, NumberStyles.Float, CultureInfo.InvariantCulture, out result4);
		bool flag3 = decimal.TryParse(numericStr, NumberStyles.Integer | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out result5);
		if (flag2 && flag3)
		{
			decimal result6;
			bool flag4 = decimal.TryParse(result4.ToString("R", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out result6);
			decimal result7;
			bool flag5 = decimal.TryParse(result4.ToString("N29", CultureInfo.InvariantCulture), NumberStyles.Number, CultureInfo.InvariantCulture, out result7);
			if ((flag4 && result6 != result5) || (!flag4 && flag5 && result7 != result5))
			{
				return ExpressionTokenKind.DecimalLiteral;
			}
		}
		if (flag && flag2 && double.Parse(result3.ToString("R", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) != result4)
		{
			return ExpressionTokenKind.DoubleLiteral;
		}
		if (flag)
		{
			return ExpressionTokenKind.SingleLiteral;
		}
		if (flag2)
		{
			return ExpressionTokenKind.DoubleLiteral;
		}
		throw new ODataException(Strings.ExpressionLexer_InvalidNumericString(numericStr));
	}

	private void AdvanceThroughBalancedExpression(char startingCharacter, char endingCharacter)
	{
		int num = 1;
		while (num > 0)
		{
			if (ch == '\'')
			{
				AdvanceToNextOccuranceOf('\'');
			}
			if (ch == startingCharacter)
			{
				num++;
			}
			else if (ch == endingCharacter)
			{
				num--;
			}
			if (!((int?)ch).HasValue)
			{
				throw new ODataException(Strings.ExpressionLexer_UnbalancedBracketExpression);
			}
			NextChar();
		}
	}

	private void ParseIdentifier()
	{
		do
		{
			NextChar();
		}
		while (IsValidNonStartingCharForIdentifier);
	}

	private void SetTextPos(int pos)
	{
		textPos = pos;
		ch = ((textPos < TextLen) ? new char?(Text[textPos]) : ((char?)null));
	}

	private void ValidateDigit()
	{
		if (!IsValidDigit)
		{
			throw ParseError(Strings.ExpressionLexer_DigitExpected(textPos, Text));
		}
	}
}
