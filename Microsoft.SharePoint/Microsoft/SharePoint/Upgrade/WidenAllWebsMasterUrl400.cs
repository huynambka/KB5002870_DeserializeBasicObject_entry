using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200316C RID: 12652
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.16")]
	internal class WidenAllWebsMasterUrl400 : SPContentDatabaseAction
	{
		// Token: 0x17009C91 RID: 40081
		// (get) Token: 0x0601E5E7 RID: 124391 RVA: 0x00A79B56 File Offset: 0x00A77D56
		public override string Description
		{
			get
			{
				return "Widen AllWebs MasterUrl to support 400 characters.";
			}
		}

		// Token: 0x17009C92 RID: 40082
		// (get) Token: 0x0601E5E8 RID: 124392 RVA: 0x00A79B5D File Offset: 0x00A77D5D
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllWebsMasterUrl400();
			}
		}
	}
}
