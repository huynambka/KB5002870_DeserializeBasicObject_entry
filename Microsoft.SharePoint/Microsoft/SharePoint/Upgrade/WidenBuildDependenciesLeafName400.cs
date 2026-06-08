using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003170 RID: 12656
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.20")]
	internal class WidenBuildDependenciesLeafName400 : SPContentDatabaseAction
	{
		// Token: 0x17009C99 RID: 40089
		// (get) Token: 0x0601E5F3 RID: 124403 RVA: 0x00A79BAE File Offset: 0x00A77DAE
		public override string Description
		{
			get
			{
				return "Widen BuildDependencies LeafName to support 400 characters.";
			}
		}

		// Token: 0x17009C9A RID: 40090
		// (get) Token: 0x0601E5F4 RID: 124404 RVA: 0x00A79BB5 File Offset: 0x00A77DB5
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenBuildDependenciesLeafName400();
			}
		}
	}
}
