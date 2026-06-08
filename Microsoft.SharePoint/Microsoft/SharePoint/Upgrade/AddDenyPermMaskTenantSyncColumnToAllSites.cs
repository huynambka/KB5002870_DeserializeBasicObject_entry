using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030F3 RID: 12531
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.2.0")]
	internal class AddDenyPermMaskTenantSyncColumnToAllSites : SPContentDatabaseAction
	{
		// Token: 0x17009BA5 RID: 39845
		// (get) Token: 0x0601E47C RID: 124028 RVA: 0x00A78A6D File Offset: 0x00A76C6D
		public override string Description
		{
			get
			{
				return "Add DenyPermMaskTenantSync Column To AllSites.";
			}
		}

		// Token: 0x17009BA6 RID: 39846
		// (get) Token: 0x0601E47D RID: 124029 RVA: 0x00A78A74 File Offset: 0x00A76C74
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDenyPermMaskTenantSyncColumnToAllSites();
			}
		}
	}
}
