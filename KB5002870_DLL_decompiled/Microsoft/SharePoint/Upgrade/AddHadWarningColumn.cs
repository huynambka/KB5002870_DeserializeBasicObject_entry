namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.16.0")]
internal class AddHadWarningColumn : SPSearchDatabaseAction
{
	public override string Description => "Add HadWarning column";

	public override void Upgrade()
	{
		string sql = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSCrawlUrlReport]') AND name = 'HadWarning')  BEGIN     ALTER TABLE [spsearch].[MSSCrawlUrlReport] ADD HadWarning BIT  END";
		ExecuteSql(sql, 0);
		string format = "IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF') EXEC sys.sp_refreshsqlmodule '[{0}].[{1}]'";
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURLReport_DocID"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURLReport_TimeStamp_IsDeleted"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURLReport_NoLock_DisplayURL_Nolock"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURLReport_DisplayURL_Nolock"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURLReport_DisplayURLLike_Nolock"), 0);
	}
}
