namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.19.0")]
internal class AddEventIDAndIgnoreLinksToTables : SPSearchDatabaseAction
{
	public override string Description => "Add EventID and IgnoreLinks to tables";

	public override void Upgrade()
	{
		string sql = "IF NOT EXISTS (SELECT 1 FROM sys.types WHERE name = 'CrawlLinks3' AND is_table_type = 1 AND SCHEMA_ID('spsearch') = schema_id) BEGIN CREATE TYPE [spsearch].[CrawlLinks3] AS TABLE ([Protocol] nvarchar(10),[TenantID] uniqueidentifier,[SiteID] uniqueidentifier,[ObjectID] nvarchar(125),[ParentObjectID] nvarchar(125),[AccessData] nvarchar(4000),[RemoteModeHost] nvarchar(256),[LastModifiedTime] datetime,[TransactionFlags] int,[CachedBlob] varbinary(max),[DeleteReason] tinyint,[ChangeTime] datetime,[ChangeRetrievedTime] datetime,[CrawlRequestTime] datetime,[DisplayURL] nvarchar(450),[EventID] bigint ) END";
		ExecuteSql(sql, 0);
		string sql2 = "IF NOT EXISTS (SELECT 1 FROM sys.types WHERE name = 'DocsToCommit3' AND is_table_type = 1 AND SCHEMA_ID('spsearch') = schema_id) BEGIN CREATE TYPE [spsearch].[DocsToCommit3] AS TABLE ([SeqID] bigint,[DocId] bigint,[TransactionFlags] int,[LoadTime] datetime,[DocumentFlags] int,[LastModifiedTime] datetime,[ChangeLogCookie] nvarchar(256),[PropMD5] int,[ScsIndexTypeName] nvarchar(100),[ScsClientId] nvarchar(4000),[ErrorCode] int,[ErrorCount] smallint,[ErrorCount_SecurityOnly] smallint,[SecurityID] uniqueidentifier,[SDHash] varbinary(32),[ChildrenCount] int,[DisplayURL] nvarchar(4000),[ErrorDesc] nvarchar(512),[CorrelationID] uniqueidentifier,[SPItemModifiedTime] datetime,[LastFetchTime] datetime,[CrawlRequestTime] datetime,[NoIndex] bit,[ReferenceObjectID] nvarchar(4000),[EventID] bigint ) END";
		ExecuteSql(sql2, 0);
		string format = "IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF') EXEC sys.sp_refreshsqlmodule '[{0}].[{1}]'";
		string sql3 = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSCrawlQueue]') AND name = 'EventID')  BEGIN     ALTER TABLE [spsearch].[MSSCrawlQueue] ADD EventID BigInt NULL  END";
		ExecuteSql(sql3, 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlQueue_SeqID"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlQueue_BatchID"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlQueue_TransactionFlags"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlQueue_CanIgnore"), 0);
		string sql4 = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSCrawlURLLog]') AND name = 'EventID')  BEGIN     ALTER TABLE [spsearch].[MSSCrawlUrlLog] ADD EventID BigInt NULL  END";
		ExecuteSql(sql4, 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURLLog_LogTime"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURLLog_DocID"), 0);
		string sql5 = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSCrawlURL]') AND name = 'IgnoreLinks')  BEGIN     ALTER TABLE [spsearch].[MSSCrawlUrl] ADD IgnoreLinks Bit NULL  END";
		ExecuteSql(sql5, 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURL_DocID"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURL_ObjectID"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURL_ParentDocID"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURL_ReferenceDocID"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURL_ParentDocID_NotDeleted"), 0);
	}
}
