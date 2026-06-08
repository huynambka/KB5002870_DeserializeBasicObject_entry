using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032BE RID: 12990
	[TargetSchemaVersion("16.0.2.0")]
	internal class AddMSSCrawlURLReportErrorCodeIndex : SPSearchDatabaseAction
	{
		// Token: 0x17009E4D RID: 40525
		// (get) Token: 0x0601EA64 RID: 125540 RVA: 0x00A8957C File Offset: 0x00A8777C
		public override string Description
		{
			get
			{
				return "Add IX_MSSCrawlURLReport_ErrorCode Index";
			}
		}

		// Token: 0x17009E4E RID: 40526
		// (get) Token: 0x0601EA65 RID: 125541 RVA: 0x00A89583 File Offset: 0x00A87783
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSearchDatabaseUpgradeActions.AddMSSCrawlURLReportErrorCodeIndex();
			}
		}
	}
}
