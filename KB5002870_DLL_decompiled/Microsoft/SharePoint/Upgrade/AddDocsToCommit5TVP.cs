namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.23.0")]
internal class AddDocsToCommit5TVP : SPSearchDatabaseAction
{
	public override string Description => "Add DocsToCommit5 TVP";

	public override void Upgrade()
	{
		string sql = "IF NOT EXISTS (SELECT 1 FROM sys.types WHERE name = 'DocsToCommit5' AND is_table_type = 1 AND SCHEMA_ID('spsearch') = schema_id) BEGIN CREATE TYPE [spsearch].[DocsToCommit5] AS TABLE ([SeqID] bigint,[DocId] bigint,[TransactionFlags] int,[LoadTime] datetime,[DocumentFlags] int,[LastModifiedTime] datetime,[ChangeLogCookie] nvarchar(256),[PropMD5] int,[ScsIndexTypeName] nvarchar(100),[ScsClientId] nvarchar(4000),[ErrorCode] int,[ErrorCount] smallint,[ErrorCount_SecurityOnly] smallint,[SecurityID] uniqueidentifier,[SDHash] varbinary(32),[ChildrenCount] int,[DisplayURL] nvarchar(4000),[ErrorDesc] nvarchar(512),[CorrelationID] uniqueidentifier,[SPItemModifiedTime] datetime,[LastFetchTime] datetime,[CrawlRequestTime] datetime,[NoIndex] bit,[ReferenceObjectID] nvarchar(4000),[EventID] bigint,[WebID] uniqueidentifier,[ListID] uniqueidentifier,[UniqueID] uniqueidentifier,[ChangeTime] datetime) END";
		ExecuteSql(sql, 0);
	}
}
