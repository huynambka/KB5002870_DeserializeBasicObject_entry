using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003146 RID: 12614
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.90.0")]
	internal class AddComplianceTagColumns : SPContentDatabaseAction
	{
		// Token: 0x17009C46 RID: 40006
		// (get) Token: 0x0601E575 RID: 124277 RVA: 0x00A797F7 File Offset: 0x00A779F7
		public override string Description
		{
			get
			{
				return "Add ComplianceTag and ComplianceFlags columns to AllDocs table.";
			}
		}

		// Token: 0x17009C47 RID: 40007
		// (get) Token: 0x0601E576 RID: 124278 RVA: 0x00A797FE File Offset: 0x00A779FE
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddComplianceTagColumns();
			}
		}
	}
}
