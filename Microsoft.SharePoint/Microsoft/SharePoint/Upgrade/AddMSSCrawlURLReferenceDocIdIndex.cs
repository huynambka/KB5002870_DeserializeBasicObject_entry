using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032C0 RID: 12992
	[TargetSchemaVersion("16.0.4.0")]
	internal class AddMSSCrawlURLReferenceDocIdIndex : SPSearchDatabaseAction
	{
		// Token: 0x17009E51 RID: 40529
		// (get) Token: 0x0601EA6A RID: 125546 RVA: 0x00A895A8 File Offset: 0x00A877A8
		public override string Description
		{
			get
			{
				return "Add IX_MSSCrawlURL_ReferenceDocID Index";
			}
		}

		// Token: 0x17009E52 RID: 40530
		// (get) Token: 0x0601EA6B RID: 125547 RVA: 0x00A895AF File Offset: 0x00A877AF
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSearchDatabaseUpgradeActions.AddMSSCrawlURLReferenceDocIdIndex();
			}
		}
	}
}
