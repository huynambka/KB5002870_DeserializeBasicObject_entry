using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003195 RID: 12693
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.128.0")]
	internal class AddUrlColumnToActivities : SPContentDatabaseAction
	{
		// Token: 0x17009CE3 RID: 40163
		// (get) Token: 0x0601E662 RID: 124514 RVA: 0x00A79EDC File Offset: 0x00A780DC
		public override string Description
		{
			get
			{
				return "Add Url Column To Activities.";
			}
		}

		// Token: 0x17009CE4 RID: 40164
		// (get) Token: 0x0601E663 RID: 124515 RVA: 0x00A79EE3 File Offset: 0x00A780E3
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddUrlColumnToActivities();
			}
		}
	}
}
