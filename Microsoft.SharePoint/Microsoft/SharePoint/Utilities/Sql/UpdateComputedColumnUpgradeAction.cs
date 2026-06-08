using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CF3 RID: 11507
	internal class UpdateComputedColumnUpgradeAction : ISchemaUpgradeAction
	{
		// Token: 0x1700913F RID: 37183
		// (get) Token: 0x0601BD89 RID: 114057 RVA: 0x00976498 File Offset: 0x00974698
		// (set) Token: 0x0601BD8A RID: 114058 RVA: 0x009764A0 File Offset: 0x009746A0
		private string TableName { get; set; }

		// Token: 0x17009140 RID: 37184
		// (get) Token: 0x0601BD8B RID: 114059 RVA: 0x009764A9 File Offset: 0x009746A9
		// (set) Token: 0x0601BD8C RID: 114060 RVA: 0x009764B1 File Offset: 0x009746B1
		private string ColumnName { get; set; }

		// Token: 0x17009141 RID: 37185
		// (get) Token: 0x0601BD8D RID: 114061 RVA: 0x009764BA File Offset: 0x009746BA
		// (set) Token: 0x0601BD8E RID: 114062 RVA: 0x009764C2 File Offset: 0x009746C2
		private string ColumnDefinition { get; set; }

		// Token: 0x0601BD8F RID: 114063 RVA: 0x009764CB File Offset: 0x009746CB
		public UpdateComputedColumnUpgradeAction(string tblName, string colName, string colDef)
		{
			this.TableName = tblName;
			this.ColumnName = colName;
			this.ColumnDefinition = colDef;
		}

		// Token: 0x0601BD90 RID: 114064 RVA: 0x009764E8 File Offset: 0x009746E8
		private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
		{
			Table table = schema.Tables[this.TableName];
			ComputedColumn computedColumn = (ComputedColumn)table.SchemaColumns[this.ColumnName];
			tw.WriteLine("\r\n                ALTER TABLE [{0}].[{1}] DROP COLUMN [{2}]\r\n                ALTER TABLE [{0}].[{1}] ADD {3}", new object[]
			{
				schema.SchemaName,
				this.TableName,
				this.ColumnName,
				computedColumn.ToString()
			});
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

		// Token: 0x0601BD91 RID: 114065 RVA: 0x0097660C File Offset: 0x0097480C
		public void UpdateSchema(SqlSchema schema, TextWriter tw)
		{
			ComputedColumn computedColumn = (ComputedColumn)schema.Tables[this.TableName].SchemaColumns[this.ColumnName];
			computedColumn.Formula = this.ColumnDefinition;
			if (tw != null)
			{
				this.GenerateUpgradeScript(schema, tw);
			}
		}
	}
}
