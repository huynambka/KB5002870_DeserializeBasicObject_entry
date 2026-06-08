using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032F2 RID: 13042
	[TargetSchemaVersion("16.0.1.0")]
	internal class AddExtensionMapInSiteMap : SPSiteMapDatabaseAction
	{
		// Token: 0x17009E8B RID: 40587
		// (get) Token: 0x0601EAFF RID: 125695 RVA: 0x00A8B7DD File Offset: 0x00A899DD
		public override string Description
		{
			get
			{
				return "Add mapping between database and service extensions";
			}
		}

		// Token: 0x17009E8C RID: 40588
		// (get) Token: 0x0601EB00 RID: 125696 RVA: 0x00A8B7E4 File Offset: 0x00A899E4
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSiteMapSchemaUpgradeActions.AddExtensionMapTable();
			}
		}
	}
}
