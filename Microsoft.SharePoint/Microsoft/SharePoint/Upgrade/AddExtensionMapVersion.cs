using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032F5 RID: 13045
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.4.0")]
	internal class AddExtensionMapVersion : SPSiteMapDatabaseAction
	{
		// Token: 0x17009E91 RID: 40593
		// (get) Token: 0x0601EB08 RID: 125704 RVA: 0x00A8B81F File Offset: 0x00A89A1F
		public override string Description
		{
			get
			{
				return "Add a version column to extension map";
			}
		}

		// Token: 0x17009E92 RID: 40594
		// (get) Token: 0x0601EB09 RID: 125705 RVA: 0x00A8B826 File Offset: 0x00A89A26
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSiteMapSchemaUpgradeActions.AddVersionColumn();
			}
		}
	}
}
