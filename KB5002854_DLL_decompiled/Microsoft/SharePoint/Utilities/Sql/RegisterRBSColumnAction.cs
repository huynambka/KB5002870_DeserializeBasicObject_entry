using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class RegisterRBSColumnAction : ISchemaUpgradeAction
{
	private static string RegisterRBSColumnTemplate = "\r\nif (select value from DatabaseInformation where name = 'RbsEnabled') = 1\r\nBEGIN\r\n    DECLARE @cmd nvarchar(4000),\r\n        @params nvarchar(4000)\r\n    SELECT @cmd = N'\r\n        IF NOT EXISTS(SELECT 1\r\n            FROM mssqlrbs.rbs_columns AS rc\r\n            INNER JOIN sys.syscolumns AS sc\r\n            ON rc.table_object_id = sc.id AND rc.column_id = sc.colid\r\n            WHERE sc.id = OBJECT_ID(\r\n                    N''['' + @schema + ''].['' + @table + N'']'')\r\n                AND sc.name = @column)\r\n            EXEC mssqlrbs.rbs_sp_register_column @schema, @table, @column',\r\n        @params = N'@schema sysname, @table sysname, @column sysname'\r\n\r\n    EXEC sp_executesql @cmd, @params, N'{0}', N'{1}', N'{2}'\r\nEND\r\n";

	private string Schema { get; set; }

	private string Table { get; set; }

	private string Column { get; set; }

	public RegisterRBSColumnAction(string schema, string table, string column)
	{
		Schema = schema;
		Table = table;
		Column = column;
	}

	public void UpdateSchema(SqlSchema schema, TextWriter tw)
	{
		tw?.WriteLine(string.Format(RegisterRBSColumnTemplate, Schema, Table, Column));
	}
}
