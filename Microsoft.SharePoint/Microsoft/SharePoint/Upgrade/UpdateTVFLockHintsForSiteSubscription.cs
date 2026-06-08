using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030F4 RID: 12532
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.3.0")]
	internal class UpdateTVFLockHintsForSiteSubscription : SPContentDatabaseAction
	{
		// Token: 0x17009BA7 RID: 39847
		// (get) Token: 0x0601E47F RID: 124031 RVA: 0x00A78A83 File Offset: 0x00A76C83
		public override string Description
		{
			get
			{
				return "Update TVF LockHints for Sites_SubscriptionId.";
			}
		}

		// Token: 0x17009BA8 RID: 39848
		// (get) Token: 0x0601E480 RID: 124032 RVA: 0x00A78A8A File Offset: 0x00A76C8A
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.UpdateTVF_Sites_SubscriptionId();
			}
		}
	}
}
