using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration.EmailDigest;

internal static class ViralNotificationTableHelper
{
	private const string ULSPrefix = "ViralNotificationTableHelper::";

	private const string ViralEdgeType = "ViralNotification";

	internal static void CreateViralNotificationRecipientsTable(SearchServiceApplication searchServiceApplication)
	{
		DelveEmailTableBase.CreateTable(searchServiceApplication, "ViralNotificationTableHelper::", "MSSViralNotificationRecipients_edog", "\r\n           IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSViralNotificationRecipients_edog') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n           BEGIN\r\n           CREATE TABLE [dbo].[MSSViralNotificationRecipients_edog](\r\n           [Id]        [bigint] IDENTITY(1,1),\r\n           [UserId]    [nvarchar](max) NOT NULL,\r\n           [TenantID]  [uniqueidentifier] NOT NULL,\r\n           [Sent]      [datetime2] (7) NOT NULL,\r\n           [PartitionID] [smallint] NOT NULL,\r\n           ) ON [PRIMARY]\r\n           END\r\n           ");
		DelveEmailTableBase.PopulateTable(searchServiceApplication, "ViralNotificationTableHelper::", "MSSViralNotificationRecipients_edog", "\r\n           IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSViralNotificationRecipients_edog') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n           BEGIN\r\n                 INSERT INTO [dbo].[MSSViralNotificationRecipients_edog]\r\n                 (UserID, TenantID, Sent, PartitionID)\r\n           VALUES \r\n                 ('mberry@microsoft.com'          ,   'f686d426-8d16-42db-81b7-ab578e110ccd', '2014-11-14 23:59:59.999',  '823'),\r\n                 ('maselv@microsoft.com'        ,   'f686d426-8d16-42db-81b7-ab578e110ccd', '2014-11-14 23:59:59.999',  '823')\r\n           END    \r\n           ");
		DelveEmailTableBase.CreateTable(searchServiceApplication, "ViralNotificationTableHelper::", "MSSUpdatedViralNotificationRecipientsItemsTableType", "\r\n           IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE Name='MSSUpdatedViralNotificationRecipientsItemsTableType')\r\n           BEGIN\r\n           CREATE TYPE [dbo].[MSSUpdatedViralNotificationRecipientsItemsTableType] AS TABLE \r\n           (\r\n           [UserId] [nvarchar](200) NOT NULL\r\n           )\r\n           END\r\n           ");
	}

	internal static void CreateSprocRetrieveViralNotificationRecipients(SearchServiceApplication searchServiceApplication)
	{
		DelveEmailTableBase.CreateStoredProc(searchServiceApplication, "ViralNotificationTableHelper::", "proc_MSS_GetViralNotificationRecipientsWeekly", "\r\n             IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_GetViralNotificationRecipientsWeekly') AND type = 'P')\r\n             exec('\r\n                 CREATE PROCEDURE [dbo].[proc_MSS_GetViralNotificationRecipientsWeekly](\r\n                 @TenantID uniqueidentifier,\r\n                 @EdgeType nvarchar(64)\r\n             )\r\n             AS\r\n             BEGIN\r\n                 SET NOCOUNT ON\r\n                 DECLARE @name char(100)\r\n                 DECLARE @tableWeek smallint\r\n                 SET @tableWeek =  DATEPART ( DAYOFYEAR , DATEADD (MONTH , 1 , GETUTCDATE() ) )/7\r\n                 SELECT  @name = name\r\n                 FROM sys.tables\r\n                 WHERE (name LIKE N''MSSSignalstore[_]v[0-9][_][0-9][0-9][0-9][0-9][_]'' + CAST(@tableWeek AS VARCHAR(2)));\r\n                 BEGIN        \r\n                      DECLARE @indexName nvarchar(MAX) = ''IX_InsertionTime_'' + @name;\r\n                      DECLARE @sql nvarchar(MAX) =  \r\n                      ''SELECT\r\n                      SSW.ToNodeExternalId, SSW.Colleagues\r\n                      FROM \r\n                      (\r\n                           SELECT \r\n                                 ToNodeExternalId, \r\n                                 COUNT(DISTINCT FromNodeExternalId) AS Colleagues\r\n                           FROM \r\n                                 dbo.'' + quotename(@name) + ''WITH(INDEX('' + @indexName + ''), NOLOCK)\r\n                           WHERE EdgeType = @EdgeType AND\r\n                           TenantID = @TenantID AND\r\n                           InsertionTime BETWEEN\r\n                           DATEADD(hh, 8, DATEADD(DAY, -7, CONVERT(DATETIME2, CONVERT(CHAR(12), GETUTCDATE()))))\r\n                           AND\r\n                           DATEADD(ms, -3, DATEADD(HOUR, 8, CONVERT(DATETIME2, CONVERT(CHAR(12), GETUTCDATE()))))\r\n                           GROUP BY  ToNodeExternalId\r\n                      ) SSW                  \r\n                      LEFT JOIN\r\n                      (\r\n                           SELECT UserId, Sent\r\n                           FROM MSSViralNotificationRecipients_edog\r\n                           WHERE TenantID = @TenantID\r\n                      )  EDR                   \r\n                      ON SSW.ToNodeExternalId = EDR.UserId\r\n                      WHERE EDR.Sent IS NULL OR \r\n                      EDR.Sent < cast(DATEADD(day, -5, GETUTCDATE()) as datetime2(7))''\r\n                 END                \r\n                 EXEC sp_executesql @sql, N''@TenantID uniqueidentifier,  @EdgeType nvarchar(64)'',@TenantID, @EdgeType\r\n             END\r\n             ')");
	}

