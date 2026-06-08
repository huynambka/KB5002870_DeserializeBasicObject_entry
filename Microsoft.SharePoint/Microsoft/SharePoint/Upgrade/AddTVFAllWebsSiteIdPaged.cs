using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003129 RID: 12585
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.61.0")]
	internal class AddTVFAllWebsSiteIdPaged : SPContentDatabaseAction
	{
		// Token: 0x17009C0C RID: 39948
		// (get) Token: 0x0601E51E RID: 124190 RVA: 0x00A79578 File Offset: 0x00A77778
		public override string Description
		{
			get
			{
				return "Add TVF AllWebs SiteId Paged";
			}
		}

		// Token: 0x17009C0D RID: 39949
		// (get) Token: 0x0601E51F RID: 124191 RVA: 0x00A7957F File Offset: 0x00A7777F
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVF_AllWebs_SiteIdPaged();
			}
		}
	}
}
