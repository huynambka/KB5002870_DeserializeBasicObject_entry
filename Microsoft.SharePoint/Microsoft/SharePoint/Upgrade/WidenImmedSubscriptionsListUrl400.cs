using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003179 RID: 12665
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.29")]
	internal class WidenImmedSubscriptionsListUrl400 : SPContentDatabaseAction
	{
		// Token: 0x17009CAB RID: 40107
		// (get) Token: 0x0601E60E RID: 124430 RVA: 0x00A79C74 File Offset: 0x00A77E74
		public override string Description
		{
			get
			{
				return "Widen ImmedSubscriptions ListUrl to support 400 characters.";
			}
		}

		// Token: 0x17009CAC RID: 40108
		// (get) Token: 0x0601E60F RID: 124431 RVA: 0x00A79C7B File Offset: 0x00A77E7B
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenImmedSubscriptionsListUrl400();
			}
		}
	}
}
