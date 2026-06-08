using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032C3 RID: 12995
	[TargetSchemaVersion("16.0.7.0")]
	internal class AddMSSCrawlURLReportTimeStampIsDeletedIndex : SPSearchDatabaseAction
	{
		// Token: 0x17009E56 RID: 40534
		// (get) Token: 0x0601EA73 RID: 125555 RVA: 0x00A895FF File Offset: 0x00A877FF
		public override string Description
		{
			get
			{
				return "Add IX_MSSCrawlURLReport_TimeStamp_IsDeleted Index";
			}
		}

		// Token: 0x17009E57 RID: 40535
		// (get) Token: 0x0601EA74 RID: 125556 RVA: 0x00A89606 File Offset: 0x00A87806
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSearchDatabaseUpgradeActions.AddMSSCrawlURLReportTimeStampIsDeletedIndex();
			}
		}
	}
}
