using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032F6 RID: 13046
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.5.0")]
	internal class AddIndexOnVersionColumnSiteMapTable : SPSiteMapDatabaseAction
	{
		// Token: 0x17009E93 RID: 40595
		// (get) Token: 0x0601EB0B RID: 125707 RVA: 0x00A8B835 File Offset: 0x00A89A35
		public override string Description
		{
			get
			{
				return "Add an index on version column in sitemap table";
			}
		}

		// Token: 0x17009E94 RID: 40596
		// (get) Token: 0x0601EB0C RID: 125708 RVA: 0x00A8B83C File Offset: 0x00A89A3C
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSiteMapSchemaUpgradeActions.AddIndexOnVersionColumnSiteMapTable();
			}
		}
	}
}
