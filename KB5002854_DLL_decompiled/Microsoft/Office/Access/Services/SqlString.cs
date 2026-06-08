using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Access.Services.Expressions.Tree;

namespace Microsoft.Office.Access.Services;

public sealed class SqlString
{
	internal static readonly SqlString Empty = new SqlString("");

	internal static readonly SqlString EscapedEmptyValue = new SqlString("N''");

	internal static readonly SqlString LineBreak = new SqlString("\r\n");

	internal static readonly SqlString Space = new SqlString(" ");

	internal static readonly SqlString Tab = new SqlString("\t");

	internal static readonly SqlString Ampersat = new SqlString("@");

	internal static readonly SqlString Asterisk = new SqlString("*");

	internal static readonly SqlString CloseParen = new SqlString(")");

	internal static readonly SqlString Comma = new SqlString(",");

	internal static readonly SqlString OpenParen = new SqlString("(");

	internal static readonly SqlString Semicolon = new SqlString(";");

	private static readonly Regex s_widthStringRegex = new Regex("^$|^\\((\\d+(,\\d+)?|(MAX))\\)$");

	private string m_string;

	internal int Length => m_string.Length;

	private SqlString(string value)
	{
		m_string = value;
	}

	public static SqlString operator +(SqlString a, SqlString b)
	{
		return new SqlString(a.m_string + b.m_string);
	}

	public static bool operator ==(SqlString a, SqlString b)
	{
		return object.Equals(a, b);
	}

	public static bool operator !=(SqlString a, SqlString b)
	{
		return !object.Equals(a, b);
	}

	public static SqlString Add(SqlString a, SqlString b)
	{
		return a + b;
	}

	public static SqlString Concat(params SqlString[] values)
	{
		return Concat(values.AsEnumerable());
	}

	public static SqlString Concat(IEnumerable<SqlString> values)
	{
		if (values == null || values.Count() <= 0)
		{
			return Empty;
		}
		return values.Aggregate((SqlString a, SqlString b) => a + b);
	}

	public static bool IsNullOrEmpty(SqlString value)
	{
		if (!(value == null))
		{
			return string.IsNullOrEmpty(value.m_string);
		}
		return true;
	}

	public override string ToString()
	{
		return m_string;
	}

	public override bool Equals(object value)
	{
		if (!(value is SqlString))
		{
			return false;
		}
		return string.Equals(m_string, value.ToString());
	}

	public bool Equals(SqlString value, StringComparison comparisonType)
	{
		return string.Equals(m_string, value.ToString(), comparisonType);
	}

	public override int GetHashCode()
	{
		return m_string.GetHashCode();
	}

	internal static SqlString Format(string format, params SqlString[] args)
	{
		return new SqlString(string.Format(CultureInfo.InvariantCulture, format, args));
	}

	internal static SqlString Format(SqlString format, params SqlString[] args)
	{
		return Format(format.m_string, args);
	}

	public int IndexOf(string value, StringComparison comparisonType)
	{
		return m_string.IndexOf(value, comparisonType);
	}

	public SqlString TrimEnd(params char[] trimCharacters)
	{
		return new SqlString(m_string.TrimEnd(trimCharacters));
	}

	public SqlString Replace(string oldValue, SqlString newValue)
	{
		return new SqlString(m_string.Replace(oldValue, newValue.m_string));
	}

	public SqlString Substring(int startIndex)
	{
		return new SqlString(m_string.Substring(startIndex));
	}

	public SqlString Substring(int startIndex, int length)
	{
		return new SqlString(m_string.Substring(startIndex, length));
	}

	public SqlString ToUpperInvariant()
	{
		return new SqlString(m_string.ToUpperInvariant());
	}

	internal static SqlString Constant(params string[] values)
	{
		SqlString empty = Empty;
		foreach (string value in values)
		{
			empty += new SqlString(value);
		}
		return empty;
	}

	internal static SqlString SafeVariableName(string name)
	{
		return new SqlString(SqlSecurity.EnsureSafeVariableName(name));
	}

	internal static SqlString SafeWidthStringAsConstant(string value)
	{
		EnsureSafeWidthString(value);
		return new SqlString(value);
	}

	internal static SqlString SafeEnumValueAsConstant<T>(T enumValue) where T : struct
	{
		if (!typeof(T).IsEnum)
		{
			throw new ArgumentException("Value is invalid.", enumValue.ToString());
		}
		return new SqlString(enumValue.ToString());
	}

	internal static SqlString ValueAsConstant(int value)
	{
		return new SqlString(value.ToString(CultureInfo.InvariantCulture));
	}

	internal static SqlString ValueAsConstant(uint value)
	{
		return new SqlString(value.ToString(CultureInfo.InvariantCulture));
	}

