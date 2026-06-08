using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003100 RID: 12544
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.15.0")]
	internal class AddPriorityColumnToSiteUpgradeSessions : SPContentDatabaseAction
	{
		// Token: 0x17009BBF RID: 39871
		// (get) Token: 0x0601E4A3 RID: 124067 RVA: 0x00A78B8B File Offset: 0x00A76D8B
		public override string Description
		{
			get
			{
				return "Add Priority Column to SiteUpgradeSessions table.";
			}
		}

		// Token: 0x17009BC0 RID: 39872
		// (get) Token: 0x0601E4A4 RID: 124068 RVA: 0x00A78B92 File Offset: 0x00A76D92
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddPriorityColumnToSiteUpgradeSessions();
			}
		}
	}
}
