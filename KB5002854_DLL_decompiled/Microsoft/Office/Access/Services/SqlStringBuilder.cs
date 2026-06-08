using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Microsoft.Office.Access.Services;

internal class SqlStringBuilder
{
	private StringBuilder m_stringBuilder;

	internal int Length
	{
		get
		{
			return m_stringBuilder.Length;
		}
		set
		{
			m_stringBuilder.Length = value;
		}
	}

	internal string InnerString => m_stringBuilder.ToString();

	internal SqlStringBuilder()
	{
		m_stringBuilder = new StringBuilder();
	}

	internal SqlStringBuilder(int capacity)
	{
		m_stringBuilder = new StringBuilder(capacity);
	}

	internal SqlStringBuilder(SqlString sqlString)
	{
		m_stringBuilder = new StringBuilder(sqlString.ToString());
	}

	internal void Clear()
	{
		m_stringBuilder.Clear();
	}

	internal void AppendConstant(string value)
	{
		m_stringBuilder.Append(value);
	}

	internal void AppendValue(object value)
	{
		m_stringBuilder.Append(SqlSecurity.EscapeValue(value.ToString()));
	}

	internal void AppendValueAsConstant(object value)
	{
		m_stringBuilder.Append(value.ToString());
	}

	internal void AppendIdentifier(string identifier)
	{
		m_stringBuilder.Append(SqlSecurity.EscapeIdentifier(identifier));
	}

	internal void AppendQualifiedIdentifier(params string[] sourceParts)
	{
		AppendQualifiedIdentifier(sourceParts.SkipWhile((string part) => string.IsNullOrEmpty(part)));
	}

	internal void AppendQualifiedIdentifier(IEnumerable<string> sourceParts)
	{
		m_stringBuilder.Append(SqlSecurity.EscapeQualifiedIdentifier(sourceParts));
	}

	internal void AppendParameterizeValue(object value, SqlParameterCollection sqlParamCollection)
	{
		m_stringBuilder.Append(SqlSecurity.ParameterizeValue(value, sqlParamCollection));
	}

	internal void AppendFormat(string format, params SqlString[] args)
	{
		m_stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, format, args));
	}

	internal void AppendLine()
	{
		AppendLine(SqlString.Empty);
	}

	internal void AppendLine(SqlString value)
	{
		m_stringBuilder.AppendLine(value.ToString());
	}

	internal void Append(SqlString escapedString)
	{
		m_stringBuilder.Append(escapedString.ToString());
	}

	internal new SqlString ToString()
	{
		return SqlString.ValueAsConstant(this);
	}

	public override int GetHashCode()
	{
		return m_stringBuilder.GetHashCode();
	}
}
