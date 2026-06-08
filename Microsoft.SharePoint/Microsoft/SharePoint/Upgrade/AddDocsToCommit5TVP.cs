using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032D2 RID: 13010
	[TargetSchemaVersion("16.0.23.0")]
	internal class AddDocsToCommit5TVP : SPSearchDatabaseAction
	{
		// Token: 0x17009E6C RID: 40556
		// (get) Token: 0x0601EAA0 RID: 125600 RVA: 0x00A89AC1 File Offset: 0x00A87CC1
		public override string Description
		{
			get
			{
				return "Add DocsToCommit5 TVP";
			}
		}

		// Token: 0x0601EAA1 RID: 125601 RVA: 0x00A89AC8 File Offset: 0x00A87CC8
		public override void Upgrade()
		{
			string text = "IF NOT EXISTS (SELECT 1 FROM sys.types WHERE name = 'DocsToCommit5' AND is_table_type = 1 AND SCHEMA_ID('spsearch') = schema_id) BEGIN CREATE TYPE [spsearch].[DocsToCommit5] AS TABLE ([SeqID] bigint,[DocId] bigint,[TransactionFlags] int,[LoadTime] datetime,[DocumentFlags] int,[LastModifiedTime] datetime,[ChangeLogCookie] nvarchar(256),[PropMD5] int,[ScsIndexTypeName] nvarchar(100),[ScsClientId] nvarchar(4000),[ErrorCode] int,[ErrorCount] smallint,[ErrorCount_SecurityOnly] smallint,[SecurityID] uniqueidentifier,[SDHash] varbinary(32),[ChildrenCount] int,[DisplayURL] nvarchar(4000),[ErrorDesc] nvarchar(512),[CorrelationID] uniqueidentifier,[SPItemModifiedTime] datetime,[LastFetchTime] datetime,[CrawlRequestTime] datetime,[NoIndex] bit,[ReferenceObjectID] nvarchar(4000),[EventID] bigint,[WebID] uniqueidentifier,[ListID] uniqueidentifier,[UniqueID] uniqueidentifier,[ChangeTime] datetime) END";
			base.ExecuteSql(text, 0);
		}
	}
}
