using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003157 RID: 12631
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.107.0")]
	internal class AddEventCacheModifiedByIdColumn : SPContentDatabaseAction
	{
		// Token: 0x17009C67 RID: 40039
		// (get) Token: 0x0601E5A8 RID: 124328 RVA: 0x00A79988 File Offset: 0x00A77B88
		public override string Description
		{
			get
			{
				return "Add ModifiedById column to the EventCache table.";
			}
		}

		// Token: 0x17009C68 RID: 40040
		// (get) Token: 0x0601E5A9 RID: 124329 RVA: 0x00A7998F File Offset: 0x00A77B8F
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddEventCacheModifiedByIdColumn();
			}
		}
	}
}
