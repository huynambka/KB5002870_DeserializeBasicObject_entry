using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Analytics.SignalStore;

namespace Microsoft.Office.Server.Search.Analytics;

internal class BuzzCountTableAndSprocsHelper
{
	private IEnumerable<ISignalStorePartition> LinksStores { get; set; }

	public BuzzCountTableAndSprocsHelper(IEnumerable<ISignalStorePartition> linksStores)
	{
		LinksStores = linksStores;
	}

	internal void CreateBuzzCountsTablesAndSprocs()
	{
		foreach (ISignalStorePartition linksStore in LinksStores)
		{
			TryCreateSignalStoreSqlObj(linksStore, "MSSBuzzCounts", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSBuzzCounts') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n            CREATE TABLE [dbo].[MSSBuzzCounts](\r\n                [Id]        [bigint] IDENTITY(1,1),\r\n                [Url]       [nvarchar](4000) NOT NULL,\r\n                [TenantId]  [uniqueidentifier] NOT NULL,\r\n                [Views]     [bigint] NOT NULL,\r\n                [Likes]     [bigint] NOT NULL,\r\n                [Comments]  [bigint] NOT NULL,\r\n                [Timestamp] [datetime2] (7) NOT NULL,\r\n                [Tags]      [varbinary] (MAX),\r\n                [PartialUpdateHash] [int] NULL,\r\n                [PartitionBucket]   [smallint] NOT NULL,\r\n                [UrlTenantIdHash] as CAST(HASHBYTES('SHA1',[Url] + CAST([TenantId] as NVARCHAR(36))) as VARBINARY(20))\r\n            ) ON [PRIMARY]\r\n            END\r\n            ");
			TryCreateSignalStoreSqlObj(linksStore, "MSSBuzzCountsItemsTableType", "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE Name='MSSBuzzCountsItemsTableType')\r\n            BEGIN\r\n            CREATE TYPE [dbo].[MSSBuzzCountsItemsTableType] AS TABLE \r\n            (\r\n                [Id]        [bigint] NOT NULL,\r\n                [Url]       [nvarchar](4000) NOT NULL,\r\n                [TenantId]  [uniqueidentifier] NOT NULL,\r\n                [Views]     [bigint] NOT NULL,\r\n                [Likes]     [bigint] NOT NULL,\r\n                [Comments]  [bigint] NOT NULL,\r\n                [Timestamp] [datetime2] (7) NOT NULL,\r\n                [Tags]      [varbinary] (MAX),\r\n                [PartialUpdateHash] [int] NULL,\r\n                [PartitionBucket]   [smallint] NOT NULL,\r\n                [UrlTenantIdHash] [varbinary] (20) NULL\r\n            )\r\n            END\r\n            ");
			TryCreateSignalStoreSqlObj(linksStore, "IX_MSSBuzzCounts_Id", BuzzCountsSqlScripts.IfIndexNotExistThen("IX_MSSBuzzCounts_Id", BuzzCountsSqlScripts.CreateClusteredIndexOnBuzzCountsId("MSSBuzzCounts")));
			TryCreateSignalStoreSqlObj(linksStore, "IX_MSSBuzzCounts_Timestamp", BuzzCountsSqlScripts.IfIndexNotExistThen("IX_MSSBuzzCounts_Timestamp", BuzzCountsSqlScripts.CreateIndexOnBuzzCountsTimestamp("MSSBuzzCounts")));
			TryCreateSignalStoreSqlObj(linksStore, "IX_MSSBuzzCounts_PartitionBucket", BuzzCountsSqlScripts.IfIndexNotExistThen("IX_MSSBuzzCounts_PartitionBucket", BuzzCountsSqlScripts.CreateIndexOnBuzzCountsPartitionBucket("MSSBuzzCounts")));
			TryCreateSignalStoreSqlObj(linksStore, "IX_MSSBuzzCounts_UrlTenantIdHash", BuzzCountsSqlScripts.IfIndexNotExistThen("IX_MSSBuzzCounts_UrlTenantIdHash", BuzzCountsSqlScripts.CreateIndexOnBuzzCountsUrlTenantIdHash("MSSBuzzCounts")));
			TryCreateSignalStoreSqlObj(linksStore, "proc_MSS_UpsertBuzzCountsItems", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_UpsertBuzzCountsItems') AND type = 'P')\r\n            exec('\r\n                CREATE PROCEDURE [dbo].[proc_MSS_UpsertBuzzCountsItems](\r\n                    @BuzzCountsItems [dbo].[MSSBuzzCountsItemsTableType] READONLY)\r\n                AS\r\n                BEGIN\r\n                    SET NOCOUNT ON\r\n                    MERGE INTO [dbo].[MSSBuzzCounts] as Target\r\n                    USING @BuzzCountsItems as Source\r\n                    ON  Target.UrlTenantIdHash = (CONVERT([varbinary](20),hashbytes(''SHA1'',Source.Url+CONVERT([nvarchar](36),Source.TenantId)))) AND\r\n                        Target.Url = Source.Url AND\r\n                        Target.TenantId = Source.TenantId\r\n                    WHEN MATCHED THEN\r\n                    UPDATE SET Target.Views = Source.Views,\r\n                               Target.Likes = Source.Likes,\r\n                               Target.Comments = Source.Comments,\r\n                               Target.Timestamp = Source.Timestamp,\r\n                               Target.Tags = Source.Tags,\r\n                               Target.PartialUpdateHash = Source.PartialUpdateHash\r\n                    WHEN NOT MATCHED THEN\r\n                    INSERT (Url, TenantId, Views, Likes, Comments, Timestamp, Tags, PartialUpdateHash, PartitionBucket)\r\n                    VALUES (Source.Url, Source.TenantId, Source.Views, Source.Likes, Source.Comments, Source.Timestamp, Source.Tags, Source.PartialUpdateHash, Source.PartitionBucket);\r\n                END\r\n            ')");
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
			ULS.SendTraceTag(4788865u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "BuzzCounts: {0} successfully created.", new object[1] { sqlObjectName }));
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(4788866u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "BuzzCounts: Creation of {0} not successful. Catching exception: {1}", new object[2] { sqlObjectName, ex }));
			throw;
		}
	}

	internal bool BuzzCountsTablesExists()
	{
		int num = 0;
		int num2 = 0;
		foreach (ISignalStorePartition linksStore in LinksStores)
		{
			num++;
			using SqlCommand sqlCommand = new SqlCommand("\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSBuzzCounts') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            SELECT 1\r\n            ELSE\r\n            SELECT 0\r\n            ");
			sqlCommand.CommandType = CommandType.Text;
			using IDataReader dataReader = linksStore.ExecuteReader(sqlCommand);
			if (!dataReader.Read())
			{
				return false;
			}
			int @int = dataReader.GetInt32(0);
			if (@int == 1)
			{
				num2++;
			}
		}
		if (num2 == num)
		{
			return true;
		}
		return false;
	}
}
