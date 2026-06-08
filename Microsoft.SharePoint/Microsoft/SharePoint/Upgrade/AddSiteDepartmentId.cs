using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003199 RID: 12697
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.133.0")]
	internal class AddSiteDepartmentId : SPContentDatabaseAction
	{
		// Token: 0x17009CEB RID: 40171
		// (get) Token: 0x0601E66E RID: 124526 RVA: 0x00A79F34 File Offset: 0x00A78134
		public override string Description
		{
			get
			{
				return "Adds DepartmentId column to AllSites table.";
			}
		}

		// Token: 0x17009CEC RID: 40172
		// (get) Token: 0x0601E66F RID: 124527 RVA: 0x00A79F3B File Offset: 0x00A7813B
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddSiteDepartmentId();
			}
		}
	}
}
