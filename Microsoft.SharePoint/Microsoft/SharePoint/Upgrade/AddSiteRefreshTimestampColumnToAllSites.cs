using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200314D RID: 12621
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.97.0")]
	internal class AddSiteRefreshTimestampColumnToAllSites : SPContentDatabaseAction
	{
		// Token: 0x17009C54 RID: 40020
		// (get) Token: 0x0601E58A RID: 124298 RVA: 0x00A79891 File Offset: 0x00A77A91
		public override string Description
		{
			get
			{
				return "Add site refresh timestamp column";
			}
		}

		// Token: 0x17009C55 RID: 40021
		// (get) Token: 0x0601E58B RID: 124299 RVA: 0x00A79898 File Offset: 0x00A77A98
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddSiteRefreshTimestampColumnToAllSites();
			}
		}
	}
}
