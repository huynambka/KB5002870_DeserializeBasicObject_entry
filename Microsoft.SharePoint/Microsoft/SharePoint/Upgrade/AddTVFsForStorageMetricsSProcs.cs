using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030FE RID: 12542
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.12.0")]
	internal class AddTVFsForStorageMetricsSProcs : SPContentDatabaseAction
	{
		// Token: 0x17009BBB RID: 39867
		// (get) Token: 0x0601E49D RID: 124061 RVA: 0x00A78B5F File Offset: 0x00A76D5F
		public override string Description
		{
			get
			{
				return "Add TVFs for storage metrics sprocs.";
			}
		}

		// Token: 0x17009BBC RID: 39868
		// (get) Token: 0x0601E49E RID: 124062 RVA: 0x00A78B66 File Offset: 0x00A76D66
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVF_AllWebParts_SiteIsCur();
			}
		}
	}
}
