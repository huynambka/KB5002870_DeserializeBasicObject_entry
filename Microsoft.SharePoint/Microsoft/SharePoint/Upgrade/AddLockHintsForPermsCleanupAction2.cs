using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003188 RID: 12680
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.117.0")]
	internal class AddLockHintsForPermsCleanupAction2 : SPContentDatabaseAction
	{
		// Token: 0x17009CC9 RID: 40137
		// (get) Token: 0x0601E63B RID: 124475 RVA: 0x00A79DBE File Offset: 0x00A77FBE
		public override string Description
		{
			get
			{
				return "Add more lock hints for limited perms cleanup.";
			}
		}

		// Token: 0x17009CCA RID: 40138
		// (get) Token: 0x0601E63C RID: 124476 RVA: 0x00A79DC5 File Offset: 0x00A77FC5
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddLockHintsForPermsCleanup2();
			}
		}
	}
}
