using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class RenameColumnUpgradeAction : ISchemaUpgradeAction
{
	private string TableName { get; set; }

	private string ColumnNameOld { get; set; }

	private string ColumnNameNew { get; set; }

	public RenameColumnUpgradeAction(string tblName, string colNameOld, string colNameNew)
	{
		TableName = tblName;
		ColumnNameOld = colNameOld;
		ColumnNameNew = colNameNew;
	}

	private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
	{
		Table table = schema.Tables[TableName];
		tw.WriteLine("\r\n                sp_rename '[{0}].[{1}].[{2}]','{3}','COLUMN';", schema.SchemaName, TableName, ColumnNameOld, ColumnNameNew);
		foreach (TVF value in table.TVFs.Values)
		{
			List<string> allNames = value.GetAllNames();
			foreach (string item in allNames)
			{
				tw.WriteLine("\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{1}].[{0}]') AND type = 'IF')\r\n    EXEC sys.sp_refreshsqlmodule '[{1}].[{0}]'\r\n", item, schema.SchemaName);
			}
		}
		tw.WriteLine("\r\nDECLARE @ViewName sysname\r\nDECLARE viewsToRefresh CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT N'[' +\r\n        OBJECT_SCHEMA_NAME(sed.referencing_id) +\r\n        N'].[' +\r\n        OBJECT_NAME(sed.referencing_id) +\r\n        N']'\r\n    FROM sys.sql_expression_dependencies AS sed\r\n    INNER JOIN sys.objects AS o\r\n    ON o.object_id = sed.referencing_id\r\n        AND o.type = 'V'\r\n    WHERE sed.referenced_id = OBJECT_ID('[{0}].[{1}]')\r\n\r\nOPEN viewsToRefresh\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM viewsToRefresh INTO @ViewName\r\n    IF @@FETCH_STATUS <> 0 \r\n        BREAK\r\n    EXEC sys.sp_refreshview @ViewName\r\nEND\r\nCLOSE viewsToRefresh\r\nDEALLOCATE viewsToRefresh\r\n", schema.SchemaName, table.Name);
	}

	public void UpdateSchema(SqlSchema schema, TextWriter tw)
	{
		Table table = schema.Tables[TableName];
		Column column = null;
		Column column2 = null;
		if (table.SchemaColumns.ContainsKey(ColumnNameOld))
		{
			column = table.SchemaColumns[ColumnNameOld];
		}
		if (table.SchemaColumns.ContainsKey(ColumnNameNew))
		{
			column2 = table.SchemaColumns[ColumnNameNew];
		}
		if (column != null || column2 == null)
		{
			if (column2 != null)
			{
				throw new InvalidOperationException("Column with name " + ColumnNameNew + " already exists in table " + TableName);
			}
			if (column == null)
			{
				throw new InvalidOperationException("Column with name " + ColumnNameOld + " does not exist in table " + TableName);
			}
			table.SchemaColumns.Remove(ColumnNameOld);
			column.Name = ColumnNameNew;
			table.SchemaColumns.Add(ColumnNameNew, column);
			if (tw != null)
			{
				GenerateUpgradeScript(schema, tw);
			}
		}
	}
}
