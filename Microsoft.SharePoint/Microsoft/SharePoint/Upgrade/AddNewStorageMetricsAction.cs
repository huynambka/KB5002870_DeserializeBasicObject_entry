using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200313D RID: 12605
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.80.0")]
	internal class AddNewStorageMetricsAction : SPContentDatabaseAction
	{
		// Token: 0x17009C34 RID: 39988
		// (get) Token: 0x0601E55A RID: 124250 RVA: 0x00A79731 File Offset: 0x00A77931
		public override string Description
		{
			get
			{
				return "Add new storage metrics columns.";
			}
		}

		// Token: 0x17009C35 RID: 39989
		// (get) Token: 0x0601E55B RID: 124251 RVA: 0x00A79738 File Offset: 0x00A77938
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddNewStorageMetricsColumns();
			}
		}
	}
}
