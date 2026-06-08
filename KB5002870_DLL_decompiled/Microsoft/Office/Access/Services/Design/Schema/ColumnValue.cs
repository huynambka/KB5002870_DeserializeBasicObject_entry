using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.Serialization;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Access.Services.Host;

namespace Microsoft.Office.Access.Services.Design.Schema;

[DataContract]
public class ColumnValue
{
	private AxlExpression m_axlExpression;

	private object m_expressionValue;

	internal virtual ExpressionContexts ExpressionParsingContext => ExpressionContexts.ValidationAndDefaultValues;

	public XElement AxlValue
	{
		get
		{
			return m_axlExpression.AxlValue;
		}
		set
		{
			m_axlExpression.AxlValue = value;
		}
	}

	internal Expression ExpressionValue => m_axlExpression.ExpressionValue;

	public IEnumerable<string> ParentColumns
	{
		get
		{
			if (ExpressionValue == null)
			{
				return null;
			}
			return ExpressionValue.Dependencies;
		}
	}

	public SqlString SqlExpression
	{
		get
		{
			if (m_axlExpression == null)
			{
				return SqlString.Empty;
			}
			return m_axlExpression.ExpressionValue.GetSqlExpression();
		}
	}

	[DataMember]
	public object Value
	{
		get
		{
			return m_expressionValue;
		}
		set
		{
			m_expressionValue = value;
		}
	}

	internal ColumnValue(Table table)
		: this(null, table)
	{
	}

	internal ColumnValue(XElement axlValue)
		: this(axlValue, null)
	{
	}

	internal ColumnValue(XElement axlValue, Table table)
	{
		m_axlExpression = new AxlExpression(axlValue, table);
	}

	internal static bool EqualsDefinition(ColumnValue columnValueLhs, ColumnValue columnValueRhs)
	{
		if (columnValueLhs == null && columnValueRhs == null)
		{
			return true;
		}
		if (columnValueLhs != null && columnValueRhs != null)
		{
			if (columnValueLhs.AxlValue != null || columnValueRhs.AxlValue != null)
			{
				return AxlExpression.EqualsDefinition(columnValueLhs.m_axlExpression, columnValueRhs.m_axlExpression);
			}
			return columnValueLhs.SqlExpression.Equals(columnValueRhs.SqlExpression, StringComparison.Ordinal);
		}
		return false;
	}

	internal void EvaluateDefaultValue(SecureSqlCommand command)
	{
		if (m_expressionValue != null || !(SqlExpression != SqlString.Empty))
		{
			return;
		}
		AccessFeature accessFeature = new AccessFeature(AccessFeatureId.AccessReduceSqlRoundtrips);
		if (accessFeature.IsFeatureFlighted())
		{
			if (!ExpressionValue.TryPreEvaluateLiteral(out m_expressionValue))
			{
				command.CommandType = CommandType.Text;
				command.CommandText = SqlScript.SelectClause(SqlExpression);
				m_expressionValue = command.ExecuteScalarLogged();
			}
		}
		else
		{
			command.CommandType = CommandType.Text;
			command.CommandText = SqlScript.SelectClause(SqlExpression);
			m_expressionValue = command.ExecuteScalarLogged();
		}
	}
}
