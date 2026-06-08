using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003148 RID: 12616
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.92.0")]
	internal class AddComplianceTagForRemoveTVF : SPContentDatabaseAction
	{
		// Token: 0x17009C4A RID: 40010
		// (get) Token: 0x0601E57B RID: 124283 RVA: 0x00A79823 File Offset: 0x00A77A23
		public override string Description
		{
			get
			{
				return "Add ComplianceTag TVF  to AllDocs table.";
			}
		}

		// Token: 0x17009C4B RID: 40011
		// (get) Token: 0x0601E57C RID: 124284 RVA: 0x00A7982A File Offset: 0x00A77A2A
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddComplianceTagForRemoveTVF();
			}
		}
	}
}