	internal static SqlString ValueAsConstant(float value)
	{
		return new SqlString(value.ToString(CultureInfo.InvariantCulture));
	}

	internal static SqlString ValueAsConstant(double value)
	{
		return new SqlString(value.ToString(CultureInfo.InvariantCulture));
	}

	internal static SqlString ValueAsConstant(DateTime value, SqlDateTimeFormat format)
	{
		return new SqlString(string.Concat(arg1: value.ToString(format switch
		{
			SqlDateTimeFormat.Date => "yyyy-MM-dd", 
			SqlDateTimeFormat.Time => "HH:mm:ss", 
			SqlDateTimeFormat.DateTime => "s", 
			_ => throw new ArgumentException("Not a valid format.", "format"), 
		}, CultureInfo.InvariantCulture), arg0: '\'', arg2: '\''));
	}

	internal static SqlString ValueAsConstant(byte[] value)
	{
		return new SqlString("0x" + BitConverter.ToString(value).Replace("-", string.Empty));
	}

	internal static SqlString ValueAsConstant(SqlDbType? value)
	{
		if (value == SqlDbType.Image)
		{
			return new SqlString(SqlDbType.Int.ToString());
		}
		return new SqlString(value.ToString());
	}

	internal static SqlString ValueAsConstant(TypeInformation typeinfo)
	{
		EnsureSafeWidthString(typeinfo.WidthString);
		return new SqlString(typeinfo.ToString());
	}

	internal static SqlString ValueAsConstant(SqlStringBuilder sqlStringBuilder)
	{
		return new SqlString(sqlStringBuilder.InnerString);
	}

	internal static SqlString ValueAsConstant(SecureSqlCommand command)
	{
		return new SqlString(command.InnerCommandText);
	}

	internal static SqlString ReadSqlScript(string resourceName)
	{
		return new SqlString(SqlUtil.ReadSqlScript(resourceName));
	}

	internal static SqlString ReadSqlScript(Assembly assembly, string resourceName)
	{
		using StreamReader streamReader = new StreamReader(assembly.GetManifestResourceStream(resourceName));
		return new SqlString(streamReader.ReadToEnd());
	}

	internal static SqlString Value(object value)
	{
		return new SqlString(SqlSecurity.EscapeValue(Convert.ToString(value, CultureInfo.InvariantCulture)));
	}

	internal static SqlString Identifier(string identifier)
	{
		return new SqlString(SqlSecurity.EscapeIdentifier(identifier));
	}

	internal static SqlString QualifiedIdentifier(params string[] sourceParts)
	{
		return QualifiedIdentifier(sourceParts.SkipWhile((string part) => string.IsNullOrEmpty(part)));
	}

	internal static SqlString QualifiedIdentifier(IEnumerable<string> sourceParts)
	{
		return new SqlString(SqlSecurity.EscapeQualifiedIdentifier(sourceParts));
	}

	internal static SqlString IdentifierAsValue(params string[] identifiers)
	{
		return new SqlString(SqlSecurity.EscapeIdentifierAsValue(identifiers));
	}

	internal static SqlString Comment(string comment, bool isHeader)
	{
		return new SqlString(SqlSecurity.EscapeComment(comment, isHeader));
	}

	internal static SqlString ParameterizeValue(object value, SqlParameterCollection sqlParamCollection)
	{
		return new SqlString(SqlSecurity.ParameterizeValue(value, sqlParamCollection));
	}

	internal static SqlString RegexMatches(SqlString input, string pattern, RegexOptions options)
	{
		MatchCollection matchCollection = Regex.Matches(input.m_string, pattern, options);
		if (matchCollection.Count <= 0)
		{
			return Empty;
		}
		return new SqlString(string.Concat(from Match match in matchCollection
			select match.Value));
	}

	internal static IEnumerable<SqlString> RegexSplit(SqlString input, string pattern, RegexOptions options)
	{
		return from str in Regex.Split(input.m_string, pattern, options)
			select new SqlString(str);
	}

	internal static SqlString RegexReplace(SqlString input, string pattern, SqlString replacement, RegexOptions options)
	{
		return new SqlString(Regex.Replace(input.m_string, pattern, replacement.m_string, options));
	}

	internal static SqlString ExpressionTSqlDecoder(TreeNode treeNode)
	{
		return new SqlString(TSqlDecoder.DecodeTree(treeNode));
	}

	internal static SqlString ExpressionTypeDeductionTSqlDecoder(TreeNode treeNode)
	{
		return new SqlString(TypeDeductionTSqlDecoder.DecodeTree(treeNode));
	}

	private static void EnsureSafeWidthString(string value)
	{
		if (value != null && !s_widthStringRegex.IsMatch(value.ToUpperInvariant()))
		{
			throw new ArgumentException("Value is not a valid widthstring.", value);
		}
	}
}
