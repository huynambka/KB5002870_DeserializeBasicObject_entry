using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032C2 RID: 12994
	[TargetSchemaVersion("16.0.6.0")]
	internal class AddDocToCommitTVP : SPSearchDatabaseAction
	{
		// Token: 0x17009E55 RID: 40533
		// (get) Token: 0x0601EA70 RID: 125552 RVA: 0x00A895D4 File Offset: 0x00A877D4
		public override string Description
		{
			get
			{
				return "Add DocToCommit2 TVP";
			}
		}

		// Token: 0x0601EA71 RID: 125553 RVA: 0x00A895DC File Offset: 0x00A877DC
		public override void Upgrade()
		{
			string text = "IF NOT EXISTS (SELECT TOP 1 1 FROM sys.types as t WHERE SCHEMA_NAME(t.schema_id) = 'spsearch' AND t.name = 'DocsToCommit2')BEGIN CREATE TYPE [spsearch].[DocsToCommit2] AS TABLE ([SeqID] bigint, [DocId] bigint, [TransactionFlags] int, [LoadTime] datetime, [DocumentFlags] int, [LastModifiedTime] datetime, [ChangeLogCookie] nvarchar(256), [PropMD5] int, [ScsIndexTypeName] nvarchar(100), [ScsClientId] nvarchar(4000), [ErrorCode] int, [ErrorCount] smallint, [ErrorCount_SecurityOnly] smallint, [SecurityID] uniqueidentifier, [SDHash] varbinary(32), [ChildrenCount] int, [DisplayURL] nvarchar(4000), [ErrorDesc] nvarchar(512), [CorrelationID] uniqueidentifier, [SPItemModifiedTime] datetime, [LastFetchTime] datetime, [CrawlRequestTime] datetime, [NoIndex] bit, [ReferenceObjectID] nvarchar(4000)) END";
			base.ExecuteSql(text, 0);
		}
	}
}
