using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031A2 RID: 12706
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.142.0")]
	internal class AddUpdateSiteComplianceColumns : SPContentDatabaseAction
	{
		// Token: 0x17009CFD RID: 40189
		// (get) Token: 0x0601E689 RID: 124553 RVA: 0x00A79FFA File Offset: 0x00A781FA
		public override string Description
		{
			get
			{
				return "Add extra SitesComplianceTag columns.";
			}
		}

		// Token: 0x17009CFE RID: 40190
		// (get) Token: 0x0601E68A RID: 124554 RVA: 0x00A7A001 File Offset: 0x00A78201
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddUpdatedComplianceTagColumns();
			}
		}
	}
}
