using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003156 RID: 12630
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.106.0")]
	internal class CreateTvpForPreBlobDrain : SPContentDatabaseAction
	{
		// Token: 0x17009C65 RID: 40037
		// (get) Token: 0x0601E5A5 RID: 124325 RVA: 0x00A79972 File Offset: 0x00A77B72
		public override string Description
		{
			get
			{
				return "Add TVP for Pre blob drain feature";
			}
		}

		// Token: 0x17009C66 RID: 40038
		// (get) Token: 0x0601E5A6 RID: 124326 RVA: 0x00A79979 File Offset: 0x00A77B79
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.CreateTvpForPreBlobDrain();
			}
		}
	}
}
