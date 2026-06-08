using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031AC RID: 12716
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.151.0")]
	internal class AddSupportForActivitiesImportExportAction : SPContentDatabaseAction
	{
		// Token: 0x17009D11 RID: 40209
		// (get) Token: 0x0601E6A7 RID: 124583 RVA: 0x00A7A0D6 File Offset: 0x00A782D6
		public override string Description
		{
			get
			{
				return "Add support for Import/Export activities.";
			}
		}

		// Token: 0x17009D12 RID: 40210
		// (get) Token: 0x0601E6A8 RID: 124584 RVA: 0x00A7A0DD File Offset: 0x00A782DD
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddSupportForActivitiesImportExport();
			}
		}
	}
}
