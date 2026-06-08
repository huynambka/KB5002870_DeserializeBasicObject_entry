using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003134 RID: 12596
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.72.0")]
	internal class AddEventCacheExColsAction : SPContentDatabaseAction
	{
		// Token: 0x17009C22 RID: 39970
		// (get) Token: 0x0601E53F RID: 124223 RVA: 0x00A7966A File Offset: 0x00A7786A
		public override string Description
		{
			get
			{
				return "Add Text0 column to EventCacheEx table.";
			}
		}

		// Token: 0x17009C23 RID: 39971
		// (get) Token: 0x0601E540 RID: 124224 RVA: 0x00A79671 File Offset: 0x00A77871
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddEventCacheExCols();
			}
		}
	}
}
