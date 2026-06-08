using System;
using System.Globalization;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal static class UriParserHelper
{
	internal static bool IsCharHexDigit(char c)
	{
		if ((c < '0' || c > '9') && (c < 'a' || c > 'f'))
		{
			if (c >= 'A')
			{
				return c <= 'F';
			}
			return false;
		}
		return true;
	}

	internal static bool TryRemovePrefix(string prefix, ref string text)
	{
		return TryRemoveLiteralPrefix(prefix, ref text);
	}

	internal static bool TryRemoveQuotes(ref string text)
	{
		if (text.Length < 2)
		{
			return false;
		}
		char c = text[0];
		if (c != '\'' || text[text.Length - 1] != c)
		{
			return false;
		}
		string text2 = text.Substring(1, text.Length - 2);
		int startIndex = 0;
		while (true)
		{
			int num = text2.IndexOf(c, startIndex);
			if (num < 0)
			{
				break;
			}
			text2 = text2.Remove(num, 1);
			if (text2.Length < num + 1 || text2[num] != c)
			{
				return false;
			}
			startIndex = num + 1;
		}
		text = text2;
		return true;
	}

	internal static string RemoveQuotes(string text)
	{
		char value = text[0];
		string text2 = text.Substring(1, text.Length - 2);
		int startIndex = 0;
		while (true)
		{
			int num = text2.IndexOf(value, startIndex);
			if (num < 0)
			{
				break;
			}
			text2 = text2.Remove(num, 1);
			startIndex = num + 1;
		}
		return text2;
	}

	internal static bool TryRemoveLiteralSuffix(string suffix, ref string text)
	{
		text = text.Trim();
		if (text.Length <= suffix.Length || IsValidNumericConstant(text) || !text.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		text = text.Substring(0, text.Length - suffix.Length);
		return true;
	}

	internal static bool TryRemoveLiteralPrefix(string prefix, ref string text)
	{
		if (text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
		{
			text = text.Remove(0, prefix.Length);
			return true;
		}
		return false;
	}

	internal static void ValidatePrefixLiteral(string typePrefixLiteralName)
	{
		if (!typePrefixLiteralName.ToCharArray().All((char x) => char.IsLetter(x) || x == '.'))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Strings.UriParserHelper_InvalidPrefixLiteral(typePrefixLiteralName)));
		}
	}

	internal static bool IsUriValueQuoted(string text)
	{
		if (text.Length < 2 || text[0] != '\'' || text[text.Length - 1] != '\'')
		{
			return false;
		}
		int num = 1;
		while (num < text.Length - 1)
		{
			int num2 = text.IndexOf('\'', num, text.Length - num - 1);
			if (num2 == -1)
			{
				break;
			}
			if (num2 == text.Length - 2 || text[num2 + 1] != '\'')
			{
				return false;
			}
			num = num2 + 2;
		}
		return true;
	}

	internal static IEdmTypeReference GetLiteralEdmTypeReference(ExpressionTokenKind tokenKind)
	{
		return (IEdmTypeReference)(tokenKind switch
		{
			ExpressionTokenKind.BooleanLiteral => EdmCoreModel.Instance.GetBoolean(false), 
			ExpressionTokenKind.DecimalLiteral => EdmCoreModel.Instance.GetDecimal(false), 
			ExpressionTokenKind.StringLiteral => EdmCoreModel.Instance.GetString(true), 
			ExpressionTokenKind.Int64Literal => EdmCoreModel.Instance.GetInt64(false), 
			ExpressionTokenKind.IntegerLiteral => EdmCoreModel.Instance.GetInt32(false), 
			ExpressionTokenKind.DoubleLiteral => EdmCoreModel.Instance.GetDouble(false), 
			ExpressionTokenKind.SingleLiteral => EdmCoreModel.Instance.GetSingle(false), 
			ExpressionTokenKind.GuidLiteral => EdmCoreModel.Instance.GetGuid(false), 
			ExpressionTokenKind.BinaryLiteral => EdmCoreModel.Instance.GetBinary(true), 
			ExpressionTokenKind.DateLiteral => EdmCoreModel.Instance.GetDate(false), 
			ExpressionTokenKind.DateTimeOffsetLiteral => EdmCoreModel.Instance.GetDateTimeOffset(false), 
			ExpressionTokenKind.DurationLiteral => EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, false), 
			ExpressionTokenKind.GeographyLiteral => EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)16, false), 
			ExpressionTokenKind.GeometryLiteral => EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)24, false), 
			ExpressionTokenKind.QuotedLiteral => EdmCoreModel.Instance.GetString(true), 
			ExpressionTokenKind.TimeOfDayLiteral => EdmCoreModel.Instance.GetTimeOfDay(false), 
			_ => null, 
		});
	}

	private static bool IsValidNumericConstant(string text)
	{
		if (!string.Equals(text, "INF", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "-INF", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(text, "NaN", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}
}
