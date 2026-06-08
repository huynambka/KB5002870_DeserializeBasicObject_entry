using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.DataMacros;

internal class DataContextFrame
{
	private string m_alias;

	private string m_tableOrQuerySource;

	private SqlString m_whereCondition;

	private string m_originalWhereCondition;

	private SqlString m_cursor;

	private string m_lastCreateRecordID;

	private IDictionary<string, TempVariable> m_tempVariables;

	private IList<SqlString> m_queryParameterExpressions;

	private SqlString m_orderBy;

	public string Alias
	{
		get
		{
			return m_alias;
		}
		set
		{
			m_alias = value;
		}
	}

	public string LastCreateRecordID
	{
		get
		{
			return m_lastCreateRecordID;
		}
		set
		{
			m_lastCreateRecordID = value;
		}
	}

	public string TableOrQuerySource
	{
		get
		{
			return m_tableOrQuerySource;
		}
		set
		{
			m_tableOrQuerySource = value;
		}
	}

	public SqlString WhereCondition
	{
		get
		{
			return m_whereCondition;
		}
		set
		{
			m_whereCondition = value;
		}
	}

	public string OriginalWhereCondition
	{
		get
		{
			return m_originalWhereCondition;
		}
		set
		{
			m_originalWhereCondition = value;
		}
	}

	public SqlString Cursor
	{
		get
		{
			return m_cursor;
		}
		set
		{
			m_cursor = value;
		}
	}

	public IDictionary<string, TempVariable> TempVariables => m_tempVariables;

	public IList<SqlString> QueryParameters
	{
		get
		{
			return m_queryParameterExpressions;
		}
		set
		{
			m_queryParameterExpressions = value;
		}
	}

	public SqlString OrderByStatement
	{
		get
		{
			return m_orderBy;
		}
		set
		{
			m_orderBy = value;
		}
	}

	public DataContextFrame(string tableOrQuerySource, string alias, SqlString whereCondition = null)
	{
		m_alias = alias;
		m_tableOrQuerySource = tableOrQuerySource;
		m_whereCondition = whereCondition;
		m_originalWhereCondition = null;
		m_cursor = null;
		m_lastCreateRecordID = null;
		m_tempVariables = new Dictionary<string, TempVariable>(SqlIdentifierComparer.Comparer);
		m_queryParameterExpressions = new List<SqlString>();
		m_orderBy = null;
	}

	public SqlString GetTempVariablesSetup(AxlToTSqlContext context)
	{
		bool flag = true;
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(32 * TempVariables.Count());
		SqlStringBuilder sqlStringBuilder2 = new SqlStringBuilder(128 * TempVariables.Count());
		foreach (KeyValuePair<string, TempVariable> tempVariable in TempVariables)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				sqlStringBuilder.AppendLine();
			}
			sqlStringBuilder.AppendFormat("DECLARE @{0} {1}", tempVariable.Value.Name, SqlString.ValueAsConstant(tempVariable.Value.TypeInfo));
		}
		sqlStringBuilder2.Append(MacroCompilationUtility.GetSelectStatementForDefaultValue(context, TableOrQuerySource, TempVariables));
		return SqlString.Format("{0}\r\n{1}", sqlStringBuilder.ToString(), sqlStringBuilder2.ToString());
	}

	public SqlString GetWhereConditionFromPrimaryKey(AxlToTSqlContext context, IList<Column> primaryKey)
	{
		if (primaryKey.Count == 0)
		{
			return SqlString.Empty;
		}
		AddVariablesForPrimaryKey(context, primaryKey);
		SqlString sqlString = primaryKey.Select((Column column) => SqlScript.EqualsClause(SqlString.Identifier(column.Name), SqlString.Ampersat + TempVariables[column.Name].Name)).SeparateBy(" AND ");
		return SqlString.Constant("WHERE") + SqlString.LineBreak + SqlString.Tab + sqlString;
	}

	public void AddVariablesForPrimaryKey(AxlToTSqlContext context, IList<Column> primaryKey)
	{
		foreach (Column item in primaryKey)
		{
			if (!TempVariables.ContainsKey(item.Name))
			{
				TempVariable value = new TempVariable(varType: new TypeInformation(item), varName: context.GetNewTempVarName());
				TempVariables.Add(item.Name, value);
			}
		}
	}

	public void RemoveVariablesForPrimaryKey(IList<Column> primaryKey)
	{
		foreach (Column item in primaryKey)
		{
			TempVariables.Remove(item.Name);
		}
	}

	public void ResetVariablesIsSetFieldTarget()
	{
		if (!new AccessFeature(AccessFeatureId.AccessEditRecordCompilerFix).IsFeatureFlighted())
		{
			return;
		}
		List<KeyValuePair<string, TempVariable>> list = TempVariables.Where((KeyValuePair<string, TempVariable> item) => item.Value.isSetFieldTarget).ToList();
		foreach (KeyValuePair<string, TempVariable> item in list)
		{
			TempVariable value = item.Value;
			value.isSetFieldTarget = false;
			TempVariables[item.Key] = value;
		}
		ULS.SendTraceTag(7354242u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "DataContextFrame.ResetVariablesIsSetFieldTarget: {0} Temp Variable(s) Reset.", list.Count.ToString(CultureInfo.InvariantCulture));
	}
}
