using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200319C RID: 12700
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.136.0")]
	internal class AddDeadAbsBlobsTable : SPContentDatabaseAction
	{
		// Token: 0x17009CF1 RID: 40177
		// (get) Token: 0x0601E677 RID: 124535 RVA: 0x00A79F76 File Offset: 0x00A78176
		public override string Description
		{
			get
			{
				return "Add DeadAbsBlobs table.";
			}
		}

		// Token: 0x17009CF2 RID: 40178
		// (get) Token: 0x0601E678 RID: 124536 RVA: 0x00A79F7D File Offset: 0x00A7817D
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDeadAbsBlobsTable();
			}
		}
	}
}
