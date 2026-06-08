using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030EC RID: 12524
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.8.0")]
	internal class AddIndexOnVersionColumnSiteMapTable2 : SPConfigurationDatabaseAction
	{
		// Token: 0x17009B9C RID: 39836
		// (get) Token: 0x0601E469 RID: 124009 RVA: 0x00A78900 File Offset: 0x00A76B00
		public override string Description
		{
			get
			{
				return "Add an index on version column in sitemap table";
			}
		}

		// Token: 0x17009B9D RID: 39837
		// (get) Token: 0x0601E46A RID: 124010 RVA: 0x00A78907 File Offset: 0x00A76B07
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPConfigDBSqlSchemaUpgradeActions.AddIndexOnVersionColumnSiteMapTable();
			}
		}
	}
}
