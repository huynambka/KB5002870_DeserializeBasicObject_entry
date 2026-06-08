using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003191 RID: 12689
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.124.0")]
	internal class AddComplianceAttributeColumnToAllSites : SPContentDatabaseAction
	{
		// Token: 0x17009CDB RID: 40155
		// (get) Token: 0x0601E656 RID: 124502 RVA: 0x00A79E84 File Offset: 0x00A78084
		public override string Description
		{
			get
			{
				return "Add ComplianceAttribute column to AllSites table.";
			}
		}

		// Token: 0x17009CDC RID: 40156
		// (get) Token: 0x0601E657 RID: 124503 RVA: 0x00A79E8B File Offset: 0x00A7808B
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddComplianceAttributeColumnToAllSites();
			}
		}
	}
}
