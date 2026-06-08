using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class UpdateColumnSizeUpgradeAction : ISchemaUpgradeAction
{
	private string TableName { get; set; }

	private string ColumnName { get; set; }

	private int ColumnSize { get; set; }

	public UpdateColumnSizeUpgradeAction(string tblName, string colName, int colSize)
	{
		TableName = tblName;
		ColumnName = colName;
		ColumnSize = colSize;
	}

	private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
	{
		Table table = schema.Tables[TableName];
		Column column = table.SchemaColumns[ColumnName];
		foreach (Column value in table.SchemaColumns.Values)
		{
			if (value is ComputedColumn { Formula: not null } computedColumn && -1 != computedColumn.Formula.IndexOf(column.Name, StringComparison.OrdinalIgnoreCase))
			{
				tw.WriteLine("\r\n                        ALTER TABLE [{0}].[{1}] DROP COLUMN [{2}]", schema.SchemaName, TableName, computedColumn.Name);
			}
		}
		tw.WriteLine("\r\n                ALTER TABLE [{0}].[{1}] ALTER COLUMN {2}", schema.SchemaName, TableName, column.ToStringWithNoNullNoDefault() + (column.Nullable ? " NULL" : " NOT NULL"));
		foreach (Column value2 in table.SchemaColumns.Values)
		{
			if (value2 is ComputedColumn { Formula: not null } computedColumn2 && -1 != computedColumn2.Formula.IndexOf(column.Name, StringComparison.OrdinalIgnoreCase))
			{
				tw.WriteLine("\r\n                       ALTER TABLE [{0}].[{1}] ADD {2}", schema.SchemaName, TableName, computedColumn2.ToString());
			}
		}
		foreach (TVF value3 in table.TVFs.Values)
		{
			List<string> allNames = value3.GetAllNames();
			foreach (string item in allNames)
			{
				tw.WriteLine("\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{1}].[{0}]') AND type = 'IF')\r\n    EXEC sys.sp_refreshsqlmodule '[{1}].[{0}]'\r\n", item, schema.SchemaName);
			}
		}
		tw.WriteLine("\r\nDECLARE @ViewName sysname\r\nDECLARE viewsToRefresh CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT N'[' +\r\n        OBJECT_SCHEMA_NAME(sed.referencing_id) +\r\n        N'].[' +\r\n        OBJECT_NAME(sed.referencing_id) +\r\n        N']'\r\n    FROM sys.sql_expression_dependencies AS sed\r\n    INNER JOIN sys.objects AS o\r\n    ON o.object_id = sed.referencing_id\r\n        AND o.type = 'V'\r\n    WHERE sed.referenced_id = OBJECT_ID('[{0}].[{1}]')\r\n\r\nOPEN viewsToRefresh\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM viewsToRefresh INTO @ViewName\r\n    IF @@FETCH_STATUS <> 0 \r\n        BREAK\r\n    EXEC sys.sp_refreshview @ViewName\r\nEND\r\nCLOSE viewsToRefresh\r\nDEALLOCATE viewsToRefresh\r\n", schema.SchemaName, table.Name);
	}

	public void UpdateSchema(SqlSchema schema, TextWriter tw)
	{
		Column column = schema.Tables[TableName].SchemaColumns[ColumnName];
		if (ColumnSize < column.Size)
		{
			throw new InvalidOperationException("UpdateColumnSizeUpgradeAction does not support shrinking columns.");
		}
		if (column.Size != ColumnSize)
		{
			column.Size = ColumnSize;
			if (tw != null)
			{
				GenerateUpgradeScript(schema, tw);
			}
		}
	}
}
