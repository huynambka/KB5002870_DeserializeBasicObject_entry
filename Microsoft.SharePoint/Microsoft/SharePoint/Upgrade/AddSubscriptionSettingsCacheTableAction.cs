using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003144 RID: 12612
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.88.0")]
	internal class AddSubscriptionSettingsCacheTableAction : SPContentDatabaseAction
	{
		// Token: 0x17009C42 RID: 40002
		// (get) Token: 0x0601E56F RID: 124271 RVA: 0x00A797CB File Offset: 0x00A779CB
		public override string Description
		{
			get
			{
				return "Add SubscriptionSettingsCache table.";
			}
		}

		// Token: 0x17009C43 RID: 40003
		// (get) Token: 0x0601E570 RID: 124272 RVA: 0x00A797D2 File Offset: 0x00A779D2
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddSubscriptionSettingsCacheTable();
			}
		}
	}
}
