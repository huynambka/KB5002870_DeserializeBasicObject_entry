using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class DBContentQuota
{
	internal struct SqlTable
	{
		public string SchemaName { get; set; }

		public string TableName { get; set; }

		public override string ToString()
		{
			return SchemaName + "." + TableName;
		}
	}

	private const double KILOBYTES_PER_MEGABYTE = 1024.0;

	public static void UpdateContentDbUsageEstimates(SPDatabase db, Guid sampleSiteId, List<Exception> exceptions)
	{
		if ((SPPersistedObject)(object)db == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("db");
		}
		if (exceptions == null)
		{
			throw new ArgumentNullException("exceptions");
		}
		IProjectServerSqlSession sessionWithoutSiteAffinity = SqlSessionManager.GetSessionWithoutSiteAffinity(db.DatabaseConnectionString);
		Dictionary<Guid, double> totalUsageBySiteId = ComputeUsageBySiteId(sessionWithoutSiteAffinity, sampleSiteId, exceptions);
		WriteUsageBySiteId(sessionWithoutSiteAffinity, totalUsageBySiteId, sampleSiteId, exceptions);
	}

	private static void WriteUsageBySiteId(IProjectServerSqlSession session, Dictionary<Guid, double> totalUsageBySiteId, Guid sampleSiteId, List<Exception> exceptions)
	{
		try
		{
			using IPlatformContext platformContext = ContextFactory.CreatePlatformContextAsSystemAccount(sampleSiteId, (SPUrlZone)0);
			platformContext.Dal.DBQuota.SetQuotaUsage(totalUsageBySiteId);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 3906)
			{
				ULS.SendTraceTag(6107544u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Failed to update usage estimates for database with connection string '{0}' because database is in read-only mode.", session.ConnectionStringForLogging);
			}
			else
			{
				ULS.SendTraceTag(6107545u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Failed to update usage estimates for database with connection string '{0}'. Exception: {1}", session.ConnectionStringForLogging, ex);
			}
			exceptions.Add(ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4482449u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Failed to update usage estimates for database with connection string '{0}'. Exception: {1}", session.ConnectionStringForLogging, ex2);
			exceptions.Add(ex2);
		}
	}

	private static Dictionary<Guid, double> ComputeUsageBySiteId(IProjectServerSqlSession session, Guid sampleSiteId, List<Exception> exceptions)
	{
		DataSet rowCountsBySiteIdDataSet = GetRowCountsBySiteIdDataSet(session, sampleSiteId, exceptions);
		Dictionary<SqlTable, Dictionary<Guid, int>> rowCountsBySiteId = GetRowCountsBySiteId(rowCountsBySiteIdDataSet);
		DataSet tableDataSizesInMbDataSet = GetTableDataSizesInMbDataSet(session, sampleSiteId, exceptions);
		Dictionary<SqlTable, double> tableSizesInMb = GetTableSizesInMb(tableDataSizesInMbDataSet);
		return GetTotalUsageBySiteId(rowCountsBySiteId, tableSizesInMb);
	}

	private static DataSet GetTableDataSizesInMbDataSet(IProjectServerSqlSession session, Guid sampleSiteId, List<Exception> exceptions)
	{
		try
		{
			using IPlatformContext platformContext = ContextFactory.CreatePlatformContextAsSystemAccount(sampleSiteId, (SPUrlZone)0);
			return platformContext.Dal.DBQuota.GetDatabaseUsageByTable();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(4482450u, ULSCat.msoulscat_WSS_Database, ex, "Failed to get table sizes for server with connection string '{0}'", session.ConnectionStringForLogging);
			exceptions.Add(ex);
			return null;
		}
	}

	private static DataSet GetRowCountsBySiteIdDataSet(IProjectServerSqlSession session, Guid sampleSiteId, List<Exception> exceptions)
	{
		try
		{
			using IPlatformContext platformContext = ContextFactory.CreatePlatformContextAsSystemAccount(sampleSiteId, (SPUrlZone)0);
			return platformContext.Dal.DBQuota.GetRowCountsBySiteId();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(4482451u, ULSCat.msoulscat_WSS_Database, ex, "Failed to get row counts by SiteId by table. Connection string '{0}'", session.ConnectionStringForLogging);
			exceptions.Add(ex);
			return null;
		}
	}

	private static Dictionary<SqlTable, double> GetTableSizesInMb(DataSet ds)
	{
		if (ds == null)
		{
			return new Dictionary<SqlTable, double>();
		}
		Dictionary<SqlTable, double> dictionary = new Dictionary<SqlTable, double>();
		DataTable dataTable = ds.Tables[0];
		foreach (DataRow row in dataTable.Rows)
		{
			SqlTable key = new SqlTable
			{
				SchemaName = row.Field<string>("SchemaName"),
				TableName = row.Field<string>("TableName")
			};
			double value = (double)row.Field<long>("DataKB") / 1024.0;
			dictionary[key] = value;
		}
		return dictionary;
	}

	private static Dictionary<SqlTable, Dictionary<Guid, int>> GetRowCountsBySiteId(DataSet ds)
	{
		if (ds == null)
		{
			return new Dictionary<SqlTable, Dictionary<Guid, int>>();
		}
		Dictionary<SqlTable, Dictionary<Guid, int>> dictionary = new Dictionary<SqlTable, Dictionary<Guid, int>>();
		foreach (DataTable table in ds.Tables)
		{
			foreach (DataRow row in table.Rows)
			{
				Guid key = row.Field<Guid>("SiteId");
				int value = row.Field<int>("RowCount");
				string schemaName = row.Field<string>("SchemaName");
				string tableName = row.Field<string>("TableName");
				SqlTable key2 = new SqlTable
				{
					SchemaName = schemaName,
					TableName = tableName
				};
				if (!dictionary.ContainsKey(key2))
				{
					dictionary[key2] = new Dictionary<Guid, int>();
				}
				dictionary[key2][key] = value;
			}
		}
		return dictionary;
	}

	private static Dictionary<Guid, double> GetTotalUsageBySiteId(Dictionary<SqlTable, Dictionary<Guid, int>> rowCountsByTableAndSiteId, Dictionary<SqlTable, double> tableUsage)
	{
		Dictionary<Guid, double> dictionary = new Dictionary<Guid, double>();
		foreach (SqlTable key in rowCountsByTableAndSiteId.Keys)
		{
			Dictionary<Guid, int> dictionary2 = rowCountsByTableAndSiteId[key];
			int num = dictionary2.Sum((KeyValuePair<Guid, int> x) => x.Value);
			if (num <= 0)
			{
				continue;
			}
			foreach (Guid key2 in dictionary2.Keys)
			{
				if (!dictionary.ContainsKey(key2))
				{
					dictionary[key2] = 0.0;
				}
				if (tableUsage.ContainsKey(key))
				{
					dictionary[key2] += (double)dictionary2[key2] * tableUsage[key] / (double)num;
				}
			}
		}
		return dictionary;
	}

	internal static Dictionary<SqlTable, Dictionary<Guid, int>> _uta_GetRowCountsBySiteId(DataSet ds)
	{
		return GetRowCountsBySiteId(ds);
	}

	internal static Dictionary<SqlTable, double> _uta_GetTableSizesInMb(DataSet ds)
	{
		return GetTableSizesInMb(ds);
	}

	internal static Dictionary<Guid, double> _uta_GetTotalUsageBySiteId(Dictionary<SqlTable, Dictionary<Guid, int>> rowCountsByTableAndSiteId, Dictionary<SqlTable, double> tableUsage)
	{
		return GetTotalUsageBySiteId(rowCountsByTableAndSiteId, tableUsage);
	}
}
