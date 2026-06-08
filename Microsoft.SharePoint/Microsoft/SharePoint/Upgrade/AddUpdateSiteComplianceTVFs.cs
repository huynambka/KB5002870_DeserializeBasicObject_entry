using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031A4 RID: 12708
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.142.2")]
	internal class AddUpdateSiteComplianceTVFs : SPContentDatabaseAction
	{
		// Token: 0x17009D01 RID: 40193
		// (get) Token: 0x0601E68F RID: 124559 RVA: 0x00A7A026 File Offset: 0x00A78226
		public override string Description
		{
			get
			{
				return "Add extra TVF to get updated compliance tags.";
			}
		}

		// Token: 0x17009D02 RID: 40194
		// (get) Token: 0x0601E690 RID: 124560 RVA: 0x00A7A02D File Offset: 0x00A7822D
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVF_SiteComplianceTag_TagUpdated();
			}
		}
	}
}
