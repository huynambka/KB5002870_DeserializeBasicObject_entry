using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Analytics.SignalStore;

namespace Microsoft.Office.Server.Search.Analytics;

internal class InfeedTableAndSprocsHelper
{
	private IEnumerable<ISignalStorePartition> LinksStores { get; set; }

	public InfeedTableAndSprocsHelper(IEnumerable<ISignalStorePartition> linksStores)
	{
		LinksStores = linksStores;
	}

	internal void CreateInfeedTablesAndSprocs()
	{
		foreach (ISignalStorePartition linksStore in LinksStores)
		{
			TryCreateSignalStoreSqlObj(linksStore, "MSSInfeed", "\r\n            IF EXISTS \r\n            (SELECT TOP 1 1 FROM [INFORMATION_SCHEMA].[COLUMNS] WHERE TABLE_NAME='MSSInfeed' AND COLUMN_NAME='Actor' AND CHARACTER_MAXIMUM_LENGTH < 256)\r\n            BEGIN\r\n                IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSInfeed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                BEGIN\r\n                    ALTER TABLE [dbo].[MSSInfeed] ALTER COLUMN [Actor] nvarchar(256) NOT NULL\r\n                END\r\n                IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_UpsertInfeedEntries') AND type = 'P')\r\n                BEGIN\r\n                    DROP PROCEDURE [dbo].[proc_MSS_UpsertInfeedEntries]\r\n                END\r\n                IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE Name='MSSInfeedTableType')\r\n                BEGIN\r\n                    DROP TYPE [dbo].[MSSInfeedTableType]\r\n                END\r\n            END\r\n            ");
			TryCreateSignalStoreSqlObj(linksStore, "MSSInfeed", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSInfeed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n            CREATE TABLE [dbo].[MSSInfeed](\r\n                [Id]                [bigint] IDENTITY(1,1),\r\n                [TenantId]          [uniqueidentifier] NOT NULL,\r\n                [Actor]             [nvarchar](256) NOT NULL,\r\n                [Timestamp]         [datetime2](7) NOT NULL DEFAULT(getdate()),\r\n                [PartitionBucket]   [smallint] NOT NULL,\r\n                [Data]              [varbinary](max) NOT NULL\r\n            ) ON [PRIMARY]\r\n            END\r\n            ");
			TryCreateSignalStoreSqlObj(linksStore, "MSSInfeedTableType", "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE Name='MSSInfeedTableType')\r\n            BEGIN\r\n            CREATE TYPE [dbo].[MSSInfeedTableType] AS TABLE \r\n            (\r\n                [Id]                [bigint] NOT NULL,\r\n                [TenantId]          [uniqueidentifier] NOT NULL,\r\n                [Actor]             [nvarchar](256) NOT NULL,\r\n                [Timestamp]         [datetime2](7) NOT NULL,\r\n                [PartitionBucket]   [smallint] NOT NULL,\r\n                [Data]              [varbinary](max) NOT NULL\r\n            )\r\n            END\r\n            ");
			TryCreateSignalStoreSqlObj(linksStore, "IX_MSSInfeed_Id", InfeedSqlScripts.IfIndexNotExistThen("IX_MSSInfeed_Id", InfeedSqlScripts.CreateClusteredIndexOnInfeedId("MSSInfeed")));
			TryCreateSignalStoreSqlObj(linksStore, "IX_MSSInfeed_Timestamp", InfeedSqlScripts.IfIndexNotExistThen("IX_MSSInfeed_Timestamp", InfeedSqlScripts.CreateIndexOnInfeedTimestamp("MSSInfeed")));
			TryCreateSignalStoreSqlObj(linksStore, "IX_MSSInfeed_TenantActor", InfeedSqlScripts.IfIndexNotExistThen("IX_MSSInfeed_TenantActor", InfeedSqlScripts.CreateIndexOnInfeedTenantActor("MSSInfeed")));
			TryCreateSignalStoreSqlObj(linksStore, "IX_MSSInfeed_PartitionBucket", InfeedSqlScripts.IfIndexNotExistThen("IX_MSSInfeed_PartitionBucket", InfeedSqlScripts.CreateIndexOnInfeedPartitionBucket("MSSInfeed")));
			TryCreateSignalStoreSqlObj(linksStore, "proc_MSS_UpsertInfeedEntries", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_UpsertInfeedEntries') AND type = 'P')\r\n            exec('\r\n                CREATE PROCEDURE [dbo].[proc_MSS_UpsertInfeedEntries](\r\n                    @InfeedEntries [dbo].[MSSInfeedTableType] READONLY)\r\n                AS\r\n                BEGIN\r\n                    DECLARE @Now datetime2\r\n                    SET NOCOUNT ON\r\n                    SET @Now = GETUTCDATE()\r\n                    MERGE INTO [dbo].[MSSInfeed] as Target\r\n                    USING @InfeedEntries as Source\r\n                    ON  Target.TenantId = Source.TenantId AND\r\n                        Target.Actor = Source.Actor\r\n                    WHEN MATCHED THEN\r\n                    UPDATE SET  Target.Timestamp = @Now,\r\n                        Target.Data = Source.Data\r\n                    WHEN NOT MATCHED THEN\r\n                    INSERT (TenantId, Actor, Timestamp, PartitionBucket, Data)\r\n                    VALUES (Source.TenantId, Source.Actor, @Now, Source.PartitionBucket, Source.Data);\r\n                END\r\n            ')");
		}
	}

	private static void TryCreateSignalStoreSqlObj(ISignalStorePartition linksStore, string sqlObjectName, string sqlCommandText)
	{
		try
		{
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = sqlCommandText;
				linksStore.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(5019530u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Infeed: {0} successfully created.", new object[1] { sqlObjectName }));
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(5019531u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Infeed: Creation of {0} not successful. Catching exception: {1}", new object[2] { sqlObjectName, ex }));
			throw;
		}
	}

	internal void PurgeExpiredItems(DateTime time)
	{
		foreach (ISignalStorePartition linksStore in LinksStores)
		{
			using SqlCommand sqlCommand = new SqlCommand("\r\n            DELETE FROM [dbo].[MSSInfeed]\r\n            WHERE Timestamp < @ExpireTime\r\n            ");
			sqlCommand.CommandType = CommandType.Text;
			SqlParameter value = new SqlParameter("ExpireTime", time);
			sqlCommand.Parameters.Add(value);
			linksStore.ExecuteNonQuery(sqlCommand);
		}
	}
}
