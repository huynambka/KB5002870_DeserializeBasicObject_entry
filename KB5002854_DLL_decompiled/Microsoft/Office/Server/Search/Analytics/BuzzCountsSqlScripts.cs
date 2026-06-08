namespace Microsoft.Office.Server.Search.Analytics;

internal class BuzzCountsSqlScripts
{
	internal const string TableNameBuzzCounts = "MSSBuzzCounts";

	internal const string TableTypeNameBuzzCounts = "MSSBuzzCountsItemsTableType";

	internal const string ClusteredIndexBuzzCountsId = "IX_MSSBuzzCounts_Id";

	internal const string IndexBuzzCountsTimestamp = "IX_MSSBuzzCounts_Timestamp";

	internal const string IndexBuzzCountsUrlTenantIdHash = "IX_MSSBuzzCounts_UrlTenantIdHash";

	internal const string IndexBuzzCountsPartitionBucket = "IX_MSSBuzzCounts_PartitionBucket";

	internal const string SprocUpsertBuzzCountsItems = "proc_MSS_UpsertBuzzCountsItems";

	internal const string CreateTableBuzzCounts = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSBuzzCounts') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n            CREATE TABLE [dbo].[MSSBuzzCounts](\r\n                [Id]        [bigint] IDENTITY(1,1),\r\n                [Url]       [nvarchar](4000) NOT NULL,\r\n                [TenantId]  [uniqueidentifier] NOT NULL,\r\n                [Views]     [bigint] NOT NULL,\r\n                [Likes]     [bigint] NOT NULL,\r\n                [Comments]  [bigint] NOT NULL,\r\n                [Timestamp] [datetime2] (7) NOT NULL,\r\n                [Tags]      [varbinary] (MAX),\r\n                [PartialUpdateHash] [int] NULL,\r\n                [PartitionBucket]   [smallint] NOT NULL,\r\n                [UrlTenantIdHash] as CAST(HASHBYTES('SHA1',[Url] + CAST([TenantId] as NVARCHAR(36))) as VARBINARY(20))\r\n            ) ON [PRIMARY]\r\n            END\r\n            ";

	internal const string CreateTableTypeBuzzCounts = "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE Name='MSSBuzzCountsItemsTableType')\r\n            BEGIN\r\n            CREATE TYPE [dbo].[MSSBuzzCountsItemsTableType] AS TABLE \r\n            (\r\n                [Id]        [bigint] NOT NULL,\r\n                [Url]       [nvarchar](4000) NOT NULL,\r\n                [TenantId]  [uniqueidentifier] NOT NULL,\r\n                [Views]     [bigint] NOT NULL,\r\n                [Likes]     [bigint] NOT NULL,\r\n                [Comments]  [bigint] NOT NULL,\r\n                [Timestamp] [datetime2] (7) NOT NULL,\r\n                [Tags]      [varbinary] (MAX),\r\n                [PartialUpdateHash] [int] NULL,\r\n                [PartitionBucket]   [smallint] NOT NULL,\r\n                [UrlTenantIdHash] [varbinary] (20) NULL\r\n            )\r\n            END\r\n            ";

	internal const string BuzzCountsTableExists = "\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSBuzzCounts') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            SELECT 1\r\n            ELSE\r\n            SELECT 0\r\n            ";

	internal const string BuzzCountsUpsertBuzzCountsItemsSproc = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_UpsertBuzzCountsItems') AND type = 'P')\r\n            exec('\r\n                CREATE PROCEDURE [dbo].[proc_MSS_UpsertBuzzCountsItems](\r\n                    @BuzzCountsItems [dbo].[MSSBuzzCountsItemsTableType] READONLY)\r\n                AS\r\n                BEGIN\r\n                    SET NOCOUNT ON\r\n                    MERGE INTO [dbo].[MSSBuzzCounts] as Target\r\n                    USING @BuzzCountsItems as Source\r\n                    ON  Target.UrlTenantIdHash = (CONVERT([varbinary](20),hashbytes(''SHA1'',Source.Url+CONVERT([nvarchar](36),Source.TenantId)))) AND\r\n                        Target.Url = Source.Url AND\r\n                        Target.TenantId = Source.TenantId\r\n                    WHEN MATCHED THEN\r\n                    UPDATE SET Target.Views = Source.Views,\r\n                               Target.Likes = Source.Likes,\r\n                               Target.Comments = Source.Comments,\r\n                               Target.Timestamp = Source.Timestamp,\r\n                               Target.Tags = Source.Tags,\r\n                               Target.PartialUpdateHash = Source.PartialUpdateHash\r\n                    WHEN NOT MATCHED THEN\r\n                    INSERT (Url, TenantId, Views, Likes, Comments, Timestamp, Tags, PartialUpdateHash, PartitionBucket)\r\n                    VALUES (Source.Url, Source.TenantId, Source.Views, Source.Likes, Source.Comments, Source.Timestamp, Source.Tags, Source.PartialUpdateHash, Source.PartitionBucket);\r\n                END\r\n            ')";

	internal static string IfIndexNotExistThen(string indexName, string query)
	{
		return "\r\n            IF NOT EXISTS (SELECT Name FROM sysindexes WHERE Name = '" + indexName + "')\r\n            BEGIN\r\n\t\t\t" + query + "\r\n            END\r\n            ";
	}

	internal static string CreateClusteredIndexOnBuzzCountsId(string tableName)
	{
		return "\r\n            CREATE CLUSTERED INDEX [IX_MSSBuzzCounts_Id] ON [dbo].[" + tableName + "]\r\n            (\r\n                [Id]\r\n            ) ON [PRIMARY]\r\n            ";
	}

	internal static string CreateIndexOnBuzzCountsTimestamp(string tableName)
	{
		return "\r\n            CREATE NONCLUSTERED INDEX [IX_MSSBuzzCounts_Timestamp] ON [dbo].[" + tableName + "]\r\n            (\r\n                [Timestamp]\r\n            ) ON [PRIMARY]\r\n            ";
	}

	internal static string CreateIndexOnBuzzCountsUrlTenantIdHash(string tableName)
	{
		return "\r\n            CREATE NONCLUSTERED INDEX [IX_MSSBuzzCounts_UrlTenantIdHash] ON [dbo].[" + tableName + "]\r\n            (\r\n                [UrlTenantIdHash]\r\n            ) ON [PRIMARY]\r\n            ";
	}

	internal static string CreateIndexOnBuzzCountsPartitionBucket(string tableName)
	{
		return "\r\n            CREATE NONCLUSTERED INDEX [IX_MSSBuzzCounts_PartitionBucket] ON [dbo].[" + tableName + "]\r\n            (\r\n                [PartitionBucket]\r\n            ) ON [PRIMARY]\r\n            ";
	}
}
