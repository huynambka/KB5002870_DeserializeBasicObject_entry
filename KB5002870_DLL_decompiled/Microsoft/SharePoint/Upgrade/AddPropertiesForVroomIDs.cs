namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.21.0")]
internal class AddPropertiesForVroomIDs : SPSearchDatabaseAction
{
	public override string Description => "AddPropertiesForVroomIDs";

	public override void Upgrade()
	{
		string sql = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSCrawlURL]') AND name = 'WebID')  BEGIN     ALTER TABLE [spsearch].[MSSCrawlUrl] ADD WebID uniqueidentifier NULL  END";
		string sql2 = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSCrawlURL]') AND name = 'ListID')  BEGIN     ALTER TABLE [spsearch].[MSSCrawlUrl] ADD ListID uniqueidentifier NULL  END";
		string sql3 = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSCrawlURL]') AND name = 'UniqueID')  BEGIN     ALTER TABLE [spsearch].[MSSCrawlUrl] ADD UniqueID uniqueidentifier NULL  END";
		string format = "IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF') EXEC sys.sp_refreshsqlmodule '[{0}].[{1}]'";
		ExecuteSql(sql, 0);
		ExecuteSql(sql2, 0);
		ExecuteSql(sql3, 0);
		string sql4 = "IF NOT EXISTS (SELECT 1 FROM sys.types WHERE name = 'DocsToCommit4' AND is_table_type = 1 AND SCHEMA_ID('spsearch') = schema_id) BEGIN CREATE TYPE [spsearch].[DocsToCommit4] AS TABLE ([SeqID] bigint,[DocId] bigint,[TransactionFlags] int,[LoadTime] datetime,[DocumentFlags] int,[LastModifiedTime] datetime,[ChangeLogCookie] nvarchar(256),[PropMD5] int,[ScsIndexTypeName] nvarchar(100),[ScsClientId] nvarchar(4000),[ErrorCode] int,[ErrorCount] smallint,[ErrorCount_SecurityOnly] smallint,[SecurityID] uniqueidentifier,[SDHash] varbinary(32),[ChildrenCount] int,[DisplayURL] nvarchar(4000),[ErrorDesc] nvarchar(512),[CorrelationID] uniqueidentifier,[SPItemModifiedTime] datetime,[LastFetchTime] datetime,[CrawlRequestTime] datetime,[NoIndex] bit,[ReferenceObjectID] nvarchar(4000),[EventID] bigint,[WebID] uniqueidentifier,[ListID] uniqueidentifier,[UniqueID] uniqueidentifier) END";
		ExecuteSql(sql4, 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURL_DocID"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURL_ObjectID"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURL_ParentDocID"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURL_ReferenceDocID"), 0);
		ExecuteSql(string.Format(format, "spsearch", "TVF_MSSCrawlURL_ParentDocID_NotDeleted"), 0);
	}
}
