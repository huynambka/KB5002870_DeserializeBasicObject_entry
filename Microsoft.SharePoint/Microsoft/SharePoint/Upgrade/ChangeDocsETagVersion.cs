using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003114 RID: 12564
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.36.0")]
	internal class ChangeDocsETagVersion : SPContentDatabaseAction
	{
		// Token: 0x17009BE3 RID: 39907
		// (get) Token: 0x0601E4DF RID: 124127 RVA: 0x00A79318 File Offset: 0x00A77518
		public override string Description
		{
			get
			{
				return "Change ETagVersion definition";
			}
		}

		// Token: 0x17009BE4 RID: 39908
		// (get) Token: 0x0601E4E0 RID: 124128 RVA: 0x00A7931F File Offset: 0x00A7751F
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.ChangeDocsETagVersion();
			}
		}
	}
}
