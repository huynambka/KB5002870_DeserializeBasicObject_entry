using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032D4 RID: 13012
	[TargetSchemaVersion("16.0.25.0")]
	internal class AddMSSFastChangingDocuments : SPSearchDatabaseAction
	{
		// Token: 0x17009E6E RID: 40558
		// (get) Token: 0x0601EAA6 RID: 125606 RVA: 0x00A89C01 File Offset: 0x00A87E01
		public override string Description
		{
			get
			{
				return "Add AddMSSFastChangingDocuments table ";
			}
		}

		// Token: 0x17009E6F RID: 40559
		// (get) Token: 0x0601EAA7 RID: 125607 RVA: 0x00A89C08 File Offset: 0x00A87E08
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSearchDatabaseUpgradeActions.AddMssFastChangingDocumentsTable();
			}
		}
	}
}
