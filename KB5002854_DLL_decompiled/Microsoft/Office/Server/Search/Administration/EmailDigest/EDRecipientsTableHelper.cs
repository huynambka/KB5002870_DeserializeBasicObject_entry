using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration.EmailDigest;

internal static class EDRecipientsTableHelper
{
	private const string ULSPrefix = "EDRecipientsTableHelper::";

	private const int EmailDigestRecipientsCount = 100;

	internal static void CreateEmailDigestRecipientsTable(SearchServiceApplication searchServiceApplication)
	{
		DelveEmailTableBase.CreateTable(searchServiceApplication, "EDRecipientsTableHelper::", "EmailDigestRecipients", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSEmailDigestRecipients_edog') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n            CREATE TABLE [dbo].[MSSEmailDigestRecipients_edog](\r\n            [Id]        [bigint] IDENTITY(1,1),\r\n            [UserId]    [nvarchar](200) NOT NULL,\r\n            [TenantID]  [uniqueidentifier] NOT NULL,\r\n            [Updated]   [datetime2] (7) NOT NULL,\r\n            [Sent]      [datetime2] (7) NOT NULL,\r\n            [DBCorrelationID] [uniqueidentifier] NOT NULL,\r\n            [PartitionID] [uniqueidentifier] NOT NULL,\r\n            ) ON [PRIMARY]\r\n            END\r\n            ");
		DelveEmailTableBase.PopulateTable(searchServiceApplication, "EDRecipientsTableHelper::", "EmailDigestRecipients", "\r\n           IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSEmailDigestRecipients_edog') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n           BEGIN\r\n           INSERT INTO [dbo].[MSSEmailDigestRecipients_edog]\r\n           (UserID, TenantID, Updated, Sent, DBCorrelationID, PartitionID)\r\n           VALUES \r\n           ('i:0#.f|membership|mberry@microsoft.com;mberry@microsoft.com'              , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|stefa@microsoft.com;stefa@microsoft.com'                , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|lbaciu@microsoft.com;lbaciu@microsoft.com'              , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|gunnarr@microsoft.com;gunnarr@microsoft.com'            , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|dagse@microsoft.com;dagse@microsoft.com'                , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|dadzhaki@microsoft.com;dadzhaki@microsoft.com'          , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|dadzhaki@microsoft.com;dadzhaki@microsoft.com'          , 'a21ea170-3727-459e-8c86-acec5d2a2a12', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|dadzhaki@microsoft.com;dadzhaki@microsoft.com'          , 'a21ea170-3727-459e-8c86-acec5d2a2a12', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|dadzhaki@microsoft.com;dadzhaki@microsoft.com'          , 'a21ea170-3727-459e-8c86-acec5d2a2a12', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|chagun@microsoft.com;chagun@microsoft.com'              , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|aldistel@microsoft.com;aldistel@microsoft.com'          , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|lubozic@microsoft.com;lubozic@microsoft.com'            , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|helgeso@microsoft.com;helgeso@microsoft.com'            , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|morganl@microsoft.com;morganl@microsoft.com'            , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|jorgeni@microsoft.com;jorgeni@microsoft.com'            , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|sverret@microsoft.com;sverret@microsoft.com'            , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|tiagop@microsoft.com;tiagop@microsoft.com'              , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|kjartanm@microsoft.com;kjartanm@microsoft.com'          , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|ashokk@microsoft.com;ashokk@microsoft.com'              , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|runedj@microsoft.com;runedj@microsoft.com'              , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|olegmel@microsoft.com;olegmel@microsoft.com'            , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18'),\r\n           ('i:0#.f|membership|stefande@microsoft.com;stefande@microsoft.com'          , '621b3b90-c0f0-4bd6-8eb6-615fb5730b38', '2014-11-14 23:59:59.999', '2014-10-14 23:59:59.999', 'c106589c-1121-49b7-b207-b027a9dabfe5', '8a859dd7-2f9a-4a8d-b6a8-84738d07be18')\r\n           END\r\n           ");
		DelveEmailTableBase.CreateTable(searchServiceApplication, "EDRecipientsTableHelper::", "UpdatedEmailDigestRecipients", "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE Name='MSSUpdatedEmailDigestRecipientsItemsTableType')\r\n            BEGIN\r\n            CREATE TYPE [dbo].[MSSUpdatedEmailDigestRecipientsItemsTableType] AS TABLE \r\n            (\r\n            [UserId] [nvarchar](200) NOT NULL\r\n            )\r\n            END\r\n            ");
	}

	internal static void CreateSprocRetrieveEmailDigestRecipients(SearchServiceApplication searchServiceApplication)
	{
		DelveEmailTableBase.CreateStoredProc(searchServiceApplication, "EDRecipientsTableHelper::", "proc_MSS_GetEmailDigestRecipients", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_GetEmailDigestRecipients') AND type = 'P')\r\n            exec('\r\n              CREATE PROCEDURE [dbo].[proc_MSS_GetEmailDigestRecipients](\r\n               @EmailDigestRecipientsCount int = 100,\r\n               @TenantID uniqueidentifier\r\n            )\r\n            AS\r\n            BEGIN\r\n               SET NOCOUNT ON\r\n               SELECT TOP (@EmailDigestRecipientsCount) UserId \r\n               FROM [dbo].[MSSEmailDigestRecipients_edog]\r\n               WHERE TenantID = @TenantID AND Sent < cast(DATEADD(day, -1, GETUTCDATE()) as datetime2(7))\r\n            END\r\n            ')");
	}

	internal static void CreateSprocUpdateEmailDigestSentTime(SearchServiceApplication searchServiceApplication)
	{
		DelveEmailTableBase.CreateStoredProc(searchServiceApplication, "EDRecipientsTableHelper::", "proc_MSS_UpdateEmailDigestSentTime", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_UpdateEmailDigestSentTime') AND type = 'P')\r\n            exec('\r\n               CREATE PROCEDURE [dbo].[proc_MSS_UpdateEmailDigestSentTime](\r\n               @UpdatedRecipients [dbo].[MSSUpdatedEmailDigestRecipientsItemsTableType] READONLY,\r\n               @TenantID uniqueidentifier\r\n            )\r\n            AS\r\n            BEGIN\r\n              UPDATE MSSEmailDigestRecipients_edog\r\n              SET \r\n              Sent = GETUTCDATE()\r\n              WHERE\r\n              UserID IN (SELECT UserID FROM @UpdatedRecipients) AND TenantID = @TenantID\t\t\r\n            END\r\n            ')");
	}

	internal static bool EmailDigestRecipientsTableExists(SearchServiceApplication searchServiceApplication)
	{
		return DelveEmailTableBase.CheckIfTableExists(searchServiceApplication, "MSSEmailDigestRecipients_edog", "\r\n           IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSEmailDigestRecipients_edog') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n           SELECT 1\r\n           ELSE\r\n           SELECT 0\r\n           ", "EDRecipientsTableHelper::");
	}

	public static List<string> GetEmailDigestRecipients(SearchServiceApplication searchServiceApplication, Guid? tenantId)
	{
		List<string> list = new List<string>();
		AnalyticsReportingStore analyticsReportingStore = searchServiceApplication.AnalyticsReportingStores.ToArray()[0];
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetEmailDigestRecipients");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.AddWithValue("@EmailDigestRecipientsCount", 100);
		sqlCommand.Parameters.AddWithValue("@TenantId", tenantId);
		ULS.SendTraceTag(7083992u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EDRecipientsTableHelper::Read {0} EmailDigestRecipients", 100);
		using SqlDataReader sqlDataReader = analyticsReportingStore.Database.SqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			string text = sqlDataReader.GetString(0);
			list.Add(text);
			ULS.SendTraceTag(7083993u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EDRecipientsTableHelper::EmailDigestRecipients read user:<name>{0}</name>", text);
		}
		ULS.SendTraceTag(7083994u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EDRecipientsTableHelper::EmailDigestRecipients Finished reading: {0}", list.Count);
		return list;
	}

	public static void UpdateEmailDigestSentTime(SearchServiceApplication searchServiceApplication, List<string> updatedPeople, Guid? tenantId)
	{
		ULS.SendTraceTag(7083995u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EDRecipientsTableHelper::Attempt to update {0} rows", updatedPeople.Count);
		AnalyticsReportingStore analyticsReportingStore = searchServiceApplication.AnalyticsReportingStores.ToArray()[0];
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_UpdateEmailDigestSentTime");
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("UserID", typeof(string));
		foreach (string updatedPerson in updatedPeople)
		{
			dataTable.Rows.Add(updatedPerson);
			ULS.SendTraceTag(7083996u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EDRecipientsTableHelper::Attempt to update <name>{0}</name>", updatedPerson);
		}
		SqlParameter sqlParameter = new SqlParameter("@UpdatedRecipients", SqlDbType.Structured);
		sqlParameter.Value = dataTable;
		sqlParameter.TypeName = "MSSUpdatedEmailDigestRecipientsItemsTableType";
		sqlParameter.Direction = ParameterDirection.Input;
		SqlParameter value = sqlParameter;
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(value);
		sqlCommand.Parameters.AddWithValue("@TenantID", tenantId);
		analyticsReportingStore.Database.SqlSession.ExecuteNonQuery(sqlCommand);
		ULS.SendTraceTag(7083997u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EDRecipientsTableHelper::EmailDigestRecipients Finished updating");
	}
}
