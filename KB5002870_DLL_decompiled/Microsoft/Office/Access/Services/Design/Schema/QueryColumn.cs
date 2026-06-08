using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Access.Services.Design.Tables;

namespace Microsoft.Office.Access.Services.Design.Schema;

internal class QueryColumn : Column
{
	private bool m_isForeignKey;

	private string m_baseTableName;

	private string m_baseColumnName;

	private string m_baseAliasName;

	private string m_parentTableName;

	private string m_parentColumnName;

	private List<string> m_foreignKeyColumnNames;

	private string m_parameterizedExpression;

	internal string BaseTableName
	{
		get
		{
			return m_baseTableName;
		}
		set
		{
			m_baseTableName = value;
		}
	}

	internal string BaseColumnName
	{
		get
		{
			return m_baseColumnName;
		}
		set
		{
			m_baseColumnName = value;
		}
	}

	internal string BaseAliasName
	{
		get
		{
			return m_baseAliasName;
		}
		set
		{
			m_baseAliasName = value;
		}
	}

	internal string ParentTableName
	{
		get
		{
			return m_parentTableName;
		}
		set
		{
			m_parentTableName = value;
		}
	}

	internal string ParentColumnName
	{
		get
		{
			return m_parentColumnName;
		}
		set
		{
			m_parentColumnName = value;
		}
	}

	internal bool IsForeignKey
	{
		get
		{
			return m_isForeignKey;
		}
		set
		{
			m_isForeignKey = value;
		}
	}

	internal List<string> ForeignKeyColumns
	{
		get
		{
			if (m_foreignKeyColumnNames == null)
			{
				m_foreignKeyColumnNames = new List<string>();
			}
			return m_foreignKeyColumnNames;
		}
		set
		{
			m_foreignKeyColumnNames = value;
		}
	}

	internal string ParameterizedExpression
	{
		get
		{
			return m_parameterizedExpression;
		}
		set
		{
			m_parameterizedExpression = value;
		}
	}

	internal QueryColumn()
	{
	}

	internal QueryColumn(string name, SqlDbType type)
		: base(name, type, -1)
	{
	}

	internal QueryColumn(string name, SqlDbType type, int maxLength)
		: base(name, type, maxLength)
	{
	}

	internal QueryColumn(DataRow row, SqlSourceType parentType, bool validateProperties, IValidateCsdl validateCsdl)
		: base(row, parentType, validateProperties, validateCsdl)
	{
	}
}
