using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003151 RID: 12625
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.101.0")]
	internal class AddSiteGroupIdAndClassificationAction : SPContentDatabaseAction
	{
		// Token: 0x17009C5C RID: 40028
		// (get) Token: 0x0601E596 RID: 124310 RVA: 0x00A798E9 File Offset: 0x00A77AE9
		public override string Description
		{
			get
			{
				return "Add GroupId and SiteClassification columns to AllSites table.";
			}
		}

		// Token: 0x17009C5D RID: 40029
		// (get) Token: 0x0601E597 RID: 124311 RVA: 0x00A798F0 File Offset: 0x00A77AF0
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddAllSitesGroupIdAndClassificationColumns();
			}
		}
	}
}
