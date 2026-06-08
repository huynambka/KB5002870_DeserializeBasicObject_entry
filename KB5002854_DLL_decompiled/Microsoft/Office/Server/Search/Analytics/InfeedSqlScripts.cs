namespace Microsoft.Office.Server.Search.Analytics;

internal class InfeedSqlScripts
{
	internal const string TableNameInfeed = "MSSInfeed";

	internal const string TableTypeNameInfeed = "MSSInfeedTableType";

	internal const string ClusteredIndexInfeedId = "IX_MSSInfeed_Id";

	internal const string IndexInfeedTimestamp = "IX_MSSInfeed_Timestamp";

	internal const string IndexInfeedTenantActor = "IX_MSSInfeed_TenantActor";

	internal const string IndexInfeedPartitionBucket = "IX_MSSInfeed_PartitionBucket";

	internal const string SprocUpsertInfeedEntries = "proc_MSS_UpsertInfeedEntries";

	internal const string IncreaseActorFieldLength = "\r\n            IF EXISTS \r\n            (SELECT TOP 1 1 FROM [INFORMATION_SCHEMA].[COLUMNS] WHERE TABLE_NAME='MSSInfeed' AND COLUMN_NAME='Actor' AND CHARACTER_MAXIMUM_LENGTH < 256)\r\n            BEGIN\r\n                IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSInfeed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                BEGIN\r\n                    ALTER TABLE [dbo].[MSSInfeed] ALTER COLUMN [Actor] nvarchar(256) NOT NULL\r\n                END\r\n                IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_UpsertInfeedEntries') AND type = 'P')\r\n                BEGIN\r\n                    DROP PROCEDURE [dbo].[proc_MSS_UpsertInfeedEntries]\r\n                END\r\n                IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE Name='MSSInfeedTableType')\r\n                BEGIN\r\n                    DROP TYPE [dbo].[MSSInfeedTableType]\r\n                END\r\n            END\r\n            ";

	internal const string CreateTableInfeed = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSInfeed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n            CREATE TABLE [dbo].[MSSInfeed](\r\n                [Id]                [bigint] IDENTITY(1,1),\r\n                [TenantId]          [uniqueidentifier] NOT NULL,\r\n                [Actor]             [nvarchar](256) NOT NULL,\r\n                [Timestamp]         [datetime2](7) NOT NULL DEFAULT(getdate()),\r\n                [PartitionBucket]   [smallint] NOT NULL,\r\n                [Data]              [varbinary](max) NOT NULL\r\n            ) ON [PRIMARY]\r\n            END\r\n            ";

	internal const string CreateTableTypeInfeed = "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE Name='MSSInfeedTableType')\r\n            BEGIN\r\n            CREATE TYPE [dbo].[MSSInfeedTableType] AS TABLE \r\n            (\r\n                [Id]                [bigint] NOT NULL,\r\n                [TenantId]          [uniqueidentifier] NOT NULL,\r\n                [Actor]             [nvarchar](256) NOT NULL,\r\n                [Timestamp]         [datetime2](7) NOT NULL,\r\n                [PartitionBucket]   [smallint] NOT NULL,\r\n                [Data]              [varbinary](max) NOT NULL\r\n            )\r\n            END\r\n            ";

	internal const string InfeedTableExists = "\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSInfeed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            SELECT 1\r\n            ELSE\r\n            SELECT 0\r\n            ";

	internal const string PurgeExpiredEntries = "\r\n            DELETE FROM [dbo].[MSSInfeed]\r\n            WHERE Timestamp < @ExpireTime\r\n            ";

	internal const string InfeedUpsertInfeedEntriesSproc = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_UpsertInfeedEntries') AND type = 'P')\r\n            exec('\r\n                CREATE PROCEDURE [dbo].[proc_MSS_UpsertInfeedEntries](\r\n                    @InfeedEntries [dbo].[MSSInfeedTableType] READONLY)\r\n                AS\r\n                BEGIN\r\n                    DECLARE @Now datetime2\r\n                    SET NOCOUNT ON\r\n                    SET @Now = GETUTCDATE()\r\n                    MERGE INTO [dbo].[MSSInfeed] as Target\r\n                    USING @InfeedEntries as Source\r\n                    ON  Target.TenantId = Source.TenantId AND\r\n                        Target.Actor = Source.Actor\r\n                    WHEN MATCHED THEN\r\n                    UPDATE SET  Target.Timestamp = @Now,\r\n                        Target.Data = Source.Data\r\n                    WHEN NOT MATCHED THEN\r\n                    INSERT (TenantId, Actor, Timestamp, PartitionBucket, Data)\r\n                    VALUES (Source.TenantId, Source.Actor, @Now, Source.PartitionBucket, Source.Data);\r\n                END\r\n            ')";

	internal static string IfIndexNotExistThen(string indexName, string query)
	{
		return "\r\n            IF NOT EXISTS (SELECT Name FROM sysindexes WHERE Name = '" + indexName + "')\r\n            BEGIN\r\n\t\t\t" + query + "\r\n            END\r\n            ";
	}

	internal static string CreateClusteredIndexOnInfeedId(string tableName)
	{
		return "\r\n            CREATE CLUSTERED INDEX [IX_MSSInfeed_Id] ON [dbo].[" + tableName + "]\r\n            (\r\n                [Id]\r\n            ) ON [PRIMARY]\r\n            ";
	}

	internal static string CreateIndexOnInfeedTimestamp(string tableName)
	{
		return "\r\n            CREATE NONCLUSTERED INDEX [IX_MSSInfeed_Timestamp] ON [dbo].[" + tableName + "]\r\n            (\r\n                [Timestamp]\r\n            ) ON [PRIMARY]\r\n            ";
	}

	internal static string CreateIndexOnInfeedTenantActor(string tableName)
	{
		return "\r\n            CREATE NONCLUSTERED INDEX [IX_MSSInfeed_TenantActor] ON [dbo].[" + tableName + "]\r\n            (\r\n                [TenantId],\r\n                [Actor]\r\n            ) ON [PRIMARY]\r\n            ";
	}

	internal static string CreateIndexOnInfeedPartitionBucket(string tableName)
	{
		return "\r\n            CREATE NONCLUSTERED INDEX [IX_MSSInfeed_PartitionBucket] ON [dbo].[" + tableName + "]\r\n            (\r\n                [PartitionBucket]\r\n            ) ON [PRIMARY]\r\n            ";
	}
}
