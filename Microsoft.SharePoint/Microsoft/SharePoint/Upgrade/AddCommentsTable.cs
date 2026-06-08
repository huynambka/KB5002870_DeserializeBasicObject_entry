using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200319F RID: 12703
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.139.0")]
	internal class AddCommentsTable : SPContentDatabaseAction
	{
		// Token: 0x17009CF7 RID: 40183
		// (get) Token: 0x0601E680 RID: 124544 RVA: 0x00A79FB8 File Offset: 0x00A781B8
		public override string Description
		{
			get
			{
				return "Add Comments table.";
			}
		}

		// Token: 0x17009CF8 RID: 40184
		// (get) Token: 0x0601E681 RID: 124545 RVA: 0x00A79FBF File Offset: 0x00A781BF
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddCommentsTableAndDependencies();
			}
		}
	}
}
