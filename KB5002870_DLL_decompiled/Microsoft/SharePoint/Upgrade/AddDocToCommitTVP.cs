namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.6.0")]
internal class AddDocToCommitTVP : SPSearchDatabaseAction
{
	public override string Description => "Add DocToCommit2 TVP";

	public override void Upgrade()
	{
		string sql = "IF NOT EXISTS (SELECT TOP 1 1 FROM sys.types as t WHERE SCHEMA_NAME(t.schema_id) = 'spsearch' AND t.name = 'DocsToCommit2')BEGIN CREATE TYPE [spsearch].[DocsToCommit2] AS TABLE ([SeqID] bigint, [DocId] bigint, [TransactionFlags] int, [LoadTime] datetime, [DocumentFlags] int, [LastModifiedTime] datetime, [ChangeLogCookie] nvarchar(256), [PropMD5] int, [ScsIndexTypeName] nvarchar(100), [ScsClientId] nvarchar(4000), [ErrorCode] int, [ErrorCount] smallint, [ErrorCount_SecurityOnly] smallint, [SecurityID] uniqueidentifier, [SDHash] varbinary(32), [ChildrenCount] int, [DisplayURL] nvarchar(4000), [ErrorDesc] nvarchar(512), [CorrelationID] uniqueidentifier, [SPItemModifiedTime] datetime, [LastFetchTime] datetime, [CrawlRequestTime] datetime, [NoIndex] bit, [ReferenceObjectID] nvarchar(4000)) END";
		ExecuteSql(sql, 0);
	}
}
