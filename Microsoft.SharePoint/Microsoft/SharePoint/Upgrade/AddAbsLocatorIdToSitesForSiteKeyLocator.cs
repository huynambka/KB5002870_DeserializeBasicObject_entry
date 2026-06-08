using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031A1 RID: 12705
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.141.0")]
	internal class AddAbsLocatorIdToSitesForSiteKeyLocator : SPContentDatabaseAction
	{
		// Token: 0x17009CFB RID: 40187
		// (get) Token: 0x0601E686 RID: 124550 RVA: 0x00A79FE4 File Offset: 0x00A781E4
		public override string Description
		{
			get
			{
				return "Add AbsLocatorId to AllSites table.";
			}
		}

		// Token: 0x17009CFC RID: 40188
		// (get) Token: 0x0601E687 RID: 124551 RVA: 0x00A79FEB File Offset: 0x00A781EB
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddAbsLocatorIdToSitesForSiteKeyLocator();
			}
		}
	}
}
