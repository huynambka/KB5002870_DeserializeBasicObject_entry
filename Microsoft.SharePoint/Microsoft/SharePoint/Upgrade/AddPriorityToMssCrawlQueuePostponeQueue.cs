using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032D3 RID: 13011
	[TargetSchemaVersion("16.0.24.0")]
	internal class AddPriorityToMssCrawlQueuePostponeQueue : SPSearchDatabaseAction
	{
		// Token: 0x17009E6D RID: 40557
		// (get) Token: 0x0601EAA3 RID: 125603 RVA: 0x00A89AEB File Offset: 0x00A87CEB
		public override string Description
		{
			get
			{
				return "Add Priority to MssCrawlQueue and MssPostponedQueue ";
			}
		}

		// Token: 0x0601EAA4 RID: 125604 RVA: 0x00A89AF4 File Offset: 0x00A87CF4
		public override void Upgrade()
		{
			string text = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MssCrawlQueue]') AND name = 'Priority')  BEGIN     ALTER TABLE [spsearch].[MSSCrawlQueue] ADD Priority TINYINT NULL  END";
			string text2 = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MssPostponedQueue]') AND name = 'Priority')  BEGIN     ALTER TABLE [spsearch].[MSSPostponedQueue] ADD Priority TINYINT NULL END";
			string text3 = "IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF') EXEC sys.sp_refreshsqlmodule '[{0}].[{1}]'";
			base.ExecuteSql(text, 0);
			base.ExecuteSql(text2, 0);
			string text4 = "IF NOT EXISTS (SELECT 1 FROM sys.types WHERE name = 'DocsToCommit6' AND is_table_type = 1 AND SCHEMA_ID('spsearch') = schema_id) BEGIN CREATE TYPE [spsearch].[DocsToCommit6] AS TABLE ([SeqID] bigint,[DocId] bigint,[TransactionFlags] int,[LoadTime] datetime,[DocumentFlags] int,[LastModifiedTime] datetime,[ChangeLogCookie] nvarchar(256),[PropMD5] int,[ScsIndexTypeName] nvarchar(100),[ScsClientId] nvarchar(4000),[ErrorCode] int,[ErrorCount] smallint,[ErrorCount_SecurityOnly] smallint,[SecurityID] uniqueidentifier,[SDHash] varbinary(32),[ChildrenCount] int,[DisplayURL] nvarchar(4000),[ErrorDesc] nvarchar(512),[CorrelationID] uniqueidentifier,[SPItemModifiedTime] datetime,[LastFetchTime] datetime,[CrawlRequestTime] datetime,[NoIndex] bit,[ReferenceObjectID] nvarchar(4000),[EventID] bigint,[WebID] uniqueidentifier,[ListID] uniqueidentifier,[UniqueID] uniqueidentifier,[ChangeTime] datetime,[Priority] tinyint) END";
			base.ExecuteSql(text4, 0);
			string text5 = "IF NOT EXISTS (SELECT TOP 1 1 FROM sys.types as t WHERE SCHEMA_NAME(t.schema_id) = 'spsearch' AND t.name = 'GuidArray')BEGIN CREATE TYPE [spsearch].[GuidArray] AS TABLE ([TenantID] uniqueidentifier ) END";
			base.ExecuteSql(text5, 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSCrawlQueue_SeqID"), 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSCrawlQueue_BatchID"), 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSCrawlQueue_TransactionFlags"), 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSCrawlQueue_CanIgnore"), 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSPostponedQueue_ProcessTime_Top1000"), 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSPostponedQueue_DocID"), 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSPostponedQueue_ProcessTime"), 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSPostponedQueue_CanIgnore"), 0);
		}
	}
}
