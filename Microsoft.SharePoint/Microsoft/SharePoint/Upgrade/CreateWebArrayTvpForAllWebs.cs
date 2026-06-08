using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200315B RID: 12635
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.111.0")]
	internal class CreateWebArrayTvpForAllWebs : SPContentDatabaseAction
	{
		// Token: 0x17009C6F RID: 40047
		// (get) Token: 0x0601E5B4 RID: 124340 RVA: 0x00A799E0 File Offset: 0x00A77BE0
		public override string Description
		{
			get
			{
				return "Add array of WebIds / SiteIds to AllWebs that can be used in stored procs.";
			}
		}

		// Token: 0x17009C70 RID: 40048
		// (get) Token: 0x0601E5B5 RID: 124341 RVA: 0x00A799E7 File Offset: 0x00A77BE7
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.CreateWebArrayTvpForAllWebs();
			}
		}
	}
}
