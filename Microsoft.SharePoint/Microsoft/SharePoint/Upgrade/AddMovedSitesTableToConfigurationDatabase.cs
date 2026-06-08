using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030ED RID: 12525
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.9.0")]
	internal class AddMovedSitesTableToConfigurationDatabase : SPConfigurationDatabaseAction
	{
		// Token: 0x17009B9E RID: 39838
		// (get) Token: 0x0601E46C RID: 124012 RVA: 0x00A78916 File Offset: 0x00A76B16
		public override string Description
		{
			get
			{
				return "Add MovedSites table, TVFs.";
			}
		}

		// Token: 0x17009B9F RID: 39839
		// (get) Token: 0x0601E46D RID: 124013 RVA: 0x00A7891D File Offset: 0x00A76B1D
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPConfigDBSqlSchemaUpgradeActions.AddMovedSitesTable();
			}
		}
	}
}
