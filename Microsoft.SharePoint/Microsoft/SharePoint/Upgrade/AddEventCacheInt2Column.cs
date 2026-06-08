using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200319D RID: 12701
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.138.0")]
	internal class AddEventCacheInt2Column : SPContentDatabaseAction
	{
		// Token: 0x17009CF3 RID: 40179
		// (get) Token: 0x0601E67A RID: 124538 RVA: 0x00A79F8C File Offset: 0x00A7818C
		public override string Description
		{
			get
			{
				return "Add Int2 column to the EventCache table.";
			}
		}

		// Token: 0x17009CF4 RID: 40180
		// (get) Token: 0x0601E67B RID: 124539 RVA: 0x00A79F93 File Offset: 0x00A78193
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddEventCacheInt2Column();
			}
		}
	}
}
