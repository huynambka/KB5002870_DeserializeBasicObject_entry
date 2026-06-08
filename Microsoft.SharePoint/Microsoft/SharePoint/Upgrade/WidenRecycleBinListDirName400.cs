using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200317E RID: 12670
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.34")]
	internal class WidenRecycleBinListDirName400 : SPContentDatabaseAction
	{
		// Token: 0x17009CB5 RID: 40117
		// (get) Token: 0x0601E61D RID: 124445 RVA: 0x00A79CE2 File Offset: 0x00A77EE2
		public override string Description
		{
			get
			{
				return "Widen RecycleBin ListDirName to support 400 characters.";
			}
		}

		// Token: 0x17009CB6 RID: 40118
		// (get) Token: 0x0601E61E RID: 124446 RVA: 0x00A79CE9 File Offset: 0x00A77EE9
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenRecycleBinListDirName400();
			}
		}
	}
}
