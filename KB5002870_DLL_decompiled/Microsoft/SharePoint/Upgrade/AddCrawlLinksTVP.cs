namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.13.0")]
internal class AddCrawlLinksTVP : SPSearchDatabaseAction
{
	public override string Description => "Add CrawlLinks2 TVP";

	public override void Upgrade()
	{
		string sql = "IF NOT EXISTS (SELECT 1 FROM sys.types WHERE name = 'CrawlLinks2' AND is_table_type = 1 AND SCHEMA_ID('spsearch') = schema_id) BEGIN CREATE TYPE spsearch.CrawlLinks2 AS TABLE ([Protocol] [nvarchar](10) NOT NULL, [TenantID] [uniqueidentifier] NOT NULL, [SiteID] [uniqueidentifier] NOT NULL, [ObjectID] [nvarchar](125) NOT NULL,[ParentObjectID] [nvarchar](125) NULL, [AccessData] [nvarchar](4000) NULL, [RemoteModeHost]  [nvarchar](256) NULL, [LastModifiedTime]  [datetime] NULL,[TransactionFlags]  [int] NOT NULL, [CachedBlob] [varbinary](MAX) NULL, [DeleteReason] [tinyint], [ChangeTime] [datetime] NULL, [ChangeRetrievedTime] [datetime] NULL,[CrawlRequestTime] [datetime] NULL, [DisplayURL] [nvarchar](4000) COLLATE Latin1_General_CS_AS_KS_WS NOT NULL) END";
		ExecuteSql(sql, 0);
	}
}
