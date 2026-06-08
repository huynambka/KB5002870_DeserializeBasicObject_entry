using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003138 RID: 12600
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.75.0")]
	internal class AddTVFStorageMetricsChangesSiteIdGTDocIdNull : SPContentDatabaseAction
	{
		// Token: 0x17009C2A RID: 39978
		// (get) Token: 0x0601E54B RID: 124235 RVA: 0x00A796C2 File Offset: 0x00A778C2
		public override string Description
		{
			get
			{
				return "Add AddTVFStorageMetricsChangesSiteIdGTDocIdNull to StorageMetricsChanges table.";
			}
		}

		// Token: 0x17009C2B RID: 39979
		// (get) Token: 0x0601E54C RID: 124236 RVA: 0x00A796C9 File Offset: 0x00A778C9
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVF_StorageMetricsChanges_SiteIdGTDocIdNull();
			}
		}
	}
}
