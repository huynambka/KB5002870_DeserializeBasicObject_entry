using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CBF RID: 11455
	[Serializable]
	internal class TableValuedParameter
	{
		// Token: 0x170090FB RID: 37115
		// (get) Token: 0x0601BC7B RID: 113787 RVA: 0x00972E77 File Offset: 0x00971077
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x170090FC RID: 37116
		// (get) Token: 0x0601BC7C RID: 113788 RVA: 0x00972E7F File Offset: 0x0097107F
		public Dictionary<string, Column> Columns
		{
			get
			{
				return this.m_cols;
			}
		}

		// Token: 0x0601BC7D RID: 113789 RVA: 0x00972E88 File Offset: 0x00971088
		public TableValuedParameter(string name, params Column[] cols)
		{
			this.m_name = name;
			this.m_tblSchema = new DataTable(name);
			this.m_tblSchema.Locale = CultureInfo.CurrentUICulture;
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
				DataColumn dataColumn = new DataColumn(column.Name, SqlSchema.SqlDbTypeToSystemType(column.BaseType));
				dataColumn.AllowDBNull = column.Nullable;
				if (column.Size != 0 && column.BaseType != SqlDbType.VarBinary && column.BaseType != SqlDbType.Binary)
				{
					dataColumn.MaxLength = column.Size;
				}
				this.m_tblSchema.Columns.Add(dataColumn);
				this.m_cols.Add(column.Name, column);
			}
		}

		// Token: 0x0601BC7E RID: 113790 RVA: 0x00972F85 File Offset: 0x00971185
		public void BindToSqlParameter(SqlParameter param)
		{
			this.BindToSqlParameter(param, null);
		}

		// Token: 0x0601BC7F RID: 113791 RVA: 0x00972F90 File Offset: 0x00971190
		public void BindToSqlParameter(SqlParameter param, SqlSchema schema)
		{
			param.SqlDbType = SqlDbType.Structured;
			param.Value = this.m_tblSchema.Clone();
			string text = ((schema == null) ? "dbo" : schema.SchemaName);
			param.TypeName = string.Concat(new string[] { "[", text, "].[", this.Name, "]" });
		}

		// Token: 0x0601BC80 RID: 113792 RVA: 0x00972FFF File Offset: 0x009711FF
		public DataTable BindToSqlCommand(SqlCommand cmd, string paramName)
		{
			return this.BindToSqlCommand(cmd, paramName, null);
		}

		// Token: 0x0601BC81 RID: 113793 RVA: 0x0097300C File Offset: 0x0097120C
		public DataTable BindToSqlCommand(SqlCommand cmd, string paramName, SqlSchema schema)
		{
			DataTable dataTable = this.m_tblSchema.Clone();
			SqlParameter sqlParameter = cmd.Parameters.Add(paramName, SqlDbType.Structured);
			sqlParameter.Value = dataTable;
			string text = ((schema == null) ? "dbo" : schema.SchemaName);
			sqlParameter.TypeName = string.Concat(new string[] { "[", text, "].[", this.Name, "]" });
			return dataTable;
		}

		// Token: 0x0601BC82 RID: 113794 RVA: 0x00973085 File Offset: 0x00971285
		public void GenerateCreateScript(TextWriter tw)
		{
			this.GenerateCreateScript(tw, null);
		}

		// Token: 0x0601BC83 RID: 113795 RVA: 0x00973090 File Offset: 0x00971290
		public void GenerateCreateScript(TextWriter tw, SqlSchema schema)
		{
			string text = "";
			foreach (Column column in this.Columns.Values)
			{
				if (text.Length != 0)
				{
					text += ",\r\n    ";
				}
				string text2 = text;
				text = string.Concat(new string[]
				{
					text2,
					"[",
					column.Name,
					"] ",
					column.GetTypeAsString()
				});
			}
			tw.WriteLine("\r\nCREATE TYPE [{2}].[{0}] AS TABLE (\r\n    {1}\r\n)", this.Name, text, (schema == null) ? "dbo" : schema.SchemaName);
		}

		// Token: 0x04017460 RID: 95328
		private string m_name;

		// Token: 0x04017461 RID: 95329
		private Dictionary<string, Column> m_cols = new Dictionary<string, Column>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04017462 RID: 95330
		private DataTable m_tblSchema;
	}
}
