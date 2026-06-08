using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003149 RID: 12617
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.93.0")]
	internal class AddSiteComplianceTagTable : SPContentDatabaseAction
	{
		// Token: 0x17009C4C RID: 40012
		// (get) Token: 0x0601E57E RID: 124286 RVA: 0x00A79839 File Offset: 0x00A77A39
		public override string Description
		{
			get
			{
				return "Add SitesComplianceTag table.";
			}
		}

		// Token: 0x17009C4D RID: 40013
		// (get) Token: 0x0601E57F RID: 124287 RVA: 0x00A79840 File Offset: 0x00A77A40
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddSiteComplianceTagTable();
			}
		}
	}
}
