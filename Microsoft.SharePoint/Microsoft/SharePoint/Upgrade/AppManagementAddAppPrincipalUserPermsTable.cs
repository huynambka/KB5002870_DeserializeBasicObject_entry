using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030D4 RID: 12500
	[TargetSchemaVersion("16.0.2.0")]
	internal class AppManagementAddAppPrincipalUserPermsTable : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B80 RID: 39808
		// (get) Token: 0x0601E428 RID: 123944 RVA: 0x00A7843B File Offset: 0x00A7663B
		public override string Description
		{
			get
			{
				return "Add AppPrincipalUserPerms Table";
			}
		}

		// Token: 0x17009B81 RID: 39809
		// (get) Token: 0x0601E429 RID: 123945 RVA: 0x00A78442 File Offset: 0x00A76642
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPAppManagementSqlSchemaUpgradeActions.AddAppPrincipalUserPermsTable();
			}
		}
	}
}
