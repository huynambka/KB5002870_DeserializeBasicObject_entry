using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030D6 RID: 12502
	[TargetSchemaVersion("16.0.4.0")]
	internal class AppManagementAddApprovedAppsTable : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B84 RID: 39812
		// (get) Token: 0x0601E42E RID: 123950 RVA: 0x00A78467 File Offset: 0x00A76667
		public override string Description
		{
			get
			{
				return "Add ApprovedApps Table";
			}
		}

		// Token: 0x17009B85 RID: 39813
		// (get) Token: 0x0601E42F RID: 123951 RVA: 0x00A7846E File Offset: 0x00A7666E
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPAppManagementSqlSchemaUpgradeActions.AddApprovedAppsTable();
			}
		}
	}
}
