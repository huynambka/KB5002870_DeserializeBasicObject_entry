namespace Microsoft.Office.Server.Search.Analytics;

internal class TagsSqlScripts
{
	internal const string TableNameTags = "MSSTags";

	internal const string TableTypeNameTags = "MSSTagsItemsTableType_v2";

	internal const string ClusteredIndexTagsId = "IX_MSSTags_Id";

	internal const string IndexTagsUrlTenantIdHash = "IX_MSSTags_UrlTenantIdHash";

	internal const string IndexTagsPartitionBucket = "IX_MSSTags_PartitionBucket";

	internal const string SprocUpsertTagsItems = "proc_MSS_UpsertTagsItems_v2";

	internal const string CreateTableTags = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTags') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n            CREATE TABLE [dbo].[MSSTags](\r\n                [Id]        [bigint] IDENTITY(1,1),\r\n                [Url]       [nvarchar](4000) NOT NULL,\r\n                [TenantId]  [uniqueidentifier] NOT NULL,\r\n                [Data]      [varbinary] (MAX) NOT NULL,\r\n                [PartitionBucket]   [smallint] NOT NULL,\r\n                [UrlTenantIdHash] as CAST(HASHBYTES('SHA1',[Url] + CAST([TenantId] as NVARCHAR(36))) as VARBINARY(20))\r\n            ) ON [PRIMARY]\r\n            END\r\n            ";

	internal const string CreateTableTypeTags = "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE Name='MSSTagsItemsTableType_v2')\r\n            BEGIN\r\n            CREATE TYPE [dbo].[MSSTagsItemsTableType_v2] AS TABLE \r\n            (\r\n                [Url]       [nvarchar](4000) NOT NULL,\r\n                [TenantId]  [uniqueidentifier] NOT NULL,\r\n                [Data]      [varbinary] (MAX) NULL,\r\n                [PartitionBucket]   [smallint] NOT NULL\r\n            )\r\n            END\r\n            ";

	internal const string CreateUpsertTagsItemsSproc = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_UpsertTagsItems_v2') AND type = 'P')\r\n            exec('\r\n                CREATE PROCEDURE [dbo].[proc_MSS_UpsertTagsItems_v2](\r\n                    @Items [dbo].[MSSTagsItemsTableType_v2] READONLY)\r\n                AS\r\n                BEGIN\r\n                    SET NOCOUNT ON\r\n                    MERGE INTO [dbo].[MSSTags] as Target\r\n                    USING @Items as Source\r\n                    ON  Target.UrlTenantIdHash = (CONVERT([varbinary](20),hashbytes(''SHA1'',Source.Url+CONVERT([nvarchar](36),Source.TenantId)))) AND\r\n                        Target.Url = Source.Url AND\r\n                        Target.TenantId = Source.TenantId\r\n                    WHEN MATCHED AND Source.Data IS NULL THEN\r\n                    DELETE\r\n                    WHEN MATCHED AND Source.Data IS NOT NULL THEN\r\n                    UPDATE SET Target.Data = Source.Data,\r\n                               Target.PartitionBucket = Source.PartitionBucket\r\n                    WHEN NOT MATCHED AND Source.Data IS NOT NULL THEN\r\n                    INSERT (Url, TenantId, Data, PartitionBucket)\r\n                    VALUES (Source.Url, Source.TenantId, Source.Data, Source.PartitionBucket);\r\n                END\r\n            ')";

	internal static string IfIndexNotExistThen(string indexName, string query)
	{
		return "\r\n            IF NOT EXISTS (SELECT Name FROM sysindexes WHERE Name = '" + indexName + "')\r\n            BEGIN\r\n\t\t\t" + query + "\r\n            END\r\n            ";
	}

	internal static string CreateClusteredIndexOnTagsId(string tableName)
	{
		return "\r\n            CREATE CLUSTERED INDEX [IX_MSSTags_Id] ON [dbo].[" + tableName + "]\r\n            (\r\n                [Id]\r\n            ) ON [PRIMARY]\r\n            ";
	}

	internal static string CreateIndexOnTagsUrlTenantIdHash(string tableName)
	{
		return "\r\n            CREATE NONCLUSTERED INDEX [IX_MSSTags_UrlTenantIdHash] ON [dbo].[" + tableName + "]\r\n            (\r\n                [UrlTenantIdHash]\r\n            ) ON [PRIMARY]\r\n            ";
	}

	internal static string CreateIndexOnTagsPartitionBucket(string tableName)
	{
		return "\r\n            CREATE NONCLUSTERED INDEX [IX_MSSTags_PartitionBucket] ON [dbo].[" + tableName + "]\r\n            (\r\n                [PartitionBucket]\r\n            ) ON [PRIMARY]\r\n            ";
	}
}
