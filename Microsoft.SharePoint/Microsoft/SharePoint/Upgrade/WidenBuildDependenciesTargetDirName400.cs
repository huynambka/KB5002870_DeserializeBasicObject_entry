using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003171 RID: 12657
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.21")]
	internal class WidenBuildDependenciesTargetDirName400 : SPContentDatabaseAction
	{
		// Token: 0x17009C9B RID: 40091
		// (get) Token: 0x0601E5F6 RID: 124406 RVA: 0x00A79BC4 File Offset: 0x00A77DC4
		public override string Description
		{
			get
			{
				return "Widen BuildDependencies TargetDirName to support 400 characters.";
			}
		}

		// Token: 0x17009C9C RID: 40092
		// (get) Token: 0x0601E5F7 RID: 124407 RVA: 0x00A79BCB File Offset: 0x00A77DCB
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenBuildDependenciesTargetDirName400();
			}
		}
	}
}
