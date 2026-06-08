using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200311F RID: 12575
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.50.0")]
	internal class AddAllDocVersionEvents : SPContentDatabaseAction
	{
		// Token: 0x17009BF8 RID: 39928
		// (get) Token: 0x0601E500 RID: 124160 RVA: 0x00A7949C File Offset: 0x00A7769C
		public override string Description
		{
			get
			{
				return "Add DocVersionEvents table.";
			}
		}

		// Token: 0x17009BF9 RID: 39929
		// (get) Token: 0x0601E501 RID: 124161 RVA: 0x00A794A3 File Offset: 0x00A776A3
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDocVersionEventsTable();
			}
		}
	}
}
