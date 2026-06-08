using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200310C RID: 12556
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.27.0")]
	internal class AddABSSupportAddTVP : SPContentDatabaseAction
	{
		// Token: 0x17009BD7 RID: 39895
		// (get) Token: 0x0601E4C7 RID: 124103 RVA: 0x00A78C93 File Offset: 0x00A76E93
		public override string Description
		{
			get
			{
				return "Add TVP for drain for ABS";
			}
		}

		// Token: 0x17009BD8 RID: 39896
		// (get) Token: 0x0601E4C8 RID: 124104 RVA: 0x00A78C9A File Offset: 0x00A76E9A
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDocStreamsContentTVP();
			}
		}
	}
}
