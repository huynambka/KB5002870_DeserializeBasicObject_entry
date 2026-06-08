using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003110 RID: 12560
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.31.0")]
	internal class AddDenyPermMaskGroupIdColumnToAllSites : SPContentDatabaseAction
	{
		// Token: 0x17009BDE RID: 39902
		// (get) Token: 0x0601E4D3 RID: 124115 RVA: 0x00A79240 File Offset: 0x00A77440
		public override string Description
		{
			get
			{
				return "Add DenyPermMaskGroupId Column To AllSites.";
			}
		}

		// Token: 0x17009BDF RID: 39903
		// (get) Token: 0x0601E4D4 RID: 124116 RVA: 0x00A79247 File Offset: 0x00A77447
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDenyPermMaskGroupIdColumnToAllSites();
			}
		}
	}
}
