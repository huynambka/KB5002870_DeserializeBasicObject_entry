using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003137 RID: 12599
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.74.0")]
	internal class AddTVFStorageMetricsChangesGTSiteIdDocId : SPContentDatabaseAction
	{
		// Token: 0x17009C28 RID: 39976
		// (get) Token: 0x0601E548 RID: 124232 RVA: 0x00A796AC File Offset: 0x00A778AC
		public override string Description
		{
			get
			{
				return "Add AddTVFStorageMetricsChangesGTSiteIdDocId to StorageMetricsChanges table.";
			}
		}

		// Token: 0x17009C29 RID: 39977
		// (get) Token: 0x0601E549 RID: 124233 RVA: 0x00A796B3 File Offset: 0x00A778B3
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVF_StorageMetricsChanges_GT_SiteIdDocId();
			}
		}
	}
}
