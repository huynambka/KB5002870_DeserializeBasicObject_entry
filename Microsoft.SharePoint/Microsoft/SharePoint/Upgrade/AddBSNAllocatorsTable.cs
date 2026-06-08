using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003193 RID: 12691
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.126.0")]
	internal class AddBSNAllocatorsTable : SPContentDatabaseAction
	{
		// Token: 0x17009CDF RID: 40159
		// (get) Token: 0x0601E65C RID: 124508 RVA: 0x00A79EB0 File Offset: 0x00A780B0
		public override string Description
		{
			get
			{
				return "Add BSNAllocators table.";
			}
		}

		// Token: 0x17009CE0 RID: 40160
		// (get) Token: 0x0601E65D RID: 124509 RVA: 0x00A79EB7 File Offset: 0x00A780B7
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddBSNAllocatorsTable();
			}
		}
	}
}
