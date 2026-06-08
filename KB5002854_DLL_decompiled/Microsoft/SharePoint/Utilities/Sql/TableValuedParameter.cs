using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class TableValuedParameter
{
	private string m_name;

	private Dictionary<string, Column> m_cols = new Dictionary<string, Column>(StringComparer.OrdinalIgnoreCase);

	private DataTable m_tblSchema;

	public string Name => m_name;

	public Dictionary<string, Column> Columns => m_cols;

	public TableValuedParameter(string name, params Column[] cols)
	{
		m_name = name;
		m_tblSchema = new DataTable(name);
		m_tblSchema.Locale = CultureInfo.CurrentUICulture;
		foreach (Column column in cols)
		{
			if (column.DefaultExpression != null)
			{
				throw new InvalidOperationException("Default expressions are not allowed on TVPs");
			}
			if (column.BaseType == SqlDbType.Variant && !column.TvpNotCallableFromCSharp)
			{
				throw new InvalidOperationException("Variants not allowed on TVPs");
			}
			DataColumn dataColumn = new DataColumn(column.Name, SqlSchema.SqlDbTypeToSystemType(column.BaseType))
			{
				AllowDBNull = column.Nullable
			};
			if (column.Size != 0 && column.BaseType != SqlDbType.VarBinary && column.BaseType != SqlDbType.Binary)
			{
				dataColumn.MaxLength = column.Size;
			}
			m_tblSchema.Columns.Add(dataColumn);
			m_cols.Add(column.Name, column);
		}
	}

	public void BindToSqlParameter(SqlParameter param)
	{
		BindToSqlParameter(param, null);
	}

	public void BindToSqlParameter(SqlParameter param, SqlSchema schema)
	{
		param.SqlDbType = SqlDbType.Structured;
		param.Value = m_tblSchema.Clone();
		string text = ((schema == null) ? "dbo" : schema.SchemaName);
		param.TypeName = "[" + text + "].[" + Name + "]";
	}

	public DataTable BindToSqlCommand(SqlCommand cmd, string paramName)
	{
		return BindToSqlCommand(cmd, paramName, null);
	}

	public DataTable BindToSqlCommand(SqlCommand cmd, string paramName, SqlSchema schema)
	{
		DataTable dataTable = m_tblSchema.Clone();
		SqlParameter sqlParameter = cmd.Parameters.Add(paramName, SqlDbType.Structured);
		sqlParameter.Value = dataTable;
		string text = ((schema == null) ? "dbo" : schema.SchemaName);
		sqlParameter.TypeName = "[" + text + "].[" + Name + "]";
		return dataTable;
	}

	public void GenerateCreateScript(TextWriter tw)
	{
		GenerateCreateScript(tw, null);
	}

	public void GenerateCreateScript(TextWriter tw, SqlSchema schema)
	{
		string text = "";
		foreach (Column value in Columns.Values)
		{
			if (text.Length != 0)
			{
				text += ",\r\n    ";
			}
			string text2 = text;
			text = text2 + "[" + value.Name + "] " + value.GetTypeAsString();
		}
		tw.WriteLine("\r\nCREATE TYPE [{2}].[{0}] AS TABLE (\r\n    {1}\r\n)", Name, text, (schema == null) ? "dbo" : schema.SchemaName);
	}
}
