using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200313B RID: 12603
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.78.0")]
	internal class AddRecycleBinThirdStageTVFsAction : SPContentDatabaseAction
	{
		// Token: 0x17009C30 RID: 39984
		// (get) Token: 0x0601E554 RID: 124244 RVA: 0x00A79704 File Offset: 0x00A77904
		public override string Description
		{
			get
			{
				return "Adds/Updates the RecycleBin TVFs with Stage 3 information.";
			}
		}

		// Token: 0x17009C31 RID: 39985
		// (get) Token: 0x0601E555 RID: 124245 RVA: 0x00A7970B File Offset: 0x00A7790B
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.UpdateRecycleBin3TVFs();
			}
		}
	}
}
