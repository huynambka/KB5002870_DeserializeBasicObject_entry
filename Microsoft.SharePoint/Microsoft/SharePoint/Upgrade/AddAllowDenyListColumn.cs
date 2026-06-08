using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200314F RID: 12623
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.99.0")]
	internal class AddAllowDenyListColumn : SPContentDatabaseAction
	{
		// Token: 0x17009C58 RID: 40024
		// (get) Token: 0x0601E590 RID: 124304 RVA: 0x00A798BD File Offset: 0x00A77ABD
		public override string Description
		{
			get
			{
				return "Add AllowDenyList column to AllSites table.";
			}
		}

		// Token: 0x17009C59 RID: 40025
		// (get) Token: 0x0601E591 RID: 124305 RVA: 0x00A798C4 File Offset: 0x00A77AC4
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddAllSitesAllowDenyListColumn();
			}
		}
	}
}
