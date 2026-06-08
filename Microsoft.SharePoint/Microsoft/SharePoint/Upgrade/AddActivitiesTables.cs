using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003159 RID: 12633
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.109.0")]
	internal class AddActivitiesTables : SPContentDatabaseAction
	{
		// Token: 0x17009C6B RID: 40043
		// (get) Token: 0x0601E5AE RID: 124334 RVA: 0x00A799B4 File Offset: 0x00A77BB4
		public override string Description
		{
			get
			{
				return "Adds Activities table and supporting tables.";
			}
		}

		// Token: 0x17009C6C RID: 40044
		// (get) Token: 0x0601E5AF RID: 124335 RVA: 0x00A799BB File Offset: 0x00A77BBB
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddActivitiesTables();
			}
		}
	}
}
