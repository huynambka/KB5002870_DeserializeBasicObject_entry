using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CF5 RID: 11509
	internal class RenameColumnUpgradeAction : ISchemaUpgradeAction
	{
		// Token: 0x17009145 RID: 37189
		// (get) Token: 0x0601BD9B RID: 114075 RVA: 0x00976941 File Offset: 0x00974B41
		// (set) Token: 0x0601BD9C RID: 114076 RVA: 0x00976949 File Offset: 0x00974B49
		private string TableName { get; set; }

		// Token: 0x17009146 RID: 37190
		// (get) Token: 0x0601BD9D RID: 114077 RVA: 0x00976952 File Offset: 0x00974B52
		// (set) Token: 0x0601BD9E RID: 114078 RVA: 0x0097695A File Offset: 0x00974B5A
		private string ColumnNameOld { get; set; }

		// Token: 0x17009147 RID: 37191
		// (get) Token: 0x0601BD9F RID: 114079 RVA: 0x00976963 File Offset: 0x00974B63
		// (set) Token: 0x0601BDA0 RID: 114080 RVA: 0x0097696B File Offset: 0x00974B6B
		private string ColumnNameNew { get; set; }

		// Token: 0x0601BDA1 RID: 114081 RVA: 0x00976974 File Offset: 0x00974B74
		public RenameColumnUpgradeAction(string tblName, string colNameOld, string colNameNew)
		{
			this.TableName = tblName;
			this.ColumnNameOld = colNameOld;
			this.ColumnNameNew = colNameNew;
		}

		// Token: 0x0601BDA2 RID: 114082 RVA: 0x00976994 File Offset: 0x00974B94
		private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
		{
			Table table = schema.Tables[this.TableName];
			tw.WriteLine("\r\n                sp_rename '[{0}].[{1}].[{2}]','{3}','COLUMN';", new object[] { schema.SchemaName, this.TableName, this.ColumnNameOld, this.ColumnNameNew });
			foreach (TVF tvf in table.TVFs.Values)
			{
				List<string> allNames = tvf.GetAllNames();
				foreach (string text in allNames)
				{
					tw.WriteLine("\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{1}].[{0}]') AND type = 'IF')\r\n    EXEC sys.sp_refreshsqlmodule '[{1}].[{0}]'\r\n", text, schema.SchemaName);
				}
			}
			tw.WriteLine("\r\nDECLARE @ViewName sysname\r\nDECLARE viewsToRefresh CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT N'[' +\r\n        OBJECT_SCHEMA_NAME(sed.referencing_id) +\r\n        N'].[' +\r\n        OBJECT_NAME(sed.referencing_id) +\r\n        N']'\r\n    FROM sys.sql_expression_dependencies AS sed\r\n    INNER JOIN sys.objects AS o\r\n    ON o.object_id = sed.referencing_id\r\n        AND o.type = 'V'\r\n    WHERE sed.referenced_id = OBJECT_ID('[{0}].[{1}]')\r\n\r\nOPEN viewsToRefresh\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM viewsToRefresh INTO @ViewName\r\n    IF @@FETCH_STATUS <> 0 \r\n        BREAK\r\n    EXEC sys.sp_refreshview @ViewName\r\nEND\r\nCLOSE viewsToRefresh\r\nDEALLOCATE viewsToRefresh\r\n", schema.SchemaName, table.Name);
		}

		// Token: 0x0601BDA3 RID: 114083 RVA: 0x00976A9C File Offset: 0x00974C9C
		public void UpdateSchema(SqlSchema schema, TextWriter tw)
		{
			Table table = schema.Tables[this.TableName];
			Column column = null;
			Column column2 = null;
			if (table.SchemaColumns.ContainsKey(this.ColumnNameOld))
			{
				column = table.SchemaColumns[this.ColumnNameOld];
			}
			if (table.SchemaColumns.ContainsKey(this.ColumnNameNew))
			{
				column2 = table.SchemaColumns[this.ColumnNameNew];
			}
			if (column == null && column2 != null)
			{
				return;
			}
			if (column2 != null)
			{
				throw new InvalidOperationException("Column with name " + this.ColumnNameNew + " already exists in table " + this.TableName);
			}
			if (column == null)
			{
				throw new InvalidOperationException("Column with name " + this.ColumnNameOld + " does not exist in table " + this.TableName);
			}
			table.SchemaColumns.Remove(this.ColumnNameOld);
			column.Name = this.ColumnNameNew;
			table.SchemaColumns.Add(this.ColumnNameNew, column);
			if (tw != null)
			{
				this.GenerateUpgradeScript(schema, tw);
			}
		}
	}
}
