using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003126 RID: 12582
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.58.0")]
	internal class WidenRecycleBinLeafName256 : SPContentDatabaseAction
	{
		// Token: 0x17009C06 RID: 39942
		// (get) Token: 0x0601E515 RID: 124181 RVA: 0x00A79536 File Offset: 0x00A77736
		public override string Description
		{
			get
			{
				return "Widen RecycleBin LeafName to 256.";
			}
		}

		// Token: 0x17009C07 RID: 39943
		// (get) Token: 0x0601E516 RID: 124182 RVA: 0x00A7953D File Offset: 0x00A7773D
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenRecycleBinLeafName256();
			}
		}
	}
}
