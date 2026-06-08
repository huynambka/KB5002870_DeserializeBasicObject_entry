using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030F5 RID: 12533
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.3.1")]
	internal class UpdateTVFLockHintsForSiteSubscriptionNotNull : SPContentDatabaseAction
	{
		// Token: 0x17009BA9 RID: 39849
		// (get) Token: 0x0601E482 RID: 124034 RVA: 0x00A78A99 File Offset: 0x00A76C99
		public override string Description
		{
			get
			{
				return "Update TVF LockHints for Sites_SubscriptionIdNotNull.";
			}
		}

		// Token: 0x17009BAA RID: 39850
		// (get) Token: 0x0601E483 RID: 124035 RVA: 0x00A78AA0 File Offset: 0x00A76CA0
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.UpdateTVF_Sites_SubscriptionIdNotNull();
			}
		}
	}
}
