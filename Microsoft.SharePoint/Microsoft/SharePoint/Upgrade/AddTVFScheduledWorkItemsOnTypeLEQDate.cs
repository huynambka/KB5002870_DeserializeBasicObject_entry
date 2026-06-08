using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200311A RID: 12570
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.43.0")]
	internal class AddTVFScheduledWorkItemsOnTypeLEQDate : SPContentDatabaseAction
	{
		// Token: 0x17009BEE RID: 39918
		// (get) Token: 0x0601E4F1 RID: 124145 RVA: 0x00A7942E File Offset: 0x00A7762E
		public override string Description
		{
			get
			{
				return "Add TVF_ScheduledWorkItems_OnTypeLEQDate";
			}
		}

		// Token: 0x17009BEF RID: 39919
		// (get) Token: 0x0601E4F2 RID: 124146 RVA: 0x00A79435 File Offset: 0x00A77635
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVFScheduledWorkItemsOnTypeLEQDate();
			}
		}
	}
}
