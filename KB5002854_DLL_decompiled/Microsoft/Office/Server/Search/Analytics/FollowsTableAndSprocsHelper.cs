using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Analytics.SignalStore;

namespace Microsoft.Office.Server.Search.Analytics;

internal class FollowsTableAndSprocsHelper
{
	private IEnumerable<ISignalStorePartition> SignalStores { get; set; }

	public FollowsTableAndSprocsHelper(IEnumerable<ISignalStorePartition> signalStores)
	{
		SignalStores = signalStores;
	}

	internal void CreateObjects()
	{
		foreach (ISignalStorePartition signalStore in SignalStores)
		{
			TryCreateSignalStoreSqlObj(signalStore, "MSSFollows", "\r\n            IF EXISTS \r\n            (SELECT TOP 1 1 FROM [INFORMATION_SCHEMA].[COLUMNS] WHERE TABLE_NAME='MSSFollows' AND COLUMN_NAME='Actor' AND CHARACTER_MAXIMUM_LENGTH < 256)\r\n            BEGIN\r\n                IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSFollows') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                BEGIN\r\n                    ALTER TABLE [dbo].[MSSFollows] ALTER COLUMN [Actor] nvarchar(256) NOT NULL\r\n                END\r\n            END\r\n            ");
			TryCreateSignalStoreSqlObj(signalStore, "MSSFollows", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSFollows') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n            CREATE TABLE [dbo].[MSSFollows](\r\n                [Id]        [bigint] IDENTITY(1,1),\r\n                [Actor]     [nvarchar](256) NOT NULL,\r\n                [TenantId]  [uniqueidentifier] NOT NULL,\r\n                [Data]      [varbinary] (MAX) NOT NULL,\r\n                [PartitionBucket]   [smallint] NOT NULL\r\n            ) ON [PRIMARY]\r\n            END\r\n            ");
			TryCreateSignalStoreSqlObj(signalStore, "IX_MSSFollows_Id", FollowsSqlScripts.IfIndexNotExistThen("IX_MSSFollows_Id", FollowsSqlScripts.CreateClusteredIndexOnFollowsId("MSSFollows")));
			TryCreateSignalStoreSqlObj(signalStore, "IX_MSSFollows_TenantIdActor", FollowsSqlScripts.IfIndexNotExistThen("IX_MSSFollows_TenantIdActor", FollowsSqlScripts.CreateIndexOnFollowsTenantIdActor("MSSFollows")));
			TryCreateSignalStoreSqlObj(signalStore, "IX_MSSFollows_PartitionBucket", FollowsSqlScripts.IfIndexNotExistThen("IX_MSSFollows_PartitionBucket", FollowsSqlScripts.CreateIndexOnFollowsPartitionBucket("MSSFollows")));
			TryCreateSignalStoreSqlObj(signalStore, "MSSFollowsItemsTableType_v2", "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE Name='MSSFollowsItemsTableType_v2')\r\n            BEGIN\r\n            CREATE TYPE [dbo].[MSSFollowsItemsTableType_v2] AS TABLE \r\n            (\r\n                [Actor]       [nvarchar](4000) NOT NULL,\r\n                [TenantId]  [uniqueidentifier] NOT NULL,\r\n                [Data]      [varbinary] (MAX) NULL,\r\n                [PartitionBucket]   [smallint] NOT NULL\r\n            )\r\n            END\r\n            ");
			TryCreateSignalStoreSqlObj(signalStore, "proc_MSS_UpsertFollowsItems_v2", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_UpsertFollowsItems_v2') AND type = 'P')\r\n            exec('\r\n                CREATE PROCEDURE [dbo].[proc_MSS_UpsertFollowsItems_v2](\r\n                    @Items [dbo].[MSSFollowsItemsTableType_v2] READONLY)\r\n                AS\r\n                BEGIN\r\n                    SET NOCOUNT ON\r\n                    MERGE INTO [dbo].[MSSFollows] as Target\r\n                    USING @Items as Source\r\n                    ON Target.Actor = Source.Actor AND\r\n                       Target.TenantId = Source.TenantId\r\n                    WHEN MATCHED AND Source.Data IS NULL THEN\r\n                    DELETE\r\n                    WHEN MATCHED AND Source.Data IS NOT NULL THEN\r\n                    UPDATE SET Target.Data = Source.Data,\r\n                               Target.PartitionBucket = Source.PartitionBucket\r\n                    WHEN NOT MATCHED AND Source.Data IS NOT NULL THEN\r\n                    INSERT (Actor, TenantId, Data, PartitionBucket)\r\n                    VALUES (Source.Actor, Source.TenantId, Source.Data, Source.PartitionBucket);\r\n                END\r\n            ')");
		}
	}

	private static void TryCreateSignalStoreSqlObj(ISignalStorePartition signalStore, string sqlObjectName, string sqlCommandText)
	{
		try
		{
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = sqlCommandText;
				signalStore.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(6387652u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Follows: {0} successfully created.", new object[1] { sqlObjectName }));
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(6387653u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Follows: Creation of {0} not successful. Catching exception: {1}", new object[2] { sqlObjectName, ex }));
			throw;
		}
	}
}
