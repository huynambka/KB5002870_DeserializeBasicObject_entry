using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003196 RID: 12694
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.129.0")]
	internal class AddSiteSessionsTables : SPContentDatabaseAction
	{
		// Token: 0x17009CE5 RID: 40165
		// (get) Token: 0x0601E665 RID: 124517 RVA: 0x00A79EF2 File Offset: 0x00A780F2
		public override string Description
		{
			get
			{
				return "Add SiteSessions and SiteSessionsData table.";
			}
		}

		// Token: 0x17009CE6 RID: 40166
		// (get) Token: 0x0601E666 RID: 124518 RVA: 0x00A79EF9 File Offset: 0x00A780F9
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddSiteSessionsTable();
			}
		}
	}
}
