using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031AD RID: 12717
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.152.0")]
	internal class AddScheduledWorkItemsItemGuidUserIdIndexAction : SPContentDatabaseAction
	{
		// Token: 0x17009D13 RID: 40211
		// (get) Token: 0x0601E6AA RID: 124586 RVA: 0x00A7A0EC File Offset: 0x00A782EC
		public override string Description
		{
			get
			{
				return "Add ItemGuidUserIdIndex column to the ScheduledWorkItems table.";
			}
		}

		// Token: 0x17009D14 RID: 40212
		// (get) Token: 0x0601E6AB RID: 124587 RVA: 0x00A7A0F3 File Offset: 0x00A782F3
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddScheduledWorkItemsItemGuidUserIdIndex();
			}
		}
	}
}
