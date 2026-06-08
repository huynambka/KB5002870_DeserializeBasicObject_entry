using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030D5 RID: 12501
	[TargetSchemaVersion("16.0.3.0")]
	internal class AppManagementAddAppPrincipalUserRevocationsTable : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B82 RID: 39810
		// (get) Token: 0x0601E42B RID: 123947 RVA: 0x00A78451 File Offset: 0x00A76651
		public override string Description
		{
			get
			{
				return "Add AppPrincipalUserPerms Table";
			}
		}

		// Token: 0x17009B83 RID: 39811
		// (get) Token: 0x0601E42C RID: 123948 RVA: 0x00A78458 File Offset: 0x00A76658
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPAppManagementSqlSchemaUpgradeActions.AddAppPrincipalUserRevocationsTable();
			}
		}
	}
}
