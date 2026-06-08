using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032C6 RID: 12998
	[TargetSchemaVersion("16.0.10.0")]
	internal class AddMSSCrawlQueueDocIDIndex : SPSearchDatabaseAction
	{
		// Token: 0x17009E5C RID: 40540
		// (get) Token: 0x0601EA7C RID: 125564 RVA: 0x00A89641 File Offset: 0x00A87841
		public override string Description
		{
			get
			{
				return "Add IX_MSSCrawlQueue_DocID Index";
			}
		}

		// Token: 0x17009E5D RID: 40541
		// (get) Token: 0x0601EA7D RID: 125565 RVA: 0x00A89648 File Offset: 0x00A87848
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSearchDatabaseUpgradeActions.AddMSSCrawlQueueDocIDIndex();
			}
		}
	}
}
