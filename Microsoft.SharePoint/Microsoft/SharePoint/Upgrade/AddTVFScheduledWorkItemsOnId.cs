using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200314E RID: 12622
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.98.0")]
	internal class AddTVFScheduledWorkItemsOnId : SPContentDatabaseAction
	{
		// Token: 0x17009C56 RID: 40022
		// (get) Token: 0x0601E58D RID: 124301 RVA: 0x00A798A7 File Offset: 0x00A77AA7
		public override string Description
		{
			get
			{
				return "Add AddTVFScheduledWorkItemsOnId to ScheduledWorkItems table.";
			}
		}

		// Token: 0x17009C57 RID: 40023
		// (get) Token: 0x0601E58E RID: 124302 RVA: 0x00A798AE File Offset: 0x00A77AAE
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVFScheduledWorkItemsOnId();
			}
		}
	}
}
