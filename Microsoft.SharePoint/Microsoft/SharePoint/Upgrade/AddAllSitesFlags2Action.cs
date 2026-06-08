using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200312E RID: 12590
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.66.0")]
	internal class AddAllSitesFlags2Action : SPContentDatabaseAction
	{
		// Token: 0x17009C16 RID: 39958
		// (get) Token: 0x0601E52D RID: 124205 RVA: 0x00A795E6 File Offset: 0x00A777E6
		public override string Description
		{
			get
			{
				return "Add Flags2 column to AllSites table.";
			}
		}

		// Token: 0x17009C17 RID: 39959
		// (get) Token: 0x0601E52E RID: 124206 RVA: 0x00A795ED File Offset: 0x00A777ED
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddAllSitesFlags2Column();
			}
		}
	}
}
