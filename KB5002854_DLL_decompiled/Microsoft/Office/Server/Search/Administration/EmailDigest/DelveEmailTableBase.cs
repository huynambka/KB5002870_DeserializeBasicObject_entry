using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.EmailDigest;

internal static class DelveEmailTableBase
{
	internal static void CreateTable(SearchServiceApplication searchServiceApplication, string ULSPrefix, string tableName, string tableCreateCommandText)
	{
		ULS.SendTraceTag(7643980u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, ULSPrefix + "Creating table {0}", tableName);
		ExecuteCommonSqlCommand(searchServiceApplication, string.Format(ULSPrefix + "{0} table created", tableName), tableCreateCommandText);
		ULS.SendTraceTag(7643981u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, ULSPrefix + "Created table {0}", tableName);
	}

	internal static void PopulateTable(SearchServiceApplication searchServiceApplication, string ULSPrefix, string tableName, string tablePopulateCommandText)
	{
		ULS.SendTraceTag(7643982u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, ULSPrefix + "Populating table {0}", tableName);
		ExecuteCommonSqlCommand(searchServiceApplication, string.Format(ULSPrefix + "{0} table populated", tableName), tablePopulateCommandText);
		ULS.SendTraceTag(7643983u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, ULSPrefix + "Populated table {0}", tableName);
	}

	internal static void CreateStoredProc(SearchServiceApplication searchServiceApplication, string ULSPrefix, string sprocName, string sprocCreateCommandText)
	{
		ULS.SendTraceTag(7643984u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, ULSPrefix + "Creating sproc {0}", sprocName);
		ExecuteCommonSqlCommand(searchServiceApplication, string.Format(ULSPrefix + "{0} sproc created", sprocName), sprocCreateCommandText);
		ULS.SendTraceTag(7643985u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, ULSPrefix + "Created sproc {0}", sprocName);
	}

	internal static void ExecuteCommonSqlCommand(SearchServiceApplication searchServiceApplication, string ULSMessage, string SQLCommandText)
	{
		AnalyticsReportingStore analyticsReportingStore = searchServiceApplication.AnalyticsReportingStores.ToArray()[0];
		if (analyticsReportingStore != null && (SPPersistedObject)(object)analyticsReportingStore.Database != (SPPersistedObject)null && analyticsReportingStore.Database.SqlSession != null)
		{
			using (SqlCommand sqlCommand = new SqlCommand(SQLCommandText))
			{
				sqlCommand.CommandType = CommandType.Text;
				analyticsReportingStore.Database.SqlSession.ExecuteNonQuery(sqlCommand);
				ULS.SendTraceTag(7643986u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "{0}", ULSMessage);
				return;
			}
		}
		ULS.SendTraceTag(7643987u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Null value in either AnalyticsReportingStore or Database or SqlSession");
	}

	internal static bool CheckIfTableExists(SearchServiceApplication searchServiceApplication, string tableName, string tableExistsCommandText, string ULSPrefix)
	{
		AnalyticsReportingStore analyticsReportingStore = searchServiceApplication.AnalyticsReportingStores.ToArray()[0];
		if (analyticsReportingStore != null && (SPPersistedObject)(object)analyticsReportingStore.Database != (SPPersistedObject)null && analyticsReportingStore.Database.SqlSession != null)
		{
			using SqlCommand sqlCommand = new SqlCommand(tableExistsCommandText);
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = analyticsReportingStore.Database.SqlSession.ExecuteReader(sqlCommand);
			if (!sqlDataReader.Read())
			{
				ULS.SendTraceTag(7643988u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ULSPrefix + "Problem with reader of {0}", tableName);
				return false;
			}
			int @int = sqlDataReader.GetInt32(0);
			if (@int == 1)
			{
				ULS.SendTraceTag(7643989u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "{0} table found", tableName);
				return true;
			}
			ULS.SendTraceTag(7643990u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ULSPrefix + "{0} table not found. returned: {1}, name: {2}", tableName, @int, analyticsReportingStore.Name);
		}
		else
		{
			ULS.SendTraceTag(7643991u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Null value in either AnalyticsReportingStore or Database or SqlSession");
		}
		ULS.SendTraceTag(7643992u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "{0} table not found", tableName);
		return false;
	}
}
