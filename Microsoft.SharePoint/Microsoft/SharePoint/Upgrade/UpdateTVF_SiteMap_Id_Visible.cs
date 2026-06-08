using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032F3 RID: 13043
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.2.0")]
	internal class UpdateTVF_SiteMap_Id_Visible : SPSiteMapDatabaseAction
	{
		// Token: 0x17009E8D RID: 40589
		// (get) Token: 0x0601EB02 RID: 125698 RVA: 0x00A8B7F3 File Offset: 0x00A899F3
		public override string Description
		{
			get
			{
				return "Update TVF LockHints for UpdateTVF_SiteMap_Id_Visible.";
			}
		}

		// Token: 0x17009E8E RID: 40590
		// (get) Token: 0x0601EB03 RID: 125699 RVA: 0x00A8B7FA File Offset: 0x00A899FA
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSiteMapSchemaUpgradeActions.UpdateTVF_SiteMap_Id_Visible();
			}
		}
	}
}
