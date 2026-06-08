using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003125 RID: 12581
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.57.0")]
	internal class WidenAllLinksTargetLeafName256 : SPContentDatabaseAction
	{
		// Token: 0x17009C04 RID: 39940
		// (get) Token: 0x0601E512 RID: 124178 RVA: 0x00A79520 File Offset: 0x00A77720
		public override string Description
		{
			get
			{
				return "Widen AllLinks TargetLeafName to 256.";
			}
		}

		// Token: 0x17009C05 RID: 39941
		// (get) Token: 0x0601E513 RID: 124179 RVA: 0x00A79527 File Offset: 0x00A77727
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllLinksTargetLeafName256();
			}
		}
	}
}
