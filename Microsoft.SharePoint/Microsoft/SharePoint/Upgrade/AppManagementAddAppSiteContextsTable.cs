using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030D7 RID: 12503
	[TargetSchemaVersion("16.0.5.0")]
	internal class AppManagementAddAppSiteContextsTable : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B86 RID: 39814
		// (get) Token: 0x0601E431 RID: 123953 RVA: 0x00A7847D File Offset: 0x00A7667D
		public override string Description
		{
			get
			{
				return "Add AppSiteContexts Table";
			}
		}

		// Token: 0x17009B87 RID: 39815
		// (get) Token: 0x0601E432 RID: 123954 RVA: 0x00A78484 File Offset: 0x00A76684
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPAppManagementSqlSchemaUpgradeActions.AddAppSiteContextsTable();
			}
		}
	}
}
