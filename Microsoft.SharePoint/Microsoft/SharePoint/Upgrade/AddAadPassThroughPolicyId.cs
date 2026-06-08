using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003132 RID: 12594
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.70.0")]
	internal class AddAadPassThroughPolicyId : SPContentDatabaseAction
	{
		// Token: 0x17009C1E RID: 39966
		// (get) Token: 0x0601E539 RID: 124217 RVA: 0x00A7963E File Offset: 0x00A7783E
		public override string Description
		{
			get
			{
				return "Add AadPassThroughPolicyId column to AllSites table.";
			}
		}

		// Token: 0x17009C1F RID: 39967
		// (get) Token: 0x0601E53A RID: 124218 RVA: 0x00A79645 File Offset: 0x00A77845
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddAllSitesAadPassThroughPolicyIdColumn();
			}
		}
	}
}
