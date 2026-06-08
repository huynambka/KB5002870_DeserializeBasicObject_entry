using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032CF RID: 13007
	[TargetSchemaVersion("16.0.20.0")]
	internal class AddIXMSSCrawlQueueBatchID : SPSearchDatabaseAction
	{
		// Token: 0x17009E68 RID: 40552
		// (get) Token: 0x0601EA97 RID: 125591 RVA: 0x00A8994E File Offset: 0x00A87B4E
		public override string Description
		{
			get
			{
				return "Add index IX_MSSCrawlQueue_BatchID ";
			}
		}

		// Token: 0x17009E69 RID: 40553
		// (get) Token: 0x0601EA98 RID: 125592 RVA: 0x00A89955 File Offset: 0x00A87B55
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSearchDatabaseUpgradeActions.AddMSSCrawlQueueBatchIDDuplicatesIndex();
			}
		}
	}
}
