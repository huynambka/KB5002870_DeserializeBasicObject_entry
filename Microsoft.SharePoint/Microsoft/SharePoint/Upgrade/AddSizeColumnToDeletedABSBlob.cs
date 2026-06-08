using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200311C RID: 12572
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.46.0")]
	internal class AddSizeColumnToDeletedABSBlob : SPContentDatabaseAction
	{
		// Token: 0x17009BF2 RID: 39922
		// (get) Token: 0x0601E4F7 RID: 124151 RVA: 0x00A7945A File Offset: 0x00A7765A
		public override string Description
		{
			get
			{
				return "Add AddSizeColumnToDeletedABSBlob";
			}
		}

		// Token: 0x17009BF3 RID: 39923
		// (get) Token: 0x0601E4F8 RID: 124152 RVA: 0x00A79461 File Offset: 0x00A77661
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddSizeColumnToDeletedABSBlob();
			}
		}
	}
}
