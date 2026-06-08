using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030FF RID: 12543
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.14.0")]
	internal class AddDateRowAddedCol : SPContentDatabaseAction
	{
		// Token: 0x17009BBD RID: 39869
		// (get) Token: 0x0601E4A0 RID: 124064 RVA: 0x00A78B75 File Offset: 0x00A76D75
		public override string Description
		{
			get
			{
				return "Add DateRowAdded to AllSites.";
			}
		}

		// Token: 0x17009BBE RID: 39870
		// (get) Token: 0x0601E4A1 RID: 124065 RVA: 0x00A78B7C File Offset: 0x00A76D7C
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDateRowAddedCol();
			}
		}
	}
}
