using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003123 RID: 12579
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.55.0")]
	internal class WidenBuildDependenciesLeafName256 : SPContentDatabaseAction
	{
		// Token: 0x17009C00 RID: 39936
		// (get) Token: 0x0601E50C RID: 124172 RVA: 0x00A794F4 File Offset: 0x00A776F4
		public override string Description
		{
			get
			{
				return "Widen BuildDependencies LeafName to 256.";
			}
		}

		// Token: 0x17009C01 RID: 39937
		// (get) Token: 0x0601E50D RID: 124173 RVA: 0x00A794FB File Offset: 0x00A776FB
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenBuildDependenciesLeafName256();
			}
		}
	}
}
