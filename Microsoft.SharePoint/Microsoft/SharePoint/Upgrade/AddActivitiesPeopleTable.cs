using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200318F RID: 12687
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.131.0")]
	internal class AddActivitiesPeopleTable : SPContentDatabaseAction
	{
		// Token: 0x17009CD7 RID: 40151
		// (get) Token: 0x0601E650 RID: 124496 RVA: 0x00A79E58 File Offset: 0x00A78058
		public override string Description
		{
			get
			{
				return "Adds ActivitiesPeople table.";
			}
		}

		// Token: 0x17009CD8 RID: 40152
		// (get) Token: 0x0601E651 RID: 124497 RVA: 0x00A79E5F File Offset: 0x00A7805F
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddActivitiesPeopleTable();
			}
		}
	}
}
