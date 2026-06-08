using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003124 RID: 12580
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.56.0")]
	internal class WidenBuildDependenciesTargetLeafName256 : SPContentDatabaseAction
	{
		// Token: 0x17009C02 RID: 39938
		// (get) Token: 0x0601E50F RID: 124175 RVA: 0x00A7950A File Offset: 0x00A7770A
		public override string Description
		{
			get
			{
				return "Widen BuildDependencies TargetLeafName to 256.";
			}
		}

		// Token: 0x17009C03 RID: 39939
		// (get) Token: 0x0601E510 RID: 124176 RVA: 0x00A79511 File Offset: 0x00A77711
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenBuildDependenciesTargetLeafName256();
			}
		}
	}
}
