using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003184 RID: 12676
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.113.0")]
	internal class AddSidMappingTable : SPContentDatabaseAction
	{
		// Token: 0x17009CC1 RID: 40129
		// (get) Token: 0x0601E62F RID: 124463 RVA: 0x00A79D66 File Offset: 0x00A77F66
		public override string Description
		{
			get
			{
				return "Add SidMapping table.";
			}
		}

		// Token: 0x17009CC2 RID: 40130
		// (get) Token: 0x0601E630 RID: 124464 RVA: 0x00A79D6D File Offset: 0x00A77F6D
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddSidMappingTable();
			}
		}
	}
}
