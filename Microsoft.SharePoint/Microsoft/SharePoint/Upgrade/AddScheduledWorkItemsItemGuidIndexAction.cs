using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031AA RID: 12714
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.149.0")]
	internal class AddScheduledWorkItemsItemGuidIndexAction : SPContentDatabaseAction
	{
		// Token: 0x17009D0D RID: 40205
		// (get) Token: 0x0601E6A1 RID: 124577 RVA: 0x00A7A0AA File Offset: 0x00A782AA
		public override string Description
		{
			get
			{
				return "Add ItemGuidIndex column to the ScheduledWorkItems table.";
			}
		}

		// Token: 0x17009D0E RID: 40206
		// (get) Token: 0x0601E6A2 RID: 124578 RVA: 0x00A7A0B1 File Offset: 0x00A782B1
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddScheduledWorkItemsItemGuidIndex();
			}
		}
	}
}
