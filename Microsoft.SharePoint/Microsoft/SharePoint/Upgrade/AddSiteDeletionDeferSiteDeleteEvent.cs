using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003136 RID: 12598
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.73.0")]
	internal class AddSiteDeletionDeferSiteDeleteEvent : SPContentDatabaseAction
	{
		// Token: 0x17009C26 RID: 39974
		// (get) Token: 0x0601E545 RID: 124229 RVA: 0x00A79696 File Offset: 0x00A77896
		public override string Description
		{
			get
			{
				return "Add DeferSiteDeleteEvent column to SiteDeletion table.";
			}
		}

		// Token: 0x17009C27 RID: 39975
		// (get) Token: 0x0601E546 RID: 124230 RVA: 0x00A7969D File Offset: 0x00A7789D
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddSiteDeletionDeferSiteDeleteEventCol();
			}
		}
	}
}
