namespace Microsoft.Office.Server.Search.Analytics;

internal class FollowsSqlScripts
{
	internal const string TableNameFollows = "MSSFollows";

	internal const string TableTypeNameFollows = "MSSFollowsItemsTableType_v2";

	internal const string ClusteredIndexFollowsId = "IX_MSSFollows_Id";

	internal const string IndexFollowsTenantIdActor = "IX_MSSFollows_TenantIdActor";

	internal const string IndexFollowsPartitionBucket = "IX_MSSFollows_PartitionBucket";

	internal const string SprocUpsertFollowsItems = "proc_MSS_UpsertFollowsItems_v2";

	internal const string IncreaseActorFieldLength = "\r\n            IF EXISTS \r\n            (SELECT TOP 1 1 FROM [INFORMATION_SCHEMA].[COLUMNS] WHERE TABLE_NAME='MSSFollows' AND COLUMN_NAME='Actor' AND CHARACTER_MAXIMUM_LENGTH < 256)\r\n            BEGIN\r\n                IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSFollows') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                BEGIN\r\n                    ALTER TABLE [dbo].[MSSFollows] ALTER COLUMN [Actor] nvarchar(256) NOT NULL\r\n                END\r\n            END\r\n            ";

	internal const string CreateTableFollows = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSFollows') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n            CREATE TABLE [dbo].[MSSFollows](\r\n                [Id]        [bigint] IDENTITY(1,1),\r\n                [Actor]     [nvarchar](256) NOT NULL,\r\n                [TenantId]  [uniqueidentifier] NOT NULL,\r\n                [Data]      [varbinary] (MAX) NOT NULL,\r\n                [PartitionBucket]   [smallint] NOT NULL\r\n            ) ON [PRIMARY]\r\n            END\r\n            ";

	internal const string CreateTableTypeFollows = "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE Name='MSSFollowsItemsTableType_v2')\r\n            BEGIN\r\n            CREATE TYPE [dbo].[MSSFollowsItemsTableType_v2] AS TABLE \r\n            (\r\n                [Actor]       [nvarchar](4000) NOT NULL,\r\n                [TenantId]  [uniqueidentifier] NOT NULL,\r\n                [Data]      [varbinary] (MAX) NULL,\r\n                [PartitionBucket]   [smallint] NOT NULL\r\n            )\r\n            END\r\n            ";

	internal const string CreateUpsertFollowsItemsSproc = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_UpsertFollowsItems_v2') AND type = 'P')\r\n            exec('\r\n                CREATE PROCEDURE [dbo].[proc_MSS_UpsertFollowsItems_v2](\r\n                    @Items [dbo].[MSSFollowsItemsTableType_v2] READONLY)\r\n                AS\r\n                BEGIN\r\n                    SET NOCOUNT ON\r\n                    MERGE INTO [dbo].[MSSFollows] as Target\r\n                    USING @Items as Source\r\n                    ON Target.Actor = Source.Actor AND\r\n                       Target.TenantId = Source.TenantId\r\n                    WHEN MATCHED AND Source.Data IS NULL THEN\r\n                    DELETE\r\n                    WHEN MATCHED AND Source.Data IS NOT NULL THEN\r\n                    UPDATE SET Target.Data = Source.Data,\r\n                               Target.PartitionBucket = Source.PartitionBucket\r\n                    WHEN NOT MATCHED AND Source.Data IS NOT NULL THEN\r\n                    INSERT (Actor, TenantId, Data, PartitionBucket)\r\n                    VALUES (Source.Actor, Source.TenantId, Source.Data, Source.PartitionBucket);\r\n                END\r\n            ')";

	internal static string IfIndexNotExistThen(string indexName, string query)
	{
		return "\r\n            IF NOT EXISTS (SELECT Name FROM sysindexes WHERE Name = '" + indexName + "')\r\n            BEGIN\r\n\t\t\t" + query + "\r\n            END\r\n            ";
	}

	internal static string CreateClusteredIndexOnFollowsId(string tableName)
	{
		return "\r\n            CREATE CLUSTERED INDEX [IX_MSSFollows_Id] ON [dbo].[" + tableName + "]\r\n            (\r\n                [Id]\r\n            ) ON [PRIMARY]\r\n            ";
	}

	internal static string CreateIndexOnFollowsTenantIdActor(string tableName)
	{
		return "\r\n            CREATE NONCLUSTERED INDEX [IX_MSSFollows_TenantIdActor] ON [dbo].[" + tableName + "]\r\n            (\r\n                [TenantId],\r\n                [Actor]\r\n            ) ON [PRIMARY]\r\n            ";
	}

	internal static string CreateIndexOnFollowsPartitionBucket(string tableName)
	{
		return "\r\n            CREATE NONCLUSTERED INDEX [IX_MSSFollows_PartitionBucket] ON [dbo].[" + tableName + "]\r\n            (\r\n                [PartitionBucket]\r\n            ) ON [PRIMARY]\r\n            ";
	}
}
