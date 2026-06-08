using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031AF RID: 12719
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.154.0")]
	internal class UpdateActivitiesTVFsForCoalescing : SPContentDatabaseAction
	{
		// Token: 0x17009D17 RID: 40215
		// (get) Token: 0x0601E6B0 RID: 124592 RVA: 0x00A7A119 File Offset: 0x00A78319
		public override string Description
		{
			get
			{
				return "Update Activities TVFs for coalescing.";
			}
		}

		// Token: 0x17009D18 RID: 40216
		// (get) Token: 0x0601E6B1 RID: 124593 RVA: 0x00A7A120 File Offset: 0x00A78320
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.UpdateActivitiesTVFsForCoalescing();
			}
		}
	}
}
