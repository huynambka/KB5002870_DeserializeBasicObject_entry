using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003133 RID: 12595
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.71.0")]
	internal class AddEventCacheCols2Action : SPContentDatabaseAction
	{
		// Token: 0x17009C20 RID: 39968
		// (get) Token: 0x0601E53C RID: 124220 RVA: 0x00A79654 File Offset: 0x00A77854
		public override string Description
		{
			get
			{
				return "Add Text0 and OriginatorId columns to EventCache table.";
			}
		}

		// Token: 0x17009C21 RID: 39969
		// (get) Token: 0x0601E53D RID: 124221 RVA: 0x00A7965B File Offset: 0x00A7785B
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddEventCacheCols2();
			}
		}
	}
}
