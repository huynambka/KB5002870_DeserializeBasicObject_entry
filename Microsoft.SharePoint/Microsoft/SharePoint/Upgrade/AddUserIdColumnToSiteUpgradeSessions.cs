using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200310E RID: 12558
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.29.0")]
	internal class AddUserIdColumnToSiteUpgradeSessions : SPContentDatabaseAction
	{
		// Token: 0x17009BDA RID: 39898
		// (get) Token: 0x0601E4CD RID: 124109 RVA: 0x00A79214 File Offset: 0x00A77414
		public override string Description
		{
			get
			{
				return "Add UserId Column to SiteUpgradeSessions table.";
			}
		}

		// Token: 0x17009BDB RID: 39899
		// (get) Token: 0x0601E4CE RID: 124110 RVA: 0x00A7921B File Offset: 0x00A7741B
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddUserIdColumnToSiteUpgradeSessions();
			}
		}
	}
}
