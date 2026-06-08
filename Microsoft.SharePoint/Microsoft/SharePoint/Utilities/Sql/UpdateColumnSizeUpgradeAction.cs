using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CF4 RID: 11508
	internal class UpdateColumnSizeUpgradeAction : ISchemaUpgradeAction
	{
		// Token: 0x17009142 RID: 37186
		// (get) Token: 0x0601BD92 RID: 114066 RVA: 0x00976657 File Offset: 0x00974857
		// (set) Token: 0x0601BD93 RID: 114067 RVA: 0x0097665F File Offset: 0x0097485F
		private string TableName { get; set; }

		// Token: 0x17009143 RID: 37187
		// (get) Token: 0x0601BD94 RID: 114068 RVA: 0x00976668 File Offset: 0x00974868
		// (set) Token: 0x0601BD95 RID: 114069 RVA: 0x00976670 File Offset: 0x00974870
		private string ColumnName { get; set; }

		// Token: 0x17009144 RID: 37188
		// (get) Token: 0x0601BD96 RID: 114070 RVA: 0x00976679 File Offset: 0x00974879
		// (set) Token: 0x0601BD97 RID: 114071 RVA: 0x00976681 File Offset: 0x00974881
		private int ColumnSize { get; set; }

		// Token: 0x0601BD98 RID: 114072 RVA: 0x0097668A File Offset: 0x0097488A
		public UpdateColumnSizeUpgradeAction(string tblName, string colName, int colSize)
		{
			this.TableName = tblName;
			this.ColumnName = colName;
			this.ColumnSize = colSize;
		}

		// Token: 0x0601BD99 RID: 114073 RVA: 0x009766A8 File Offset: 0x009748A8
		private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
		{
			Table table = schema.Tables[this.TableName];
			Column column = table.SchemaColumns[this.ColumnName];
			foreach (Column column2 in table.SchemaColumns.Values)
			{
				ComputedColumn computedColumn = column2 as ComputedColumn;
				if (computedColumn != null && computedColumn.Formula != null && -1 != computedColumn.Formula.IndexOf(column.Name, StringComparison.OrdinalIgnoreCase))
				{
					tw.WriteLine("\r\n                        ALTER TABLE [{0}].[{1}] DROP COLUMN [{2}]", schema.SchemaName, this.TableName, computedColumn.Name);
				}
			}
			tw.WriteLine("\r\n                ALTER TABLE [{0}].[{1}] ALTER COLUMN {2}", schema.SchemaName, this.TableName, column.ToStringWithNoNullNoDefault() + (column.Nullable ? " NULL" : " NOT NULL"));
			foreach (Column column3 in table.SchemaColumns.Values)
			{
				ComputedColumn computedColumn2 = column3 as ComputedColumn;
				if (computedColumn2 != null && computedColumn2.Formula != null && -1 != computedColumn2.Formula.IndexOf(column.Name, StringComparison.OrdinalIgnoreCase))
				{
					tw.WriteLine("\r\n                       ALTER TABLE [{0}].[{1}] ADD {2}", schema.SchemaName, this.TableName, computedColumn2.ToString());
				}
			}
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

		// Token: 0x0601BD9A RID: 114074 RVA: 0x009768D4 File Offset: 0x00974AD4
		public void UpdateSchema(SqlSchema schema, TextWriter tw)
		{
			Column column = schema.Tables[this.TableName].SchemaColumns[this.ColumnName];
			if (this.ColumnSize < column.Size)
			{
				throw new InvalidOperationException("UpdateColumnSizeUpgradeAction does not support shrinking columns.");
			}
			if (column.Size != this.ColumnSize)
			{
				column.Size = this.ColumnSize;
				if (tw != null)
				{
					this.GenerateUpgradeScript(schema, tw);
				}
			}
		}
	}
}
