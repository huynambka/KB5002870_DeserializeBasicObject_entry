using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032CB RID: 13003
	[TargetSchemaVersion("16.0.15.0")]
	internal class AddIXMSSCrawlLinksParentTransactionID : SPSearchDatabaseAction
	{
		// Token: 0x17009E64 RID: 40548
		// (get) Token: 0x0601EA8B RID: 125579 RVA: 0x00A896E9 File Offset: 0x00A878E9
		public override string Description
		{
			get
			{
				return "Add (potentially) missing IX_MSSCrawlLinks_ParentTransactionID ";
			}
		}

		// Token: 0x0601EA8C RID: 125580 RVA: 0x00A896F0 File Offset: 0x00A878F0
		public override void Upgrade()
		{
			string text = "IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = object_id(N'spsearch.' + N'MSSCrawlLinks') AND name = N'IX_MSSCrawlLinks_ParentTransactionID')CREATE INDEX IX_MSSCrawlLinks_ParentTransactionID ON spsearch.MSSCrawlLinks([ParentTransactionID]) ON [PRIMARY]";
			base.ExecuteSql(text, 0);
		}
	}
}
