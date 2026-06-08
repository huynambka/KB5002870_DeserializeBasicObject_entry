using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200318C RID: 12684
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.121.0")]
	internal class AddNavigationIdColumnToActivities : SPContentDatabaseAction
	{
		// Token: 0x17009CD1 RID: 40145
		// (get) Token: 0x0601E647 RID: 124487 RVA: 0x00A79E16 File Offset: 0x00A78016
		public override string Description
		{
			get
			{
				return "Add NavigationId to Activity table";
			}
		}

		// Token: 0x17009CD2 RID: 40146
		// (get) Token: 0x0601E648 RID: 124488 RVA: 0x00A79E1D File Offset: 0x00A7801D
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddNavigationIdColumn();
			}
		}
	}
}
