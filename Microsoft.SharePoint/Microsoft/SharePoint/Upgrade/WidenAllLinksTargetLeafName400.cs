using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003165 RID: 12645
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.9")]
	internal class WidenAllLinksTargetLeafName400 : SPContentDatabaseAction
	{
		// Token: 0x17009C83 RID: 40067
		// (get) Token: 0x0601E5D2 RID: 124370 RVA: 0x00A79ABC File Offset: 0x00A77CBC
		public override string Description
		{
			get
			{
				return "Widen AllLinks TargetLeafName to support 400 characters.";
			}
		}

		// Token: 0x17009C84 RID: 40068
		// (get) Token: 0x0601E5D3 RID: 124371 RVA: 0x00A79AC3 File Offset: 0x00A77CC3
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllLinksTargetLeafName400();
			}
		}
	}
}
