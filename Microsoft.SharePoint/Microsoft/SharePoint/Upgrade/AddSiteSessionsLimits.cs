using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031A0 RID: 12704
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.140.0")]
	internal class AddSiteSessionsLimits : SPContentDatabaseAction
	{
		// Token: 0x17009CF9 RID: 40185
		// (get) Token: 0x0601E683 RID: 124547 RVA: 0x00A79FCE File Offset: 0x00A781CE
		public override string Description
		{
			get
			{
				return "Add SiteSessions limits.";
			}
		}

		// Token: 0x17009CFA RID: 40186
		// (get) Token: 0x0601E684 RID: 124548 RVA: 0x00A79FD5 File Offset: 0x00A781D5
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddSiteSessionsLimits();
			}
		}
	}
}
