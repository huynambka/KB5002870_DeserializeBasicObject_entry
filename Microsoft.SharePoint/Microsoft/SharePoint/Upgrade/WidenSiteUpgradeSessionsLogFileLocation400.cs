using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003181 RID: 12673
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.37")]
	internal class WidenSiteUpgradeSessionsLogFileLocation400 : SPContentDatabaseAction
	{
		// Token: 0x17009CBB RID: 40123
		// (get) Token: 0x0601E626 RID: 124454 RVA: 0x00A79D24 File Offset: 0x00A77F24
		public override string Description
		{
			get
			{
				return "Widen SiteUpgradeSessions LogFileLocation to support 400 characters.";
			}
		}

		// Token: 0x17009CBC RID: 40124
		// (get) Token: 0x0601E627 RID: 124455 RVA: 0x00A79D2B File Offset: 0x00A77F2B
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenSiteUpgradeSessionsLogFileLocation400();
			}
		}
	}
}
