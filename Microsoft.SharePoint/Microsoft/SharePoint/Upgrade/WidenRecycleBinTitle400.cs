using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200317F RID: 12671
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.35")]
	internal class WidenRecycleBinTitle400 : SPContentDatabaseAction
	{
		// Token: 0x17009CB7 RID: 40119
		// (get) Token: 0x0601E620 RID: 124448 RVA: 0x00A79CF8 File Offset: 0x00A77EF8
		public override string Description
		{
			get
			{
				return "Widen RecycleBin Title to support 400 characters.";
			}
		}

		// Token: 0x17009CB8 RID: 40120
		// (get) Token: 0x0601E621 RID: 124449 RVA: 0x00A79CFF File Offset: 0x00A77EFF
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenRecycleBinTitle400();
			}
		}
	}
}
