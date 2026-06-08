using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032C1 RID: 12993
	[TargetSchemaVersion("16.0.5.0")]
	internal class AddTVFMSSCrawlURLReferenceDocID : SPSearchDatabaseAction
	{
		// Token: 0x17009E53 RID: 40531
		// (get) Token: 0x0601EA6D RID: 125549 RVA: 0x00A895BE File Offset: 0x00A877BE
		public override string Description
		{
			get
			{
				return "Add TVF_MSSCrawlURL_ReferenceDocID TVF";
			}
		}

		// Token: 0x17009E54 RID: 40532
		// (get) Token: 0x0601EA6E RID: 125550 RVA: 0x00A895C5 File Offset: 0x00A877C5
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSearchDatabaseUpgradeActions.AddTVFMSSCrawlURLReferenceDocID();
			}
		}
	}
}
