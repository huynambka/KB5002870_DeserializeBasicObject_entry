using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032F4 RID: 13044
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.3.0")]
	internal class UpdateTVF_SiteMap_Path : SPSiteMapDatabaseAction
	{
		// Token: 0x17009E8F RID: 40591
		// (get) Token: 0x0601EB05 RID: 125701 RVA: 0x00A8B809 File Offset: 0x00A89A09
		public override string Description
		{
			get
			{
				return "Update TVF LockHints for UpdateTVF_SiteMap_Path.";
			}
		}

		// Token: 0x17009E90 RID: 40592
		// (get) Token: 0x0601EB06 RID: 125702 RVA: 0x00A8B810 File Offset: 0x00A89A10
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSiteMapSchemaUpgradeActions.UpdateTVF_SiteMap_Path();
			}
		}
	}
}
