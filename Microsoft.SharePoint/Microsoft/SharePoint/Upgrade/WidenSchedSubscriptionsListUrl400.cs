using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003180 RID: 12672
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.36")]
	internal class WidenSchedSubscriptionsListUrl400 : SPContentDatabaseAction
	{
		// Token: 0x17009CB9 RID: 40121
		// (get) Token: 0x0601E623 RID: 124451 RVA: 0x00A79D0E File Offset: 0x00A77F0E
		public override string Description
		{
			get
			{
				return "Widen SchedSubscriptions ListUrl to support 400 characters.";
			}
		}

		// Token: 0x17009CBA RID: 40122
		// (get) Token: 0x0601E624 RID: 124452 RVA: 0x00A79D15 File Offset: 0x00A77F15
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenSchedSubscriptionsListUrl400();
			}
		}
	}
}
