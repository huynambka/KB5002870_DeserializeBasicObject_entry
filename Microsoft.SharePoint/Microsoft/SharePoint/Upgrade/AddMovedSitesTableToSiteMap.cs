using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032F8 RID: 13048
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.7.0")]
	internal class AddMovedSitesTableToSiteMap : SPSiteMapDatabaseAction
	{
		// Token: 0x17009E97 RID: 40599
		// (get) Token: 0x0601EB11 RID: 125713 RVA: 0x00A8B861 File Offset: 0x00A89A61
		public override string Description
		{
			get
			{
				return "Add MovedSites table, TVFs.";
			}
		}

		// Token: 0x17009E98 RID: 40600
		// (get) Token: 0x0601EB12 RID: 125714 RVA: 0x00A8B868 File Offset: 0x00A89A68
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSiteMapSchemaUpgradeActions.AddMovedSitesTable();
			}
		}
	}
}
