using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CF0 RID: 11504
	internal class UnregisterRBSColumnAction : ISchemaUpgradeAction
	{
		// Token: 0x17009136 RID: 37174
		// (get) Token: 0x0601BD6F RID: 114031 RVA: 0x00976296 File Offset: 0x00974496
		// (set) Token: 0x0601BD70 RID: 114032 RVA: 0x0097629E File Offset: 0x0097449E
		private string Schema { get; set; }

		// Token: 0x17009137 RID: 37175
		// (get) Token: 0x0601BD71 RID: 114033 RVA: 0x009762A7 File Offset: 0x009744A7
		// (set) Token: 0x0601BD72 RID: 114034 RVA: 0x009762AF File Offset: 0x009744AF
		private string Table { get; set; }

		// Token: 0x17009138 RID: 37176
		// (get) Token: 0x0601BD73 RID: 114035 RVA: 0x009762B8 File Offset: 0x009744B8
		// (set) Token: 0x0601BD74 RID: 114036 RVA: 0x009762C0 File Offset: 0x009744C0
		private string Column { get; set; }

		// Token: 0x0601BD75 RID: 114037 RVA: 0x009762C9 File Offset: 0x009744C9
		public UnregisterRBSColumnAction(string schema, string table, string column)
		{
			this.Schema = schema;
			this.Table = table;
			this.Column = column;
		}

		// Token: 0x0601BD76 RID: 114038 RVA: 0x009762E6 File Offset: 0x009744E6
		public void UpdateSchema(SqlSchema schema, TextWriter tw)
		{
			if (tw != null)
			{
				tw.WriteLine(string.Format(UnregisterRBSColumnAction.UnregisterRBSColumnTemplate, this.Schema, this.Table, this.Column));
			}
		}

		// Token: 0x040174EC RID: 95468
		private static string UnregisterRBSColumnTemplate = "\r\nIF OBJECT_ID('mssqlrbs.rbs_blob_stores', 'V') IS NOT NULL\r\nBEGIN\r\n    DECLARE @cmd nvarchar(4000),\r\n        @params nvarchar(4000)\r\n    SELECT @cmd = N'\r\n        IF EXISTS(SELECT 1\r\n            FROM mssqlrbs.rbs_columns AS rc\r\n            INNER JOIN sys.syscolumns AS sc\r\n            ON rc.table_object_id = sc.id AND rc.column_id = sc.colid\r\n            WHERE sc.id = OBJECT_ID(\r\n                    N''['' + @schema + N''].['' + @table + N'']'')\r\n                AND sc.name = @column)\r\n            EXEC mssqlrbs.rbs_sp_unregister_column @schema, @table, @column',\r\n        @params = N'@schema sysname, @table sysname, @column sysname'\r\n\r\n    EXEC sp_executesql @cmd, @params, N'{0}', N'{1}', N'{2}'\r\nEND\r\n";
	}
}
