using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003186 RID: 12678
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.114.0")]
	internal class AddLockHintsForPermsCleanupAction : SPContentDatabaseAction
	{
		// Token: 0x17009CC5 RID: 40133
		// (get) Token: 0x0601E635 RID: 124469 RVA: 0x00A79D92 File Offset: 0x00A77F92
		public override string Description
		{
			get
			{
				return "Add lock hints for limited perms cleanup.";
			}
		}

		// Token: 0x17009CC6 RID: 40134
		// (get) Token: 0x0601E636 RID: 124470 RVA: 0x00A79D99 File Offset: 0x00A77F99
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddLockHintsForPermsCleanup();
			}
		}
	}
}
