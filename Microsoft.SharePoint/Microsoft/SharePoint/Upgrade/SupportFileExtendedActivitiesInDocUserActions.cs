using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031A9 RID: 12713
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.148.0")]
	internal class SupportFileExtendedActivitiesInDocUserActions : SPContentDatabaseAction
	{
		// Token: 0x17009D0B RID: 40203
		// (get) Token: 0x0601E69E RID: 124574 RVA: 0x00A7A094 File Offset: 0x00A78294
		public override string Description
		{
			get
			{
				return "Add TVF, Index, and Sproc in Activities and DocUserActions to support file extended activities";
			}
		}

		// Token: 0x17009D0C RID: 40204
		// (get) Token: 0x0601E69F RID: 124575 RVA: 0x00A7A09B File Offset: 0x00A7829B
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.SupportFileExtendedActivitiesInDocUserActions();
			}
		}
	}
}
