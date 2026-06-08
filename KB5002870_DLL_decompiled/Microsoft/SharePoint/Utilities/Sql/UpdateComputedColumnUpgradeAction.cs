using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class UpdateComputedColumnUpgradeAction : ISchemaUpgradeAction
{
	private string TableName { get; set; }

	private string ColumnName { get; set; }

	private string ColumnDefinition { get; set; }

	public UpdateComputedColumnUpgradeAction(string tblName, string colName, string colDef)
	{
		TableName = tblName;
		ColumnName = colName;
		ColumnDefinition = colDef;
	}

	private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
	{
		Table table = schema.Tables[TableName];
		ComputedColumn computedColumn = (ComputedColumn)table.SchemaColumns[ColumnName];
		tw.WriteLine("\r\n                ALTER TABLE [{0}].[{1}] DROP COLUMN [{2}]\r\n                ALTER TABLE [{0}].[{1}] ADD {3}", schema.SchemaName, TableName, ColumnName, computedColumn.ToString());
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
		ComputedColumn computedColumn = (ComputedColumn)schema.Tables[TableName].SchemaColumns[ColumnName];
		computedColumn.Formula = ColumnDefinition;
		if (tw != null)
		{
			GenerateUpgradeScript(schema, tw);
		}
	}
}
