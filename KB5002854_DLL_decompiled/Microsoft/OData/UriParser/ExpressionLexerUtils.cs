namespace Microsoft.OData.UriParser;

internal sealed class ExpressionLexerUtils
{
	private const char SingleSuffixLower = 'f';

	private const char SingleSuffixUpper = 'F';

	internal static bool IsNumeric(ExpressionTokenKind id)
	{
		if (id != ExpressionTokenKind.IntegerLiteral && id != ExpressionTokenKind.DecimalLiteral && id != ExpressionTokenKind.DoubleLiteral && id != ExpressionTokenKind.Int64Literal)
		{
			return id == ExpressionTokenKind.SingleLiteral;
		}
		return true;
	}

	internal static bool IsInfinityOrNaNDouble(string tokenText)
	{
		if (tokenText.Length == 3)
		{
			if (tokenText[0] == "INF"[0])
			{
				return IsInfinityLiteralDouble(tokenText);
			}
			if (tokenText[0] == "NaN"[0])
			{
				return string.CompareOrdinal(tokenText, 0, "NaN", 0, 3) == 0;
			}
		}
		return false;
	}

	internal static bool IsInfinityLiteralDouble(string text)
	{
		return string.CompareOrdinal(text, 0, "INF", 0, text.Length) == 0;
	}

	internal static bool IsInfinityOrNanSingle(string tokenText)
	{
		if (tokenText.Length == 4)
		{
			if (tokenText[0] == "INF"[0])
			{
				return IsInfinityLiteralSingle(tokenText);
			}
			if (tokenText[0] == "NaN"[0])
			{
				if (tokenText[3] == 'f' || tokenText[3] == 'F')
				{
					return string.CompareOrdinal(tokenText, 0, "NaN", 0, 3) == 0;
				}
				return false;
			}
		}
		return false;
	}

	internal static bool IsInfinityLiteralSingle(string text)
	{
		if (text.Length == 4 && (text[3] == 'f' || text[3] == 'F'))
		{
			return string.CompareOrdinal(text, 0, "INF", 0, 3) == 0;
		}
		return false;
	}
}
