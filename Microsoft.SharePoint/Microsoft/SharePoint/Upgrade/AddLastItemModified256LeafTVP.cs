using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003128 RID: 12584
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.60.0")]
	internal class AddLastItemModified256LeafTVP : SPContentDatabaseAction
	{
		// Token: 0x17009C0A RID: 39946
		// (get) Token: 0x0601E51B RID: 124187 RVA: 0x00A79562 File Offset: 0x00A77762
		public override string Description
		{
			get
			{
				return "Widen URL columns in tvpLastItemModified.";
			}
		}

		// Token: 0x17009C0B RID: 39947
		// (get) Token: 0x0601E51C RID: 124188 RVA: 0x00A79569 File Offset: 0x00A77769
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddLastItemModified256LeafTVP();
			}
		}
	}
}
