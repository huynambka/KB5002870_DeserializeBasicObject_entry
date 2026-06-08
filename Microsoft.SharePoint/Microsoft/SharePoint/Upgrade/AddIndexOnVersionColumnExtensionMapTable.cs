using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032F7 RID: 13047
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.6.0")]
	internal class AddIndexOnVersionColumnExtensionMapTable : SPSiteMapDatabaseAction
	{
		// Token: 0x17009E95 RID: 40597
		// (get) Token: 0x0601EB0E RID: 125710 RVA: 0x00A8B84B File Offset: 0x00A89A4B
		public override string Description
		{
			get
			{
				return "Add an index on version column in ExtensionMap table";
			}
		}

		// Token: 0x17009E96 RID: 40598
		// (get) Token: 0x0601EB0F RID: 125711 RVA: 0x00A8B852 File Offset: 0x00A89A52
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSiteMapSchemaUpgradeActions.AddIndexOnVersionColumnExtensionMapTable();
			}
		}
	}
}
