using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030E6 RID: 12518
	[TargetSchemaVersion("16.0.2.0")]
	internal class AddAppSiteContextsTable : SPAppManagementExtensionUpgradeAction
	{
		// Token: 0x17009B94 RID: 39828
		// (get) Token: 0x0601E45B RID: 123995 RVA: 0x00A78898 File Offset: 0x00A76A98
		public override string Description
		{
			get
			{
				return "Add AppSiteContexts Table";
			}
		}

		// Token: 0x17009B95 RID: 39829
		// (get) Token: 0x0601E45C RID: 123996 RVA: 0x00A7889F File Offset: 0x00A76A9F
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPAppManagementSqlSchemaUpgradeActions.AddAppSiteContextsTable();
			}
		}
	}
}
