using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CED RID: 11501
	internal class AddTableUpgradeAction : ISchemaUpgradeAction
	{
		// Token: 0x17009131 RID: 37169
		// (get) Token: 0x0601BD5B RID: 114011 RVA: 0x00975F40 File Offset: 0x00974140
		// (set) Token: 0x0601BD5C RID: 114012 RVA: 0x00975F48 File Offset: 0x00974148
		private Table Table { get; set; }

		// Token: 0x0601BD5D RID: 114013 RVA: 0x00975F51 File Offset: 0x00974151
		public AddTableUpgradeAction(Table table)
		{
			this.Table = table;
		}

		// Token: 0x0601BD5E RID: 114014 RVA: 0x00975F60 File Offset: 0x00974160
		private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
		{
			SPDataAccessPermissionManager spdataAccessPermissionManager = new SPDataAccessPermissionManager(schema.SchemaName);
			schema.GenerateNewTable(this.Table, tw, spdataAccessPermissionManager, true);
		}

		// Token: 0x0601BD5F RID: 114015 RVA: 0x00975F88 File Offset: 0x00974188
		public void UpdateSchema(SqlSchema schema, TextWriter tw)
		{
			schema.Tables.Add(this.Table.Name, this.Table);
			if (tw != null)
			{
				this.GenerateUpgradeScript(schema, tw);
			}
		}
	}
}
