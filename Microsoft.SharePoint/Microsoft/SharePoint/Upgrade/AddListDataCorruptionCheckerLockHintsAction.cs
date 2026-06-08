using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003140 RID: 12608
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.84.0")]
	internal class AddListDataCorruptionCheckerLockHintsAction : SPContentDatabaseAction
	{
		// Token: 0x17009C3A RID: 39994
		// (get) Token: 0x0601E563 RID: 124259 RVA: 0x00A79773 File Offset: 0x00A77973
		public override string Description
		{
			get
			{
				return "Adds/Updates the lock hints needed for list data corruption checker.";
			}
		}

		// Token: 0x17009C3B RID: 39995
		// (get) Token: 0x0601E564 RID: 124260 RVA: 0x00A7977A File Offset: 0x00A7797A
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddListDataCorruptionCheckerLockHints();
			}
		}
	}
}
