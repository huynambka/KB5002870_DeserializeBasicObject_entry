using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CEF RID: 11503
	internal class AddColumnsToTableUpgradeAction : ISchemaUpgradeAction
	{
		// Token: 0x17009134 RID: 37172
		// (get) Token: 0x0601BD67 RID: 114023 RVA: 0x00976067 File Offset: 0x00974267
		// (set) Token: 0x0601BD68 RID: 114024 RVA: 0x0097606F File Offset: 0x0097426F
		private string TableName { get; set; }

		// Token: 0x17009135 RID: 37173
		// (get) Token: 0x0601BD69 RID: 114025 RVA: 0x00976078 File Offset: 0x00974278
		// (set) Token: 0x0601BD6A RID: 114026 RVA: 0x00976080 File Offset: 0x00974280
		private Column[] Columns { get; set; }

		// Token: 0x0601BD6B RID: 114027 RVA: 0x00976089 File Offset: 0x00974289
		public AddColumnsToTableUpgradeAction(string tableName, Column[] columns)
		{
			this.TableName = tableName;
			this.Columns = columns;
		}

		// Token: 0x0601BD6C RID: 114028 RVA: 0x009760A0 File Offset: 0x009742A0
		private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
		{
			if (this.Columns == null || this.Columns.Length == 0)
			{
				throw new ArgumentException("Columns cannot be empty");
			}
			Table table = schema.Tables[this.TableName];
			tw.WriteLine("\r\nIF NOT EXISTS (SELECT 1 FROM sys.all_columns AS SAC\r\nWHERE \r\n    SAC.object_id = OBJECT_ID(N'[{2}].[{0}]') AND\r\n    SAC.name = '{1}')\r\nBEGIN\r\n    ALTER TABLE [{2}].[{0}] ADD", table.Name, this.Columns[0].Name, schema.SchemaName);
			bool flag = true;
			foreach (Column column in this.Columns)
			{
				if (!column.Nullable && !(column is ComputedColumn))
				{
					throw new ArgumentException("New Column must be Nullable: " + column.Name);
				}
				if (!flag)
				{
					tw.WriteLine(",");
				}
				tw.Write(column.ToString());
				flag = false;
			}
			tw.WriteLine();
			foreach (TVF tvf in table.TVFs.Values)
			{
				List<string> allNames = tvf.GetAllNames();
				foreach (string text in allNames)
				{
					tw.WriteLine("\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{1}].[{0}]') AND type = 'IF')\r\n    EXEC sys.sp_refreshsqlmodule '[{1}].[{0}]'\r\n", text, schema.SchemaName);
				}
			}
			tw.WriteLine("\r\nDECLARE @ViewName sysname\r\nDECLARE viewsToRefresh CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT N'[' +\r\n        OBJECT_SCHEMA_NAME(sed.referencing_id) +\r\n        N'].[' +\r\n        OBJECT_NAME(sed.referencing_id) +\r\n        N']'\r\n    FROM sys.sql_expression_dependencies AS sed\r\n    INNER JOIN sys.objects AS o\r\n    ON o.object_id = sed.referencing_id\r\n        AND o.type = 'V'\r\n    WHERE sed.referenced_id = OBJECT_ID('[{0}].[{1}]')\r\n\r\nOPEN viewsToRefresh\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM viewsToRefresh INTO @ViewName\r\n    IF @@FETCH_STATUS <> 0 \r\n        BREAK\r\n    EXEC sys.sp_refreshview @ViewName\r\nEND\r\nCLOSE viewsToRefresh\r\nDEALLOCATE viewsToRefresh\r\n", schema.SchemaName, table.Name);
			tw.WriteLine("END");
		}

		// Token: 0x0601BD6D RID: 114029 RVA: 0x00976228 File Offset: 0x00974428
		public void UpdateSchema(SqlSchema schema, TextWriter tw)
		{
			Table table = schema.Tables[this.TableName];
			table.AddColumns(this.Columns);
			if (tw != null)
			{
				this.GenerateUpgradeScript(schema, tw);
			}
		}

		// Token: 0x0601BD6E RID: 114030 RVA: 0x00976260 File Offset: 0x00974460
		public void UpdateSchemaNoDuplicate(SqlSchema schema, TextWriter tw)
		{
			Table table = schema.Tables[this.TableName];
			table.AddColumnsNoDuplicate(this.Columns);
			if (tw != null)
			{
				this.GenerateUpgradeScript(schema, tw);
			}
		}
	}
}
