using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CF1 RID: 11505
	internal class RegisterRBSColumnAction : ISchemaUpgradeAction
	{
		// Token: 0x17009139 RID: 37177
		// (get) Token: 0x0601BD78 RID: 114040 RVA: 0x00976319 File Offset: 0x00974519
		// (set) Token: 0x0601BD79 RID: 114041 RVA: 0x00976321 File Offset: 0x00974521
		private string Schema { get; set; }

		// Token: 0x1700913A RID: 37178
		// (get) Token: 0x0601BD7A RID: 114042 RVA: 0x0097632A File Offset: 0x0097452A
		// (set) Token: 0x0601BD7B RID: 114043 RVA: 0x00976332 File Offset: 0x00974532
		private string Table { get; set; }

		// Token: 0x1700913B RID: 37179
		// (get) Token: 0x0601BD7C RID: 114044 RVA: 0x0097633B File Offset: 0x0097453B
		// (set) Token: 0x0601BD7D RID: 114045 RVA: 0x00976343 File Offset: 0x00974543
		private string Column { get; set; }

		// Token: 0x0601BD7E RID: 114046 RVA: 0x0097634C File Offset: 0x0097454C
		public RegisterRBSColumnAction(string schema, string table, string column)
		{
			this.Schema = schema;
			this.Table = table;
			this.Column = column;
		}

		// Token: 0x0601BD7F RID: 114047 RVA: 0x00976369 File Offset: 0x00974569
		public void UpdateSchema(SqlSchema schema, TextWriter tw)
		{
			if (tw != null)
			{
				tw.WriteLine(string.Format(RegisterRBSColumnAction.RegisterRBSColumnTemplate, this.Schema, this.Table, this.Column));
			}
		}

		// Token: 0x040174F0 RID: 95472
		private static string RegisterRBSColumnTemplate = "\r\nif (select value from DatabaseInformation where name = 'RbsEnabled') = 1\r\nBEGIN\r\n    DECLARE @cmd nvarchar(4000),\r\n        @params nvarchar(4000)\r\n    SELECT @cmd = N'\r\n        IF NOT EXISTS(SELECT 1\r\n            FROM mssqlrbs.rbs_columns AS rc\r\n            INNER JOIN sys.syscolumns AS sc\r\n            ON rc.table_object_id = sc.id AND rc.column_id = sc.colid\r\n            WHERE sc.id = OBJECT_ID(\r\n                    N''['' + @schema + ''].['' + @table + N'']'')\r\n                AND sc.name = @column)\r\n            EXEC mssqlrbs.rbs_sp_register_column @schema, @table, @column',\r\n        @params = N'@schema sysname, @table sysname, @column sysname'\r\n\r\n    EXEC sp_executesql @cmd, @params, N'{0}', N'{1}', N'{2}'\r\nEND\r\n";
	}
}
