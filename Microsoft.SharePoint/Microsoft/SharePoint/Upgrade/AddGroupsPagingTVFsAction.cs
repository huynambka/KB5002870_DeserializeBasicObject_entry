using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200313F RID: 12607
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.83.0")]
	internal class AddGroupsPagingTVFsAction : SPContentDatabaseAction
	{
		// Token: 0x17009C38 RID: 39992
		// (get) Token: 0x0601E560 RID: 124256 RVA: 0x00A7975D File Offset: 0x00A7795D
		public override string Description
		{
			get
			{
				return "Add groups paging TVFs.";
			}
		}

		// Token: 0x17009C39 RID: 39993
		// (get) Token: 0x0601E561 RID: 124257 RVA: 0x00A79764 File Offset: 0x00A77964
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddGroupsPagingTVFs();
			}
		}
	}
}
