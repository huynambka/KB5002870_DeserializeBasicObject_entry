using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Access.Services;

internal static class SqlSecurity
{
	private static readonly Regex s_variableRegex = new Regex("^(\\p{L}|\\p{Nd}|\\$|#|_)(\\p{L}|\\p{Nd}|@|\\$|#|_){0,126}$");

	internal static string EscapeIdentifier(string identifier)
	{
		return EscapeStringCore(identifier, "[", "]", "]]");
	}

	internal static string EscapeQualifiedIdentifier(params string[] sourceParts)
	{
		return EscapeQualifiedIdentifier(sourceParts.SkipWhile((string part) => string.IsNullOrEmpty(part)));
	}

	internal static string EscapeQualifiedIdentifier(IEnumerable<string> sourceParts)
	{
		if (sourceParts == null || sourceParts.Count() == 0)
		{
			return string.Empty;
		}
		return sourceParts.Select((string source) => (!string.IsNullOrEmpty(source)) ? EscapeIdentifier(source) : string.Empty).Aggregate((string sourceA, string sourceB) => sourceA + "." + sourceB);
	}

	internal static string EscapeValue(string value)
	{
		return EscapeStringCore(value, "N'", "'", "''");
	}

	internal static string EscapeIdentifierAsValue(string[] identifiers)
	{
		if (identifiers == null || identifiers.Count() == 0)
		{
			return string.Empty;
		}
		string value = identifiers.Aggregate(delegate(string a, string b)
		{
			if (string.IsNullOrEmpty(a))
			{
				return b;
			}
			return string.IsNullOrEmpty(b) ? a : (a + "." + b);
		});
		return EscapeValue(value);
	}

	internal static string ParameterizeValue(object value, SqlParameterCollection sqlParamCollection)
	{
		string text = "p" + sqlParamCollection.Count.ToString(CultureInfo.InvariantCulture);
		sqlParamCollection.AddWithValue(text, value);
		return "@" + text;
	}

	internal static string EscapeComment(string value, bool isHeader)
	{
		string text = value.Replace("/*", "  ").Replace("*/", "  ");
		if (isHeader)
		{
			return "/*----------------------------------------------------------------------------\r\n\t" + text + "\r\n----------------------------------------------------------------------------*/\r\n";
		}
		return "/* " + text + " */";
	}

	internal static bool IsSafeVariableName(string name)
	{
		return s_variableRegex.IsMatch(name);
	}

	internal static string EnsureSafeVariableName(string name)
	{
		if (!IsSafeVariableName(name))
		{
			throw new ArgumentException("Variable/parameter name is invalid.", name);
		}
		return name;
	}

	private static string EscapeStringCore(string input, string quotePrefix, string quoteSuffix, string quoteSuffixSubstitution)
	{
		StringBuilder stringBuilder = new StringBuilder(input.Length + 6);
		stringBuilder.Append(quotePrefix);
		stringBuilder.Append(input.Replace(quoteSuffix, quoteSuffixSubstitution));
		stringBuilder.Append(quoteSuffix);
		return stringBuilder.ToString();
	}
}
