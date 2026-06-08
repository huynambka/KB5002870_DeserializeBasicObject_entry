using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032C7 RID: 12999
	[TargetSchemaVersion("16.0.11.0")]
	internal class ResizeObjectIDColMSSCrawlUrl : SPSearchDatabaseAction
	{
		// Token: 0x17009E5E RID: 40542
		// (get) Token: 0x0601EA7F RID: 125567 RVA: 0x00A89657 File Offset: 0x00A87857
		public override string Description
		{
			get
			{
				return "Resize ObjectID column to 125 chars";
			}
		}

		// Token: 0x17009E5F RID: 40543
		// (get) Token: 0x0601EA80 RID: 125568 RVA: 0x00A8965E File Offset: 0x00A8785E
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSearchDatabaseUpgradeActions.ResizeObjectIDColMSSCrawlUrl();
			}
		}
	}
}
