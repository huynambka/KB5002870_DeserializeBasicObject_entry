using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032CC RID: 13004
	[TargetSchemaVersion("16.0.16.0")]
	internal class AddHadWarningColumn : SPSearchDatabaseAction
	{
		// Token: 0x17009E65 RID: 40549
		// (get) Token: 0x0601EA8E RID: 125582 RVA: 0x00A89713 File Offset: 0x00A87913
		public override string Description
		{
			get
			{
				return "Add HadWarning column";
			}
		}

		// Token: 0x0601EA8F RID: 125583 RVA: 0x00A8971C File Offset: 0x00A8791C
		public override void Upgrade()
		{
			string text = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSCrawlUrlReport]') AND name = 'HadWarning')  BEGIN     ALTER TABLE [spsearch].[MSSCrawlUrlReport] ADD HadWarning BIT  END";
			base.ExecuteSql(text, 0);
			string text2 = "IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF') EXEC sys.sp_refreshsqlmodule '[{0}].[{1}]'";
			base.ExecuteSql(string.Format(text2, "spsearch", "TVF_MSSCrawlURLReport_DocID"), 0);
			base.ExecuteSql(string.Format(text2, "spsearch", "TVF_MSSCrawlURLReport_TimeStamp_IsDeleted"), 0);
			base.ExecuteSql(string.Format(text2, "spsearch", "TVF_MSSCrawlURLReport_NoLock_DisplayURL_Nolock"), 0);
			base.ExecuteSql(string.Format(text2, "spsearch", "TVF_MSSCrawlURLReport_DisplayURL_Nolock"), 0);
			base.ExecuteSql(string.Format(text2, "spsearch", "TVF_MSSCrawlURLReport_DisplayURLLike_Nolock"), 0);
		}
	}
}
