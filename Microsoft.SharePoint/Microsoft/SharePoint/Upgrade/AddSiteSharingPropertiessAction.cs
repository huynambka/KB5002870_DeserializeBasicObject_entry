using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031B0 RID: 12720
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.155.0")]
	internal class AddSiteSharingPropertiessAction : SPContentDatabaseAction
	{
		// Token: 0x17009D19 RID: 40217
		// (get) Token: 0x0601E6B3 RID: 124595 RVA: 0x00A7A12F File Offset: 0x00A7832F
		public override string Description
		{
			get
			{
				return "Add sharing properties column to AllSites table.";
			}
		}

		// Token: 0x17009D1A RID: 40218
		// (get) Token: 0x0601E6B4 RID: 124596 RVA: 0x00A7A136 File Offset: 0x00A78336
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddSiteSharingProperties();
			}
		}
	}
}
