using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200317C RID: 12668
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.32")]
	internal class WidenRecycleBinDirName400 : SPContentDatabaseAction
	{
		// Token: 0x17009CB1 RID: 40113
		// (get) Token: 0x0601E617 RID: 124439 RVA: 0x00A79CB6 File Offset: 0x00A77EB6
		public override string Description
		{
			get
			{
				return "Widen RecycleBin DirName to support 400 characters.";
			}
		}

		// Token: 0x17009CB2 RID: 40114
		// (get) Token: 0x0601E618 RID: 124440 RVA: 0x00A79CBD File Offset: 0x00A77EBD
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenRecycleBinDirName400();
			}
		}
	}
}
