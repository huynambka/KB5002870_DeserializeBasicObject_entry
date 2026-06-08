using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.Analytics.SignalStore;

namespace Microsoft.Office.Server.Search.Analytics;

internal class SignalStoreInputTableAndSprocsHelper
{
	private const string TableTypeNameBatchLookup = "MSSBatchTenantItemLookupTableType";

	internal const string SprocNameBatchLookup = "proc_MSS_GetTenantItem2IDBatch_v2";

	private const string BatchLookupParameterName = "@TenantIdLookupBatch";

	private const string LinksStoreTableName = "[dbo].[MSSSearchAnalytics]";

	internal const string CreateTableTypeBatchLookup = "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE Name='MSSBatchTenantItemLookupTableType')\r\n            BEGIN\r\n            CREATE TYPE [dbo].[MSSBatchTenantItemLookupTableType] AS TABLE \r\n            (\r\n                [FromURL]          [nvarchar](4000) NULL,\r\n                [TenantID]         [uniqueidentifier] NOT NULL,\r\n                [UrlTenantIdHash]  [bigint]\r\n            )\r\n            END\r\n            ";

	internal const string CreateGetTenantItem2IDBatchSproc = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_GetTenantItem2IDBatch_v2') AND type = 'P')\r\n            exec('\r\n                CREATE PROCEDURE [dbo].[proc_MSS_GetTenantItem2IDBatch_v2](\r\n                    @TenantIdLookupBatch [dbo].[MSSBatchTenantItemLookupTableType] READONLY)\r\n                AS\r\n                BEGIN\r\n                    SET NOCOUNT ON\r\n                    SELECT\r\n                        [dbo].[MSSSearchAnalytics].ID, [@TenantIdLookupBatch].TenantId, [@TenantIdLookupBatch].FromURL\r\n                    FROM \r\n                        [dbo].[MSSSearchAnalytics]\r\n                    INNER JOIN @TenantIdLookupBatch\r\n                        ON [dbo].[MSSSearchAnalytics].UrlTenantIdHash=[@TenantIdLookupBatch].UrlTenantIdHash AND\r\n                            [dbo].[MSSSearchAnalytics].TenantId=[@TenantIdLookupBatch].TenantId AND \r\n                            UPPER([dbo].[MSSSearchAnalytics].FromURL)=[@TenantIdLookupBatch].FromURL\r\n                    WHERE\r\n                        [dbo].[MSSSearchAnalytics].DeleteFlag = 0\r\n                    ORDER BY [dbo].[MSSSearchAnalytics].Timestamp DESC\r\n                END\r\n            ')";

	private IEnumerable<ISignalStorePartition> LinksStores { get; set; }

	public SignalStoreInputTableAndSprocsHelper(IEnumerable<ISignalStorePartition> linksStores)
	{
		LinksStores = linksStores;
	}

	internal void CreateBatchLookupTypeAndSproc()
	{
		foreach (ISignalStorePartition linksStore in LinksStores)
		{
			TryCreateSignalStoreSqlObj(linksStore, "MSSBatchTenantItemLookupTableType", "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE Name='MSSBatchTenantItemLookupTableType')\r\n            BEGIN\r\n            CREATE TYPE [dbo].[MSSBatchTenantItemLookupTableType] AS TABLE \r\n            (\r\n                [FromURL]          [nvarchar](4000) NULL,\r\n                [TenantID]         [uniqueidentifier] NOT NULL,\r\n                [UrlTenantIdHash]  [bigint]\r\n            )\r\n            END\r\n            ");
			TryCreateSignalStoreSqlObj(linksStore, "proc_MSS_GetTenantItem2IDBatch_v2", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_GetTenantItem2IDBatch_v2') AND type = 'P')\r\n            exec('\r\n                CREATE PROCEDURE [dbo].[proc_MSS_GetTenantItem2IDBatch_v2](\r\n                    @TenantIdLookupBatch [dbo].[MSSBatchTenantItemLookupTableType] READONLY)\r\n                AS\r\n                BEGIN\r\n                    SET NOCOUNT ON\r\n                    SELECT\r\n                        [dbo].[MSSSearchAnalytics].ID, [@TenantIdLookupBatch].TenantId, [@TenantIdLookupBatch].FromURL\r\n                    FROM \r\n                        [dbo].[MSSSearchAnalytics]\r\n                    INNER JOIN @TenantIdLookupBatch\r\n                        ON [dbo].[MSSSearchAnalytics].UrlTenantIdHash=[@TenantIdLookupBatch].UrlTenantIdHash AND\r\n                            [dbo].[MSSSearchAnalytics].TenantId=[@TenantIdLookupBatch].TenantId AND \r\n                            UPPER([dbo].[MSSSearchAnalytics].FromURL)=[@TenantIdLookupBatch].FromURL\r\n                    WHERE\r\n                        [dbo].[MSSSearchAnalytics].DeleteFlag = 0\r\n                    ORDER BY [dbo].[MSSSearchAnalytics].Timestamp DESC\r\n                END\r\n            ')");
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
			ULS.SendTraceTag(7213769u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, string.Format(CultureInfo.InvariantCulture, "SignalStoreInput: {0} successfully created.", new object[1] { sqlObjectName }));
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(7213770u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, string.Format(CultureInfo.InvariantCulture, "SignalStoreInput: Creation of {0} not successful. Catching exception: {1}", new object[2] { sqlObjectName, ex }));
			throw;
		}
	}
}