	internal static void CreateSprocUpdateViralNotificationSentTime(SearchServiceApplication searchServiceApplication)
	{
		DelveEmailTableBase.CreateStoredProc(searchServiceApplication, "ViralNotificationTableHelper::", "proc_MSS_UpdateViralNotificationSentTime", "\r\n             IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_UpdateViralNotificationSentTime') AND type = 'P')\r\n             exec('\r\n                 CREATE PROCEDURE [dbo].[proc_MSS_UpdateViralNotificationSentTime](\r\n                 @UpdatedRecipients [dbo].[MSSUpdatedViralNotificationRecipientsItemsTableType] READONLY,\r\n                 @TenantID uniqueidentifier\r\n             )\r\n             AS\r\n             BEGIN\r\n                                                      \r\n                 MERGE MSSViralNotificationRecipients_edog AS target\r\n                 USING @UpdatedRecipients AS source\r\n                 ON (target.UserId = source.UserId)\r\n                 WHEN MATCHED THEN \r\n                 UPDATE \r\n                 SET Sent = GETUTCDATE()\r\n                 WHEN NOT MATCHED THEN\r\n                 INSERT (UserId, TenantID, Sent, PartitionID)\r\n                 VALUES (source.UserId, \r\n                 @TenantID,\r\n                 GETUTCDATE(),\r\n                 CHECKSUM(UserId) % 4096\r\n                 );\r\n                 \r\n             END\r\n             ')");
	}

	internal static bool ViralNotificationRecipientsTableExists(SearchServiceApplication searchServiceApplication)
	{
		return DelveEmailTableBase.CheckIfTableExists(searchServiceApplication, "MSSViralNotificationRecipients_edog", "\r\n           IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSViralNotificationRecipients_edog') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n           SELECT 1\r\n           ELSE\r\n           SELECT 0\r\n           ", "ViralNotificationTableHelper::");
	}

	internal static void UpdateViralNotificationSentTime(SearchServiceApplication searchServiceApplication, List<string> updatedPeople, Guid? tenantId)
	{
		ULS.SendTraceTag(7643993u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ViralNotificationTableHelper::Attempt to update {0} rows", updatedPeople.Count);
		AnalyticsReportingStore analyticsReportingStore = searchServiceApplication.AnalyticsReportingStores.ToArray()[0];
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_UpdateViralNotificationSentTime");
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("UserID", typeof(string));
		foreach (string updatedPerson in updatedPeople)
		{
			dataTable.Rows.Add(updatedPerson);
			ULS.SendTraceTag(7643994u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationTableHelper::Attempt to update <name>{0}</name>", updatedPerson);
		}
		SqlParameter sqlParameter = new SqlParameter("@UpdatedRecipients", SqlDbType.Structured);
		sqlParameter.Value = dataTable;
		sqlParameter.TypeName = "MSSUpdatedViralNotificationRecipientsItemsTableType";
		sqlParameter.Direction = ParameterDirection.Input;
		SqlParameter value = sqlParameter;
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(value);
		sqlCommand.Parameters.AddWithValue("@TenantID", tenantId);
		analyticsReportingStore.Database.SqlSession.ExecuteNonQuery(sqlCommand);
		ULS.SendTraceTag(7643995u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationTableHelper::UpdateViralNotificationSentTime Finished updating");
	}

	internal static List<ViralNotificationRecipient> GetViralNotificationRecipients(SearchServiceApplication searchServiceApplication, Guid? tenantId)
	{
		List<ViralNotificationRecipient> list = new List<ViralNotificationRecipient>();
		AnalyticsReportingStore analyticsReportingStore = searchServiceApplication.AnalyticsReportingStores.ToArray()[0];
		ULS.SendTraceTag(7643996u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationTableHelper::Taking the first Analytics store from {0} Analytics Stores", searchServiceApplication.AnalyticsReportingStores.Count);
		if (!tenantId.HasValue || tenantId == Guid.Empty)
		{
			ULS.SendTraceTag(9191577u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationTableHelper::Null or empty tenantID : {0}", tenantId);
			return list;
		}
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetViralNotificationRecipientsWeekly");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier);
		sqlCommand.Parameters["@TenantId"].Value = tenantId;
		sqlCommand.Parameters.Add("@EdgeType", SqlDbType.NVarChar, 64);
		sqlCommand.Parameters["@EdgeType"].Value = "ViralNotification";
		ULS.SendTraceTag(7643997u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationTableHelper::Executing script {0} Fetching ViralNotification Recipients for {1} with EdgeType {2} on Database {3} with command text {4}", "proc_MSS_GetViralNotificationRecipientsWeekly", tenantId, "ViralNotification", analyticsReportingStore.Database.FullName, sqlCommand.CommandText);
		using SqlDataReader sqlDataReader = analyticsReportingStore.Database.SqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			string text = sqlDataReader.GetString(0);
			int @int = sqlDataReader.GetInt32(1);
			list.Add(new ViralNotificationRecipient
			{
				UserId = text,
				ViewedCount = @int,
				Processed = false
			});
			ULS.SendTraceTag(7643998u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationTableHelper::ViralNotificationRecipients read user: <name>{0}</name>", text);
		}
		ULS.SendTraceTag(7643999u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationTableHelper::ViralNotificationRecipients Finished reading: {0}", list.Count);
		return list;
	}
}
