using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032C5 RID: 12997
	[TargetSchemaVersion("16.0.9.0")]
	internal class AddMSSCrawlURLLogLogTimeIndex : SPSearchDatabaseAction
	{
		// Token: 0x17009E5A RID: 40538
		// (get) Token: 0x0601EA79 RID: 125561 RVA: 0x00A8962B File Offset: 0x00A8782B
		public override string Description
		{
			get
			{
				return "Add IX_MSSCrawlURLLog_LogTime Index";
			}
		}

		// Token: 0x17009E5B RID: 40539
		// (get) Token: 0x0601EA7A RID: 125562 RVA: 0x00A89632 File Offset: 0x00A87832
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSearchDatabaseUpgradeActions.AddMSSCrawlURLLogLogTimeIndex();
			}
		}
	}
}
