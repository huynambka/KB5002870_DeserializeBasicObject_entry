using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Analytics.SignalStore;

namespace Microsoft.Office.Server.Search.Analytics;

internal class TagsTableAndSprocsHelper
{
	private IEnumerable<ISignalStorePartition> SignalStores { get; set; }

	public TagsTableAndSprocsHelper(IEnumerable<ISignalStorePartition> signalStores)
	{
		SignalStores = signalStores;
	}

	internal void CreateObjects()
	{
		foreach (ISignalStorePartition signalStore in SignalStores)
		{
			TryCreateSignalStoreSqlObj(signalStore, "MSSTags", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTags') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n            CREATE TABLE [dbo].[MSSTags](\r\n                [Id]        [bigint] IDENTITY(1,1),\r\n                [Url]       [nvarchar](4000) NOT NULL,\r\n                [TenantId]  [uniqueidentifier] NOT NULL,\r\n                [Data]      [varbinary] (MAX) NOT NULL,\r\n                [PartitionBucket]   [smallint] NOT NULL,\r\n                [UrlTenantIdHash] as CAST(HASHBYTES('SHA1',[Url] + CAST([TenantId] as NVARCHAR(36))) as VARBINARY(20))\r\n            ) ON [PRIMARY]\r\n            END\r\n            ");
			TryCreateSignalStoreSqlObj(signalStore, "IX_MSSTags_Id", TagsSqlScripts.IfIndexNotExistThen("IX_MSSTags_Id", TagsSqlScripts.CreateClusteredIndexOnTagsId("MSSTags")));
			TryCreateSignalStoreSqlObj(signalStore, "IX_MSSTags_UrlTenantIdHash", TagsSqlScripts.IfIndexNotExistThen("IX_MSSTags_UrlTenantIdHash", TagsSqlScripts.CreateIndexOnTagsUrlTenantIdHash("MSSTags")));
			TryCreateSignalStoreSqlObj(signalStore, "IX_MSSTags_PartitionBucket", TagsSqlScripts.IfIndexNotExistThen("IX_MSSTags_PartitionBucket", TagsSqlScripts.CreateIndexOnTagsPartitionBucket("MSSTags")));
			TryCreateSignalStoreSqlObj(signalStore, "MSSTagsItemsTableType_v2", "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE Name='MSSTagsItemsTableType_v2')\r\n            BEGIN\r\n            CREATE TYPE [dbo].[MSSTagsItemsTableType_v2] AS TABLE \r\n            (\r\n                [Url]       [nvarchar](4000) NOT NULL,\r\n                [TenantId]  [uniqueidentifier] NOT NULL,\r\n                [Data]      [varbinary] (MAX) NULL,\r\n                [PartitionBucket]   [smallint] NOT NULL\r\n            )\r\n            END\r\n            ");
			TryCreateSignalStoreSqlObj(signalStore, "proc_MSS_UpsertTagsItems_v2", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_UpsertTagsItems_v2') AND type = 'P')\r\n            exec('\r\n                CREATE PROCEDURE [dbo].[proc_MSS_UpsertTagsItems_v2](\r\n                    @Items [dbo].[MSSTagsItemsTableType_v2] READONLY)\r\n                AS\r\n                BEGIN\r\n                    SET NOCOUNT ON\r\n                    MERGE INTO [dbo].[MSSTags] as Target\r\n                    USING @Items as Source\r\n                    ON  Target.UrlTenantIdHash = (CONVERT([varbinary](20),hashbytes(''SHA1'',Source.Url+CONVERT([nvarchar](36),Source.TenantId)))) AND\r\n                        Target.Url = Source.Url AND\r\n                        Target.TenantId = Source.TenantId\r\n                    WHEN MATCHED AND Source.Data IS NULL THEN\r\n                    DELETE\r\n                    WHEN MATCHED AND Source.Data IS NOT NULL THEN\r\n                    UPDATE SET Target.Data = Source.Data,\r\n                               Target.PartitionBucket = Source.PartitionBucket\r\n                    WHEN NOT MATCHED AND Source.Data IS NOT NULL THEN\r\n                    INSERT (Url, TenantId, Data, PartitionBucket)\r\n                    VALUES (Source.Url, Source.TenantId, Source.Data, Source.PartitionBucket);\r\n                END\r\n            ')");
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
			ULS.SendTraceTag(5817754u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Tags: {0} successfully created.", new object[1] { sqlObjectName }));
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(5817755u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Tags: Creation of {0} not successful. Catching exception: {1}", new object[2] { sqlObjectName, ex }));
			throw;
		}
	}
}
