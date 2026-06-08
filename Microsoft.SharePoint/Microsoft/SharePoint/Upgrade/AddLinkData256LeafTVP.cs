using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003127 RID: 12583
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.59.0")]
	internal class AddLinkData256LeafTVP : SPContentDatabaseAction
	{
		// Token: 0x17009C08 RID: 39944
		// (get) Token: 0x0601E518 RID: 124184 RVA: 0x00A7954C File Offset: 0x00A7774C
		public override string Description
		{
			get
			{
				return "Widen URL columns in tvpLinkData.";
			}
		}

		// Token: 0x17009C09 RID: 39945
		// (get) Token: 0x0601E519 RID: 124185 RVA: 0x00A79553 File Offset: 0x00A77753
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddLinkData256LeafTVP();
			}
		}
	}
}
