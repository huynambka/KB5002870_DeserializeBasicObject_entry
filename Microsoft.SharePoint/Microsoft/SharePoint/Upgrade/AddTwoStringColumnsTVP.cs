using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003117 RID: 12567
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.42.0")]
	internal class AddTwoStringColumnsTVP : SPContentDatabaseAction
	{
		// Token: 0x17009BE9 RID: 39913
		// (get) Token: 0x0601E4E8 RID: 124136 RVA: 0x00A7935A File Offset: 0x00A7755A
		public override string Description
		{
			get
			{
				return "Add TVP with two string columns.";
			}
		}

		// Token: 0x17009BEA RID: 39914
		// (get) Token: 0x0601E4E9 RID: 124137 RVA: 0x00A79361 File Offset: 0x00A77561
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTwoStringColumnsTVP();
			}
		}
	}
}
