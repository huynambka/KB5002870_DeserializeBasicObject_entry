using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032CE RID: 13006
	[TargetSchemaVersion("16.0.19.0")]
	internal class AddEventIDAndIgnoreLinksToTables : SPSearchDatabaseAction
	{
		// Token: 0x17009E67 RID: 40551
		// (get) Token: 0x0601EA94 RID: 125588 RVA: 0x00A897E3 File Offset: 0x00A879E3
		public override string Description
		{
			get
			{
				return "Add EventID and IgnoreLinks to tables";
			}
		}

		// Token: 0x0601EA95 RID: 125589 RVA: 0x00A897EC File Offset: 0x00A879EC
		public override void Upgrade()
		{
			string text = "IF NOT EXISTS (SELECT 1 FROM sys.types WHERE name = 'CrawlLinks3' AND is_table_type = 1 AND SCHEMA_ID('spsearch') = schema_id) BEGIN CREATE TYPE [spsearch].[CrawlLinks3] AS TABLE ([Protocol] nvarchar(10),[TenantID] uniqueidentifier,[SiteID] uniqueidentifier,[ObjectID] nvarchar(125),[ParentObjectID] nvarchar(125),[AccessData] nvarchar(4000),[RemoteModeHost] nvarchar(256),[LastModifiedTime] datetime,[TransactionFlags] int,[CachedBlob] varbinary(max),[DeleteReason] tinyint,[ChangeTime] datetime,[ChangeRetrievedTime] datetime,[CrawlRequestTime] datetime,[DisplayURL] nvarchar(450),[EventID] bigint ) END";
			base.ExecuteSql(text, 0);
			string text2 = "IF NOT EXISTS (SELECT 1 FROM sys.types WHERE name = 'DocsToCommit3' AND is_table_type = 1 AND SCHEMA_ID('spsearch') = schema_id) BEGIN CREATE TYPE [spsearch].[DocsToCommit3] AS TABLE ([SeqID] bigint,[DocId] bigint,[TransactionFlags] int,[LoadTime] datetime,[DocumentFlags] int,[LastModifiedTime] datetime,[ChangeLogCookie] nvarchar(256),[PropMD5] int,[ScsIndexTypeName] nvarchar(100),[ScsClientId] nvarchar(4000),[ErrorCode] int,[ErrorCount] smallint,[ErrorCount_SecurityOnly] smallint,[SecurityID] uniqueidentifier,[SDHash] varbinary(32),[ChildrenCount] int,[DisplayURL] nvarchar(4000),[ErrorDesc] nvarchar(512),[CorrelationID] uniqueidentifier,[SPItemModifiedTime] datetime,[LastFetchTime] datetime,[CrawlRequestTime] datetime,[NoIndex] bit,[ReferenceObjectID] nvarchar(4000),[EventID] bigint ) END";
			base.ExecuteSql(text2, 0);
			string text3 = "IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF') EXEC sys.sp_refreshsqlmodule '[{0}].[{1}]'";
			string text4 = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSCrawlQueue]') AND name = 'EventID')  BEGIN     ALTER TABLE [spsearch].[MSSCrawlQueue] ADD EventID BigInt NULL  END";
			base.ExecuteSql(text4, 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSCrawlQueue_SeqID"), 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSCrawlQueue_BatchID"), 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSCrawlQueue_TransactionFlags"), 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSCrawlQueue_CanIgnore"), 0);
			string text5 = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSCrawlURLLog]') AND name = 'EventID')  BEGIN     ALTER TABLE [spsearch].[MSSCrawlUrlLog] ADD EventID BigInt NULL  END";
			base.ExecuteSql(text5, 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSCrawlURLLog_LogTime"), 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSCrawlURLLog_DocID"), 0);
			string text6 = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSCrawlURL]') AND name = 'IgnoreLinks')  BEGIN     ALTER TABLE [spsearch].[MSSCrawlUrl] ADD IgnoreLinks Bit NULL  END";
			base.ExecuteSql(text6, 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSCrawlURL_DocID"), 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSCrawlURL_ObjectID"), 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSCrawlURL_ParentDocID"), 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSCrawlURL_ReferenceDocID"), 0);
			base.ExecuteSql(string.Format(text3, "spsearch", "TVF_MSSCrawlURL_ParentDocID_NotDeleted"), 0);
		}
	}
}
