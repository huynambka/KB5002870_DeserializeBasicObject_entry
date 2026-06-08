using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200318E RID: 12686
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.123.0")]
	internal class AddTenantKeyIdColumnToAllSites : SPContentDatabaseAction
	{
		// Token: 0x17009CD5 RID: 40149
		// (get) Token: 0x0601E64D RID: 124493 RVA: 0x00A79E42 File Offset: 0x00A78042
		public override string Description
		{
			get
			{
				return "Adds column to the AllSites table for BYOK. This is the TenantKeyId.";
			}
		}

		// Token: 0x17009CD6 RID: 40150
		// (get) Token: 0x0601E64E RID: 124494 RVA: 0x00A79E49 File Offset: 0x00A78049
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTenantKeyIdColumnToAllSites();
			}
		}
	}
}
