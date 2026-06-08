using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032D0 RID: 13008
	[TargetSchemaVersion("16.0.21.0")]
	internal class AddPropertiesForVroomIDs : SPSearchDatabaseAction
	{
		// Token: 0x17009E6A RID: 40554
		// (get) Token: 0x0601EA9A RID: 125594 RVA: 0x00A89964 File Offset: 0x00A87B64
		public override string Description
		{
			get
			{
				return "AddPropertiesForVroomIDs";
			}
		}

		// Token: 0x0601EA9B RID: 125595 RVA: 0x00A8996C File Offset: 0x00A87B6C
		public override void Upgrade()
		{
			string text = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSCrawlURL]') AND name = 'WebID')  BEGIN     ALTER TABLE [spsearch].[MSSCrawlUrl] ADD WebID uniqueidentifier NULL  END";
			string text2 = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSCrawlURL]') AND name = 'ListID')  BEGIN     ALTER TABLE [spsearch].[MSSCrawlUrl] ADD ListID uniqueidentifier NULL  END";
			string text3 = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSCrawlURL]') AND name = 'UniqueID')  BEGIN     ALTER TABLE [spsearch].[MSSCrawlUrl] ADD UniqueID uniqueidentifier NULL  END";
			string text4 = "IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF') EXEC sys.sp_refreshsqlmodule '[{0}].[{1}]'";
			base.ExecuteSql(text, 0);
			base.ExecuteSql(text2, 0);
			base.ExecuteSql(text3, 0);
			string text5 = "IF NOT EXISTS (SELECT 1 FROM sys.types WHERE name = 'DocsToCommit4' AND is_table_type = 1 AND SCHEMA_ID('spsearch') = schema_id) BEGIN CREATE TYPE [spsearch].[DocsToCommit4] AS TABLE ([SeqID] bigint,[DocId] bigint,[TransactionFlags] int,[LoadTime] datetime,[DocumentFlags] int,[LastModifiedTime] datetime,[ChangeLogCookie] nvarchar(256),[PropMD5] int,[ScsIndexTypeName] nvarchar(100),[ScsClientId] nvarchar(4000),[ErrorCode] int,[ErrorCount] smallint,[ErrorCount_SecurityOnly] smallint,[SecurityID] uniqueidentifier,[SDHash] varbinary(32),[ChildrenCount] int,[DisplayURL] nvarchar(4000),[ErrorDesc] nvarchar(512),[CorrelationID] uniqueidentifier,[SPItemModifiedTime] datetime,[LastFetchTime] datetime,[CrawlRequestTime] datetime,[NoIndex] bit,[ReferenceObjectID] nvarchar(4000),[EventID] bigint,[WebID] uniqueidentifier,[ListID] uniqueidentifier,[UniqueID] uniqueidentifier) END";
			base.ExecuteSql(text5, 0);
			base.ExecuteSql(string.Format(text4, "spsearch", "TVF_MSSCrawlURL_DocID"), 0);
			base.ExecuteSql(string.Format(text4, "spsearch", "TVF_MSSCrawlURL_ObjectID"), 0);
			base.ExecuteSql(string.Format(text4, "spsearch", "TVF_MSSCrawlURL_ParentDocID"), 0);
			base.ExecuteSql(string.Format(text4, "spsearch", "TVF_MSSCrawlURL_ReferenceDocID"), 0);
			base.ExecuteSql(string.Format(text4, "spsearch", "TVF_MSSCrawlURL_ParentDocID_NotDeleted"), 0);
		}
	}
}
