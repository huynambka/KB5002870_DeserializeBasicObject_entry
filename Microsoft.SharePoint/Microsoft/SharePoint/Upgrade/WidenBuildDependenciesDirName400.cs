using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200316F RID: 12655
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.19")]
	internal class WidenBuildDependenciesDirName400 : SPContentDatabaseAction
	{
		// Token: 0x17009C97 RID: 40087
		// (get) Token: 0x0601E5F0 RID: 124400 RVA: 0x00A79B98 File Offset: 0x00A77D98
		public override string Description
		{
			get
			{
				return "Widen BuildDependencies DirName to support 400 characters.";
			}
		}

		// Token: 0x17009C98 RID: 40088
		// (get) Token: 0x0601E5F1 RID: 124401 RVA: 0x00A79B9F File Offset: 0x00A77D9F
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenBuildDependenciesDirName400();
			}
		}
	}
}
