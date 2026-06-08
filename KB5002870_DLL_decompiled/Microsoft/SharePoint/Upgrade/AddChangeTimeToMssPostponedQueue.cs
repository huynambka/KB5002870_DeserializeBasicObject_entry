namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.22.0")]
internal class AddChangeTimeToMssPostponedQueue : SPSearchDatabaseAction
{
	public override string Description => "Add ChangeTime to MssPostponedQueue ";

	public override void Upgrade()
	{
		string sql = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSPostponedQueue]') AND name = 'ChangeTime')  BEGIN     ALTER TABLE [spsearch].[MSSPostponedQueue] ADD ChangeTime datetime NULL  END";
		ExecuteSql(sql, 0);
		string format = "IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF') EXEC sys.sp_refreshsqlmodule '[{0}].[{1}]'";
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSPostponedQueue_ProcessTime_Top1000"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSPostponedQueue_DocID"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSPostponedQueue_ProcessTime"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSPostponedQueue_CanIgnore"), 0);
	}
}
