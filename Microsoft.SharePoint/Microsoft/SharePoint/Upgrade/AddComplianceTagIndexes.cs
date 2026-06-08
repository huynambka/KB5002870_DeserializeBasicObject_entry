using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003147 RID: 12615
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.91.0")]
	internal class AddComplianceTagIndexes : SPContentDatabaseAction
	{
		// Token: 0x17009C48 RID: 40008
		// (get) Token: 0x0601E578 RID: 124280 RVA: 0x00A7980D File Offset: 0x00A77A0D
		public override string Description
		{
			get
			{
				return "Add Filterd Index of ComplianceTag  columns to AllDocs table.";
			}
		}

		// Token: 0x17009C49 RID: 40009
		// (get) Token: 0x0601E579 RID: 124281 RVA: 0x00A79814 File Offset: 0x00A77A14
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddComplianceTagIndexes();
			}
		}
	}
}
