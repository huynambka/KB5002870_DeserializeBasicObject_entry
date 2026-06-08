using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.Server.Search.Query;

internal sealed class QueryLogQueue : IDisposable
{
	private const int MaxCharactersInUrl = 1024;

	internal const int MaxCharactersInQueryServerName = 256;

	private const int MaxCharactersInQueryString = 1024;

	private const int MaxCharactersInBestBetTitle = 100;

	private const int MaxCharactersInContextualScopeName = 100;

	private const int MaxCharactersInLocationName = 60;

	private const int MaxCharactersInUserName = 256;

	private const int MaxChararctersInDYM = 256;

	private const int MaxCharactersInScopes = 450;

	public const int FlushManually = -1;

	public const int IdAllocationSize = 1000;

	private const int BackOffTime = 500;

	private const int MaxTries = 10;

	private object m_tableLock = new object();

	private DataTable m_table = new DataTable();

	private SearchServiceApplication m_searchApp;

	private Thread m_queueWatcher;

	private bool m_disposed;

	private int m_maxQueueLength;

	private int m_maxInsertDelay;

	public int MaxQueueLength => m_maxQueueLength;

	public int MaxInsertDelayMilliseconds => m_maxInsertDelay;

	public int QueueLength
	{
		get
		{
			lock (m_tableLock)
			{
				return m_table.Rows.Count;
			}
		}
	}

	internal QueryLogQueue(SearchServiceApplication searchApp)
		: this(searchApp, -1, -1)
	{
	}

	internal QueryLogQueue(SearchServiceApplication searchApp, int maxQueueLength, int maxInsertDelay)
	{
		m_searchApp = searchApp;
		m_maxQueueLength = maxQueueLength;
		m_maxInsertDelay = maxInsertDelay;
		m_table.Columns.Add("clickId", typeof(long));
		m_table.Columns.Add("queryString", typeof(string));
		m_table.Columns.Add("clickedUrl", typeof(string));
		m_table.Columns.Add("clickedUrlRank", typeof(int));
		m_table.Columns.Add("searchTime", typeof(DateTime));
		m_table.Columns.Add("clickTime", typeof(DateTime));
		m_table.Columns.Add("numResults", typeof(int));
		m_table.Columns.Add("numBestBets", typeof(int));
		m_table.Columns.Add("numHighConf", typeof(int));
		m_table.Columns.Add("bestBet", typeof(string));
		m_table.Columns.Add("siteGuid", typeof(Guid));
		m_table.Columns.Add("scope", typeof(string));
		m_table.Columns.Add("advancedSearch", typeof(bool));
		m_table.Columns.Add("resultView", typeof(byte));
		m_table.Columns.Add("queryServer", typeof(string));
		m_table.Columns.Add("resultsUrl", typeof(string));
		m_table.Columns.Add("didYouMean", typeof(string));
		m_table.Columns.Add("numScopes", typeof(int));
		m_table.Columns.Add("continued", typeof(bool));
		m_table.Columns.Add("contextualScope", typeof(string));
		m_table.Columns.Add("contextualScopeUrl", typeof(string));
		m_table.Columns.Add("location", typeof(string));
		m_table.Columns.Add("lcid", typeof(int));
		m_table.Columns.Add("sessionId", typeof(Guid));
		m_table.Columns.Add("userName", typeof(string));
		m_table.Columns.Add("tenantId", typeof(Guid));
		m_table.Columns.Add("definitions", typeof(bool));
		m_table.Columns.Add("logType", typeof(byte));
		m_table.Columns.Add("clientType", typeof(byte));
		m_table.Columns.Add("queryGuid", typeof(Guid));
		if (m_maxInsertDelay > 0)
		{
			try
			{
				m_queueWatcher = new Thread(WatchQueue);
				m_queueWatcher.Start();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684877930u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Could not start thread to log queries to database:" + ex.Message);
				m_queueWatcher = null;
			}
		}
	}

	public void Dispose()
	{
		if (!m_disposed && m_queueWatcher != null)
		{
			m_queueWatcher.Abort();
			m_queueWatcher = null;
		}
		m_disposed = true;
	}

	public void AddQueryInfo(QueryInfo info)
	{
		int num = 0;
		if ((m_maxQueueLength != -1 && num >= m_maxQueueLength) || m_maxInsertDelay == 0)
		{
			FlushToDatabase();
		}
	}

	public void FlushToDatabase()
	{
		SqlConnection sqlConnection = OpenSqlConnection();
		try
		{
			FlushToDatabase(GetTable(ref m_table, m_tableLock), "MSSQLogUnprocessed", sqlConnection);
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			sqlConnection.Dispose();
		}
	}

	public void FlushToDatabase(DataTable logTable, string destTableName, SqlConnection connection)
	{
		if (logTable == null)
		{
			throw new ArgumentNullException("logTable");
		}
		if (logTable.Rows == null)
		{
			throw new ArgumentNullException("logTable.Rows");
		}
		if (connection == null)
		{
			throw new ArgumentNullException("connection");
		}
		SqlTransaction sqlTransaction = null;
		for (int i = 0; i < 10; i++)
		{
			try
			{
				if (logTable.Rows.Count <= 0)
				{
					return;
				}
				sqlTransaction = connection.BeginTransaction(IsolationLevel.Serializable);
				SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.TableLock, sqlTransaction);
				SqlBulkCopyColumnMappingCollection columnMappings = sqlBulkCopy.ColumnMappings;
				foreach (DataColumn column in logTable.Columns)
				{
					columnMappings.Add(new SqlBulkCopyColumnMapping(column.ColumnName, column.ColumnName));
				}
				sqlBulkCopy.BulkCopyTimeout = 5;
				sqlBulkCopy.DestinationTableName = destTableName;
				sqlBulkCopy.WriteToServer(logTable);
				sqlBulkCopy.Close();
				logTable.Rows.Clear();
				sqlTransaction.Commit();
				sqlTransaction = null;
				return;
			}
			catch (InvalidOperationException ex)
			{
				sqlTransaction?.Dispose();
				ULS.SendTraceTag(1731420978u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Could not flush query logging to database:" + ex.ToString());
				Thread.Sleep(500);
			}
			catch (SqlException ex2)
			{
				ULS.SendTraceTag(1731420979u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Could not flush query logging to database:" + ex2.ToString());
				if (ex2.Number == 1205 || ex2.Number == -2)
				{
					sqlTransaction?.Dispose();
					Thread.Sleep(500);
					continue;
				}
				throw;
			}
		}
		ULS.SendTraceTag(1684877931u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Unable to send query logs to database.");
	}

	private void WatchQueue()
	{
		while (true)
		{
			Thread.Sleep(m_maxInsertDelay);
			try
			{
				if (QueueLength > 0)
				{
					FlushToDatabase();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684877932u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Query log queue failed to flush records to database: " + ex.Message);
			}
		}
	}

	private SqlConnection OpenSqlConnection()
	{
		string searchAdminDatabaseConnectionString = m_searchApp.SearchAdminDatabaseConnectionString;
		SqlConnection sqlConnection = null;
		using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
		{
			sqlConnection = new SqlConnection(searchAdminDatabaseConnectionString);
			sqlConnection.Open();
			return sqlConnection;
		}
	}

	private static DataTable GetTable(ref DataTable sharedTable, object tableLock)
	{
		lock (tableLock)
		{
			DataTable result = sharedTable;
			sharedTable = ((sharedTable == null) ? null : sharedTable.Clone());
			return result;
		}
	}
}
