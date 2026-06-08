using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032C9 RID: 13001
	[TargetSchemaVersion("16.0.13.0")]
	internal class AddCrawlLinksTVP : SPSearchDatabaseAction
	{
		// Token: 0x17009E62 RID: 40546
		// (get) Token: 0x0601EA85 RID: 125573 RVA: 0x00A89683 File Offset: 0x00A87883
		public override string Description
		{
			get
			{
				return "Add CrawlLinks2 TVP";
			}
		}

		// Token: 0x0601EA86 RID: 125574 RVA: 0x00A8968C File Offset: 0x00A8788C
		public override void Upgrade()
		{
			string text = "IF NOT EXISTS (SELECT 1 FROM sys.types WHERE name = 'CrawlLinks2' AND is_table_type = 1 AND SCHEMA_ID('spsearch') = schema_id) BEGIN CREATE TYPE spsearch.CrawlLinks2 AS TABLE ([Protocol] [nvarchar](10) NOT NULL, [TenantID] [uniqueidentifier] NOT NULL, [SiteID] [uniqueidentifier] NOT NULL, [ObjectID] [nvarchar](125) NOT NULL,[ParentObjectID] [nvarchar](125) NULL, [AccessData] [nvarchar](4000) NULL, [RemoteModeHost]  [nvarchar](256) NULL, [LastModifiedTime]  [datetime] NULL,[TransactionFlags]  [int] NOT NULL, [CachedBlob] [varbinary](MAX) NULL, [DeleteReason] [tinyint], [ChangeTime] [datetime] NULL, [ChangeRetrievedTime] [datetime] NULL,[CrawlRequestTime] [datetime] NULL, [DisplayURL] [nvarchar](4000) COLLATE Latin1_General_CS_AS_KS_WS NOT NULL) END";
			base.ExecuteSql(text, 0);
		}
	}
}
