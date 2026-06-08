using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032C8 RID: 13000
	[TargetSchemaVersion("16.0.12.0")]
	internal class ResizeObjectIDColMSSCrawlLinks : SPSearchDatabaseAction
	{
		// Token: 0x17009E60 RID: 40544
		// (get) Token: 0x0601EA82 RID: 125570 RVA: 0x00A8966D File Offset: 0x00A8786D
		public override string Description
		{
			get
			{
				return "Resize ObjectID column to 125 chars";
			}
		}

		// Token: 0x17009E61 RID: 40545
		// (get) Token: 0x0601EA83 RID: 125571 RVA: 0x00A89674 File Offset: 0x00A87874
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSearchDatabaseUpgradeActions.ResizeObjectIDColMSSCrawlLinks();
			}
		}
	}
}
