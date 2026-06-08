using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class AddColumnsToTableUpgradeAction : ISchemaUpgradeAction
{
	private string TableName { get; set; }

	private Column[] Columns { get; set; }

	public AddColumnsToTableUpgradeAction(string tableName, Column[] columns)
	{
		TableName = tableName;
		Columns = columns;
	}

	private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
	{
		if (Columns == null || Columns.Length == 0)
		{
			throw new ArgumentException("Columns cannot be empty");
		}
		Table table = schema.Tables[TableName];
		tw.WriteLine("\r\nIF NOT EXISTS (SELECT 1 FROM sys.all_columns AS SAC\r\nWHERE \r\n    SAC.object_id = OBJECT_ID(N'[{2}].[{0}]') AND\r\n    SAC.name = '{1}')\r\nBEGIN\r\n    ALTER TABLE [{2}].[{0}] ADD", table.Name, Columns[0].Name, schema.SchemaName);
		bool flag = true;
		Column[] columns = Columns;
		foreach (Column column in columns)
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
		foreach (TVF value in table.TVFs.Values)
		{
			List<string> allNames = value.GetAllNames();
			foreach (string item in allNames)
			{
				tw.WriteLine("\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{1}].[{0}]') AND type = 'IF')\r\n    EXEC sys.sp_refreshsqlmodule '[{1}].[{0}]'\r\n", item, schema.SchemaName);
			}
		}
		tw.WriteLine("\r\nDECLARE @ViewName sysname\r\nDECLARE viewsToRefresh CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT N'[' +\r\n        OBJECT_SCHEMA_NAME(sed.referencing_id) +\r\n        N'].[' +\r\n        OBJECT_NAME(sed.referencing_id) +\r\n        N']'\r\n    FROM sys.sql_expression_dependencies AS sed\r\n    INNER JOIN sys.objects AS o\r\n    ON o.object_id = sed.referencing_id\r\n        AND o.type = 'V'\r\n    WHERE sed.referenced_id = OBJECT_ID('[{0}].[{1}]')\r\n\r\nOPEN viewsToRefresh\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM viewsToRefresh INTO @ViewName\r\n    IF @@FETCH_STATUS <> 0 \r\n        BREAK\r\n    EXEC sys.sp_refreshview @ViewName\r\nEND\r\nCLOSE viewsToRefresh\r\nDEALLOCATE viewsToRefresh\r\n", schema.SchemaName, table.Name);
		tw.WriteLine("END");
	}

	public void UpdateSchema(SqlSchema schema, TextWriter tw)
	{
		Table table = schema.Tables[TableName];
		table.AddColumns(Columns);
		if (tw != null)
		{
			GenerateUpgradeScript(schema, tw);
		}
	}

	public void UpdateSchemaNoDuplicate(SqlSchema schema, TextWriter tw)
	{
		Table table = schema.Tables[TableName];
		table.AddColumnsNoDuplicate(Columns);
		if (tw != null)
		{
			GenerateUpgradeScript(schema, tw);
		}
	}
}
