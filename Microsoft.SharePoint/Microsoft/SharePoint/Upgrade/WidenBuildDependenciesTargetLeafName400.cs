using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003172 RID: 12658
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.22")]
	internal class WidenBuildDependenciesTargetLeafName400 : SPContentDatabaseAction
	{
		// Token: 0x17009C9D RID: 40093
		// (get) Token: 0x0601E5F9 RID: 124409 RVA: 0x00A79BDA File Offset: 0x00A77DDA
		public override string Description
		{
			get
			{
				return "Widen BuildDependencies TargetLeafName to support 400 characters.";
			}
		}

		// Token: 0x17009C9E RID: 40094
		// (get) Token: 0x0601E5FA RID: 124410 RVA: 0x00A79BE1 File Offset: 0x00A77DE1
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenBuildDependenciesTargetLeafName400();
			}
		}
	}
}
