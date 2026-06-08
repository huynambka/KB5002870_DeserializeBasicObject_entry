using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Data;

internal class SqlSession
{
	private class SqlSessionFailoverData
	{
		internal bool HasFailedOver { get; set; }

		internal DateTime FirstFailoverTime { get; set; }

		internal SqlSessionFailoverData(bool failedOver = false)
		{
			HasFailedOver = failedOver;
			FirstFailoverTime = DateTime.UtcNow;
		}
	}

	internal enum SPSqlServerEngineEdition
	{
		Unknown = -1,
		Personal = 1,
		Standard = 2,
		Enterprise = 3,
		Express = 4,
		SqlAzure = 5,
		SqlAzureMI = 8
	}

	private class DummyDatabaseConcurrencyMonitor : IDisposable
	{
		internal DummyDatabaseConcurrencyMonitor()
		{
		}

		void IDisposable.Dispose()
		{
		}
	}

	protected const int DefaultScriptCommandTimeout = 0;

	protected internal const int ConnectionStringMaxNameLength = 128;

	private const int MaxTableNames = 2000;

	private const int c_MaximumRetryCount = 2;

	private const int c_MaximumRetryCountForAzure = 5;

	private const SPFeatureId c_DefaultQosFeatureId = SPFeatureId.SPDatabase_SqlSessionUnknown;

	private const string s_DefaultCollation = "Latin1_General_CI_AS_KS_WS";

	private SafeSqlConnectionStringBuilder m_ConnectionStringBuilder;

	private string m_EffectiveConnectionString;

	private SqlSessionIdentity m_Identity;

	private SPFeatureId m_QosFeatureId;

	private static SqlExceptionNumber s_LastFatalSqlException = SqlExceptionNumber.None;

	private static DateTime s_LastFatalSqlExceptionTime = new DateTime(1900, 1, 1);

	private int m_MinimumCommandTimeout;

	private bool m_ReadOnlyIntent;

	private bool m_SecurityOnOperationCheck;

	private bool? m_IsSqlAzure;

	private SqlPartitionKey m_partitionKey;

	private static Regex s_StatsRegex = new Regex("Table \\'(?<table>.+)\\'\\. Scan count (?<scan>[0-9]+)\\, logical reads (?<log>[0-9]+)\\, physical reads (?<phys>[0-9]+)\\, read-ahead reads (?<ahead>[0-9]+)\\, lob logical reads (?<loblog>[0-9]+)\\, lob physical reads (?<lobphy>[0-9]+)\\, lob read-ahead reads (?<lobahead>[0-9]+)\\.", RegexOptions.Compiled);

	private string m_Caller;

	private string m_RoutingDestination;

	private static ConcurrentDictionary<string, SqlSessionFailoverData> s_FailoverData = new ConcurrentDictionary<string, SqlSessionFailoverData>();

	private static readonly ConcurrentDictionary<string, SPSqlServerEngineEdition> s_SqlEdition = new ConcurrentDictionary<string, SPSqlServerEngineEdition>();

	private static string[] s_keywords = new string[0];

	private static string[] s_sprocs = new string[0];

	private bool m_InStripBlock;

	private static int s_defaultMaxRecommendedCommandTextLength = 40000;

	private static Regex s_RegexClause = new Regex("password\\s*=\\s*N*'.*'", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static Regex s_RegexText = new Regex("N*'.*'", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static Regex s_RegexAzureServer = new Regex("\\.database\\.(\\w)+\\.(\\w)+$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	protected virtual int MaximumRetryCount
	{
		get
		{
			if (m_IsSqlAzure.HasValue && m_IsSqlAzure.Value)
			{
				return 5;
			}
			return 2;
		}
	}

	public string RoutingDestination
	{
		get
		{
			return m_RoutingDestination;
		}
		internal set
		{
			m_RoutingDestination = value;
		}
	}

	public static string DefaultCollation => "Latin1_General_CI_AS_KS_WS";

	internal bool LogQueries { get; set; }

	public SqlPartitionKey PartitionKey => m_partitionKey;

	public int MinimumCommandTimeout
	{
		get
		{
			return m_MinimumCommandTimeout;
		}
		set
		{
			if (m_MinimumCommandTimeout != value)
			{
				m_MinimumCommandTimeout = value;
			}
		}
	}

	public int ConnectionTimeout
	{
		get
		{
			return m_ConnectionStringBuilder.ConnectTimeout;
		}
		set
		{
			if (m_ConnectionStringBuilder.ConnectTimeout != value)
			{
				m_ConnectionStringBuilder.ConnectTimeout = value;
				m_EffectiveConnectionString = null;
			}
		}
	}

	internal string ConnectionString => EffectiveConnectionString();

	internal virtual bool IsSqlAzure
	{
		get
		{
			if (!m_IsSqlAzure.HasValue)
			{
				m_IsSqlAzure = IsSqlEngineEdition(SPSqlServerEngineEdition.SqlAzure);
			}
			return m_IsSqlAzure.Value;
		}
		set
		{
			m_IsSqlAzure = value;
		}
	}

	internal bool IsSqlAzureMI => IsSqlEngineEdition(SPSqlServerEngineEdition.SqlAzureMI);

	internal bool IsSqlIntegratedSecurity => m_ConnectionStringBuilder.IntegratedSecurity;

	public int MaxRecommendedCommandTextLength { get; set; }

	protected bool AsynchronousProcessing
	{
		get
		{
			return m_ConnectionStringBuilder.AsynchronousProcessing;
		}
		set
		{
			if (m_ConnectionStringBuilder.AsynchronousProcessing != value)
			{
				m_ConnectionStringBuilder.AsynchronousProcessing = value;
				m_EffectiveConnectionString = null;
			}
		}
	}

	public event Action<SqlSession, SqlCommand> OnExecuteCommandEvent;

	public SqlSession(string connectionString, SqlPartitionKey partKey = null)
		: this(connectionString, SqlSessionIdentity.Process, partKey)
	{
	}

	public SqlSession(string connectionString, SPFeatureId qosFeatureId, bool? isSqlAzure = null)
		: this(new SafeSqlConnectionStringBuilder(connectionString), SqlSessionIdentity.Process, 0, bindReqGuid: true, isSqlAzure, qosFeatureId)
	{
	}

	public SqlSession(string connectionString, SqlSessionIdentity identity, SqlPartitionKey partKey = null)
		: this(connectionString, identity, 0, bindReqGuid: true, null, partKey)
	{
	}

	public SqlSession(string connectionString, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, SqlPartitionKey partKey = null)
		: this(new SafeSqlConnectionStringBuilder(connectionString), identity, minCmdTimeout, bindReqGuid, null, partKey)
	{
	}

	public SqlSession(string connectionString, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, bool? isSqlAzure, SqlPartitionKey partKey = null)
		: this(new SafeSqlConnectionStringBuilder(connectionString), identity, minCmdTimeout, bindReqGuid, isSqlAzure, partKey)
	{
	}

	public SqlSession(string connectionString, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, bool? isSqlAzure, SPFeatureId qosFeatureId, SqlPartitionKey partKey = null)
		: this(new SafeSqlConnectionStringBuilder(connectionString), identity, minCmdTimeout, bindReqGuid, isSqlAzure, qosFeatureId, partKey)
	{
	}

	public SqlSession(SqlConnectionStringBuilder connectionStringBuilder, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, bool? isSqlAzure, SqlPartitionKey partitionKey = null)
		: this(new SafeSqlConnectionStringBuilder(connectionStringBuilder), identity, minCmdTimeout, bindReqGuid, isSqlAzure, partitionKey)
	{
	}

	public SqlSession(SafeSqlConnectionStringBuilder connectionStringBuilder, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, bool? isSqlAzure, SqlPartitionKey partitionKey = null)
		: this(connectionStringBuilder, identity, minCmdTimeout, bindReqGuid, isSqlAzure, SPFeatureId.SPDatabase_SqlSessionUnknown, partitionKey)
	{
	}

	public SqlSession(SafeSqlConnectionStringBuilder connectionStringBuilder, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, bool? isSqlAzure, SPFeatureId qosFeatureId, SqlPartitionKey partitionKey = null)
	{
		if (connectionStringBuilder == null)
		{
			throw new ArgumentNullException("connectionStringBuilder");
		}
		m_ConnectionStringBuilder = connectionStringBuilder;
		if (identity != SqlSessionIdentity.Process && SqlSessionIdentity.Current != identity)
		{
			throw new InvalidEnumArgumentException("identity", (int)identity, typeof(SqlSessionIdentity));
		}
		m_Identity = identity;
		m_partitionKey = partitionKey;
		m_MinimumCommandTimeout = minCmdTimeout;
		MaxRecommendedCommandTextLength = s_defaultMaxRecommendedCommandTextLength;
		m_EffectiveConnectionString = null;
		m_IsSqlAzure = isSqlAzure;
		m_ReadOnlyIntent = m_ConnectionStringBuilder.ReadOnlyIntent;
		if (string.IsNullOrEmpty(m_ConnectionStringBuilder.ApplicationName) || m_ConnectionStringBuilder.ApplicationName.Equals(".Net SqlClient Data Provider", StringComparison.Ordinal))
		{
			string text = string.Format(CultureInfo.InvariantCulture, "SqlSession[{0}][{1}][{2}]", new object[3]
			{
				Process.GetCurrentProcess().ProcessName,
				AppDomain.CurrentDomain.Id,
				m_ConnectionStringBuilder.InitialCatalog
			});
			if (text.Length > 128)
			{
				text = text.Substring(0, 128);
			}
			m_ConnectionStringBuilder.ApplicationName = text;
		}
		m_QosFeatureId = qosFeatureId;
	}

	public SqlSession(SqlSession session)
	{
		m_ConnectionStringBuilder = session.m_ConnectionStringBuilder;
		m_EffectiveConnectionString = null;
		m_Identity = session.m_Identity;
		m_MinimumCommandTimeout = session.m_MinimumCommandTimeout;
		MaxRecommendedCommandTextLength = session.MaxRecommendedCommandTextLength;
		m_partitionKey = session.m_partitionKey;
	}

	public static SqlSession GetSession(string connectionString)
	{
		return new SqlSession(connectionString, SqlSessionIdentity.Process);
	}

	public static SqlSession GetSession(string connectionString, SPFeatureId qosFeatureId)
	{
		return new SqlSession(connectionString, qosFeatureId);
	}

	public static SqlSession GetSession(string connectionString, SqlSessionIdentity identity)
	{
		return new SqlSession(connectionString, identity);
	}

	internal void StripSqlAzureNonCompliantTextFromCommand(SqlCommand command)
	{
	}

	internal string StripSqlAzureNonCompliantText(string sLine)
	{
		if (sLine.IndexOf("DELETE_SQL_AZURE_START", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			m_InStripBlock = true;
			return "";
		}
		if (sLine.IndexOf("DELETE_SQL_AZURE_END", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			m_InStripBlock = false;
			return "";
		}
		if (m_InStripBlock)
		{
			return "";
		}
		if (sLine.IndexOf("DELETE_SQL_AZURE", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "";
		}
		string[] array = s_sprocs;
		foreach (string value in array)
		{
			if (sLine.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return "";
			}
		}
		string[] array2 = s_keywords;
		foreach (string oldValue in array2)
		{
			sLine = sLine.Replace(oldValue, "");
		}
		return sLine;
	}

	internal string StripSqlLocalNonCompliantText(string sLine)
	{
		if (sLine.IndexOf("DELETE_SQL_LOCAL_START", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			m_InStripBlock = true;
			return "";
		}
		if (sLine.IndexOf("DELETE_SQL_LOCAL_END", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			m_InStripBlock = false;
			return "";
		}
		if (m_InStripBlock)
		{
			return "";
		}
		if (sLine.IndexOf("DELETE_SQL_LOCAL", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "";
		}
		return sLine;
	}

	internal virtual bool ShouldRetryForException(SqlException se)
	{
		return ShouldRetryForException(se, retryForDeadlock: false);
	}

	internal virtual bool ShouldRetryForException(SqlException se, bool retryForDeadlock)
	{
		if (!ShouldRetryForException(m_IsSqlAzure.HasValue && m_IsSqlAzure.Value, se))
		{
			if (retryForDeadlock)
			{
				if (se.Number != 1205)
				{
					return se.Number == 233;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	internal static bool ShouldRetryForException(bool isSqlAzure, SqlException se)
	{
		switch (se.Number)
		{
		case 52:
		case 53:
		case 64:
		case 121:
		case 10060:
		case 40143:
		case 40613:
			if (isSqlAzure)
			{
				return true;
			}
			return false;
		case 258:
		case 10053:
		case 10054:
		case 40197:
			return true;
		case 40501:
		case 40553:
			return false;
		default:
			return false;
		}
	}

	private bool IsSqlEngineEdition(SPSqlServerEngineEdition sqlEdition)
	{
		bool result = false;
		string dataSource = m_ConnectionStringBuilder.DataSource;
		if (s_SqlEdition.TryGetValue(dataSource, out var value))
		{
			return value == sqlEdition;
		}
		string key = "InIsSqlEdition" + sqlEdition;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			if (current.Items.Contains(key))
			{
				return false;
			}
			current.Items.Add(key, true);
		}
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(EffectiveConnectionString());
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					sqlConnection.Open();
				}
				int num = 0;
				using (SqlCommand sqlCommand = new SqlCommand("SELECT(SERVERPROPERTY('EngineEdition'))"))
				{
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.Connection = sqlConnection;
					using (GetDatabaseConcurrencyMonitorScope())
					{
						using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
						if (sqlDataReader.Read())
						{
							num = sqlDataReader.GetInt32(0);
						}
						result = num == (int)sqlEdition;
					}
				}
				if (Enum.IsDefined(typeof(SPSqlServerEngineEdition), num))
				{
					s_SqlEdition.TryAdd(dataSource, (SPSqlServerEngineEdition)num);
				}
				else
				{
					s_SqlEdition.TryAdd(dataSource, SPSqlServerEngineEdition.Unknown);
				}
			}
			catch (Exception exception)
			{
				ULS.SendTraceTag(1856091u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Could not determine SQL engine edition");
				LogException(exception, sqlConnection);
				return false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1802055784u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Could not determine SQL engine edition: {0}", ex);
			return false;
		}
		finally
		{
			current?.Items.Remove(key);
		}
		return result;
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public int ExecuteNonQuery(SqlCommand command, SqlPartitionKey partKey)
	{
		SqlPartitionKey partitionKey = m_partitionKey;
		try
		{
			m_partitionKey = partKey;
			return ExecuteNonQuery(command);
		}
		finally
		{
			m_partitionKey = partitionKey;
		}
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public int ExecuteNonQuery(SqlCommand command)
	{
		return ExecuteNonQuery(command, (SqlInfoMessageEventHandler)null);
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public int ExecuteNonQuery(SqlCommand command, SqlInfoMessageEventHandler handler)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		int result = -1;
		SqlConnection sqlConnection = null;
		int retries = 0;
		bool flag = false;
		if (command == null)
		{
			throw new ArgumentNullException("command");
		}
		if (IsSqlAzure)
		{
			StripSqlAzureNonCompliantTextFromCommand(command);
		}
		checked
		{
			try
			{
				do
				{
					SqlQueryData val = new SqlQueryData();
					bool flag2 = false;
					try
					{
						SqlQueryData.SaveToThreadContext(val);
						val.Retries = retries;
						SPExecutionTimeCounter val2 = new SPExecutionTimeCounter();
						try
						{
							sqlConnection = OpenConnection();
							flag2 = true;
							val.ClientConnectionId = sqlConnection.ClientConnectionId;
						}
						finally
						{
							if (val2 != null)
							{
								val.ConnectionDuration = Convert.ToDouble(val2.Value, CultureInfo.InvariantCulture);
								val2.Dispose();
							}
						}
						if (handler != null)
						{
							sqlConnection.InfoMessage += handler;
						}
						command.Connection = sqlConnection;
						OnPreExecuteCommandInternal(command);
						using (GetDatabaseConcurrencyMonitorScope())
						{
							result = command.ExecuteNonQuery();
						}
						flag = false;
					}
					catch (SqlException ex)
					{
						if (ShouldRetryForException(ex) && retries++ < MaximumRetryCount)
						{
							LogException(ex, command, bWillRetry: true);
							CloseConnection(sqlConnection);
							flag = true;
							continue;
						}
						if (!flag2 || IsConnectionException(ex))
						{
							val.ConnectionExceptions += 1;
						}
						else
						{
							val.QueryExceptions += 1;
						}
						val.ExceptionNumber = ex.Number;
						throw;
					}
					finally
					{
						OnPostExecuteCommand(command, val);
						val.Dispose();
					}
				}
				while (flag);
				return result;
			}
			catch (Exception exception)
			{
				LogException(exception, command);
				throw;
			}
			finally
			{
				command.Connection = null;
				CloseConnection(sqlConnection);
			}
		}
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public void ExecuteBulkCopy(DataTable table, string tableName, SqlBulkCopyColumnMapping[] columnMappings, bool setIdentityInsertOn)
	{
		SqlConnection sqlConnection = OpenConnection();
		try
		{
			ThrowForWrongAuthMode();
			SqlBulkCopyOptions bulkCopyOptions = (setIdentityInsertOn ? SqlBulkCopyOptions.KeepIdentity : SqlBulkCopyOptions.Default);
			using SqlBulkCopy sqlBulkCopy = CreateSqlBulkCopy(sqlConnection, bulkCopyOptions);
			sqlBulkCopy.BulkCopyTimeout = 0;
			sqlBulkCopy.DestinationTableName = tableName;
			if (columnMappings != null)
			{
				foreach (SqlBulkCopyColumnMapping bulkCopyColumnMapping in columnMappings)
				{
					sqlBulkCopy.ColumnMappings.Add(bulkCopyColumnMapping);
				}
			}
			using (GetDatabaseConcurrencyMonitorScope())
			{
				sqlBulkCopy.WriteToServer(table);
			}
		}
		catch (Exception exception)
		{
			try
			{
				LogException(exception, sqlConnection);
			}
			finally
			{
				CloseConnection(sqlConnection);
			}
			throw;
		}
		finally
		{
			CloseConnection(sqlConnection);
		}
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public void ExecuteBulkCopy(DataTable table, string tableName, SqlBulkCopyColumnMapping[] columnMappings, SqlBulkCopyOptions options, int timeOut)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		SqlConnection sqlConnection = OpenConnection();
		try
		{
			using SqlBulkCopy sqlBulkCopy = CreateSqlBulkCopy(sqlConnection, options);
			sqlBulkCopy.BulkCopyTimeout = timeOut;
			sqlBulkCopy.DestinationTableName = tableName;
			if (columnMappings != null)
			{
				foreach (SqlBulkCopyColumnMapping bulkCopyColumnMapping in columnMappings)
				{
					sqlBulkCopy.ColumnMappings.Add(bulkCopyColumnMapping);
				}
			}
			SqlQueryData val = new SqlQueryData();
			try
			{
				using (GetDatabaseConcurrencyMonitorScope())
				{
					sqlBulkCopy.WriteToServer(table);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception exception)
		{
			try
			{
				LogException(exception, sqlConnection);
			}
			finally
			{
				CloseConnection(sqlConnection);
			}
			throw;
		}
		finally
		{
			CloseConnection(sqlConnection);
		}
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public void ExecuteBulkCopy(DataTable table, string tableName, SqlBulkCopyColumnMapping[] columnMappings, SqlBulkCopyOptions options)
	{
		ExecuteBulkCopy(table, tableName, columnMappings, options, 0);
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public void ExecuteBulkCopy(DataRow[] rows, string tableName, SqlBulkCopyColumnMapping[] columnMappings, SqlBulkCopyOptions options, int timeOut)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		SqlConnection sqlConnection = OpenConnection();
		try
		{
			using SqlBulkCopy sqlBulkCopy = CreateSqlBulkCopy(sqlConnection, options);
			sqlBulkCopy.BulkCopyTimeout = timeOut;
			sqlBulkCopy.DestinationTableName = tableName;
			if (columnMappings != null)
			{
				foreach (SqlBulkCopyColumnMapping bulkCopyColumnMapping in columnMappings)
				{
					sqlBulkCopy.ColumnMappings.Add(bulkCopyColumnMapping);
				}
			}
			SqlQueryData val = new SqlQueryData();
			try
			{
				using (GetDatabaseConcurrencyMonitorScope())
				{
					sqlBulkCopy.WriteToServer(rows);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception exception)
		{
			try
			{
				LogException(exception, sqlConnection);
			}
			finally
			{
				CloseConnection(sqlConnection);
			}
			throw;
		}
		finally
		{
			CloseConnection(sqlConnection);
		}
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public void ExecuteBulkCopy(DataRow[] rows, string tableName, SqlBulkCopyColumnMapping[] columnMappings, SqlBulkCopyOptions options)
	{
		ExecuteBulkCopy(rows, tableName, columnMappings, options, 0);
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public void ExecuteBulkCopy(IDataReader reader, string tableName, SqlBulkCopyOptions options, SqlBulkCopyColumnMapping[] columnMappings, bool enableStreaming, int batchSize, int timeOut)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		SqlConnection sqlConnection = OpenConnection();
		try
		{
			using SqlBulkCopy sqlBulkCopy = CreateSqlBulkCopy(sqlConnection, options);
			if (columnMappings != null)
			{
				foreach (SqlBulkCopyColumnMapping bulkCopyColumnMapping in columnMappings)
				{
					sqlBulkCopy.ColumnMappings.Add(bulkCopyColumnMapping);
				}
			}
			sqlBulkCopy.EnableStreaming = enableStreaming;
			sqlBulkCopy.BatchSize = batchSize;
			sqlBulkCopy.BulkCopyTimeout = timeOut;
			sqlBulkCopy.DestinationTableName = tableName;
			SqlQueryData val = new SqlQueryData();
			try
			{
				using (GetDatabaseConcurrencyMonitorScope())
				{
					sqlBulkCopy.WriteToServer(reader);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception exception)
		{
			try
			{
				LogException(exception, sqlConnection);
			}
			finally
			{
				CloseConnection(sqlConnection);
			}
			throw;
		}
		finally
		{
			CloseConnection(sqlConnection);
		}
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public void ExecuteBulkCopy(IDataReader reader, string tableName, SqlBulkCopyOptions options, SqlBulkCopyColumnMapping[] columnMappings, int timeOut)
	{
		ExecuteBulkCopy(reader, tableName, options, columnMappings, enableStreaming: false, 0, timeOut);
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public void ExecuteBulkCopy(IDataReader reader, string tableName, SqlBulkCopyOptions options)
	{
		ExecuteBulkCopy(reader, tableName, options, null, 0);
	}

	public SqlDataReader ExecuteReader(SqlCommand command)
	{
		return ExecuteReader(command, retryForDeadLock: false);
	}

	public SPSqlDataReader ExecuteSPReader(SqlCommand command)
	{
		SqlDataReader sqlDataReader = ExecuteReader(command);
		if (sqlDataReader != null)
		{
			return new SPSqlDataReader(sqlDataReader);
		}
		return null;
	}

	public SqlDataReader ExecuteReader(SqlCommand command, bool retryForDeadLock)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SqlQueryData val = null;
		bool flag = true;
		flag = false;
		try
		{
			if (!flag)
			{
				SPMonitoredScope current = SPMonitoredScope.Current;
				if (val == null)
				{
					flag = true;
					val = new SqlQueryData();
				}
			}
			else
			{
				val = new SqlQueryData();
			}
			return ExecuteReader(command, CommandBehavior.Default, val, retryForDeadLock);
		}
		finally
		{
			if (flag && val != null)
			{
				val.Dispose();
			}
		}
	}

	public SPSqlDataReader ExecuteSPReader(SqlCommand command, bool retryForDeadLock)
	{
		SqlDataReader sqlDataReader = ExecuteReader(command, retryForDeadLock);
		if (sqlDataReader != null)
		{
			return new SPSqlDataReader(sqlDataReader);
		}
		return null;
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public SqlDataReader ExecuteReader(SqlCommand command, CommandBehavior behavior, SqlPartitionKey partKey)
	{
		SqlPartitionKey partitionKey = m_partitionKey;
		try
		{
			m_partitionKey = partKey;
			return ExecuteReader(command, behavior);
		}
		finally
		{
			m_partitionKey = partitionKey;
		}
	}

	public SPSqlDataReader ExecuteSPReader(SqlCommand command, CommandBehavior behavior, SqlPartitionKey partKey)
	{
		SqlDataReader sqlDataReader = ExecuteReader(command, behavior, partKey);
		if (sqlDataReader != null)
		{
			return new SPSqlDataReader(sqlDataReader);
		}
		return null;
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public SqlDataReader ExecuteReader(SqlCommand command, CommandBehavior behavior)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SqlQueryData val = null;
		bool flag = true;
		flag = false;
		try
		{
			if (!flag)
			{
				SPMonitoredScope current = SPMonitoredScope.Current;
				if (val == null)
				{
					flag = true;
					val = new SqlQueryData();
				}
			}
			else
			{
				val = new SqlQueryData();
			}
			return ExecuteReader(command, behavior, val, retryForDeadLock: false);
		}
		finally
		{
			if (flag && val != null)
			{
				val.Dispose();
			}
		}
	}

	public SPSqlDataReader ExecuteSPReader(SqlCommand command, CommandBehavior behavior)
	{
		SqlDataReader sqlDataReader = ExecuteReader(command, behavior);
		if (sqlDataReader != null)
		{
			return new SPSqlDataReader(sqlDataReader);
		}
		return null;
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	internal SqlDataReader ExecuteReader(SqlCommand command, CommandBehavior behavior, SqlQueryData monitoringData)
	{
		return ExecuteReader(command, behavior, monitoringData, retryForDeadLock: false);
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	internal SqlDataReader ExecuteReader(SqlCommand command, CommandBehavior behavior, SqlQueryData monitoringData, bool retryForDeadLock)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		SqlDataReader result = null;
		int retries = 0;
		bool flag = false;
		SqlConnection sqlConnection = null;
		if (command == null)
		{
			throw new ArgumentNullException("command");
		}
		if (IsSqlAzure)
		{
			StripSqlAzureNonCompliantTextFromCommand(command);
		}
		OnExecuteReader(ref behavior);
		SqlQueryData.SaveToThreadContext(monitoringData);
		checked
		{
			try
			{
				do
				{
					bool flag2 = false;
					try
					{
						ThrowForWrongAuthMode();
						monitoringData.Retries = retries;
						SPExecutionTimeCounter val = new SPExecutionTimeCounter();
						try
						{
							sqlConnection = OpenConnection();
							flag2 = true;
							monitoringData.ClientConnectionId = sqlConnection.ClientConnectionId;
						}
						finally
						{
							if (val != null)
							{
								monitoringData.ConnectionDuration = Convert.ToDouble(val.Value, CultureInfo.InvariantCulture);
								val.Dispose();
							}
						}
						command.Connection = sqlConnection;
						OnPreExecuteCommandInternal(command);
						using (GetDatabaseConcurrencyMonitorScope())
						{
							result = command.ExecuteReader(behavior);
						}
						flag = false;
					}
					catch (SqlException ex)
					{
						if (ShouldRetryForException(ex, retryForDeadLock) && retries++ < MaximumRetryCount)
						{
							LogException(ex, command, bWillRetry: true);
							CloseConnection(sqlConnection);
							flag = true;
							continue;
						}
						if (!flag2 || IsConnectionException(ex))
						{
							monitoringData.ConnectionExceptions += 1;
						}
						else
						{
							monitoringData.QueryExceptions += 1;
						}
						monitoringData.ExceptionNumber = ex.Number;
						throw;
					}
					finally
					{
						OnPostExecuteCommand(command, monitoringData);
					}
				}
				while (flag);
				return result;
			}
			catch (Exception exception)
			{
				try
				{
					LogException(exception, command);
				}
				finally
				{
					command.Connection = null;
					CloseConnection(sqlConnection);
				}
				throw;
			}
		}
	}

	internal List<SPSqlRowset> ExecuteReaderWithValues(SqlCommand command, CommandBehavior behavior = CommandBehavior.SequentialAccess)
	{
		List<SPSqlRowset> rowsets = new List<SPSqlRowset>();
		ThrowForWrongAuthMode();
		ProcessRetryableSqlCommand(command, retryForDeadlock: true, delegate(SqlCommand cmd)
		{
			using SqlDataReader sqlDataReader = cmd.ExecuteReader(behavior);
			do
			{
				List<object[]> list = new List<object[]>();
				while (sqlDataReader.Read())
				{
					object[] array = new object[sqlDataReader.FieldCount];
					if (array.Length != sqlDataReader.GetValues(array))
					{
						throw new InvalidOperationException();
					}
					list.Add(array);
				}
				rowsets.Add(new SPSqlRowset(list.ToArray()));
			}
			while (sqlDataReader.NextResult());
		});
		return rowsets;
	}

	public void ExecuteScript(string path)
	{
		ExecuteScript(path, 0);
	}

	public void ExecuteScript(string path, int commandTimeout)
	{
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		using StreamReader textReader = File.OpenText(path);
		ExecuteScript(textReader, commandTimeout);
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public void ExecuteScript(TextReader textReader, int commandTimeout)
	{
		if (textReader == null)
		{
			throw new ArgumentNullException("textReader");
		}
		ThrowForWrongAuthMode();
		using SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection = OpenConnection();
		try
		{
			sqlCommand.CommandTimeout = commandTimeout;
			sqlCommand.Connection = sqlConnection;
			StringBuilder stringBuilder = new StringBuilder();
			string text;
			do
			{
				text = textReader.ReadLine();
				if (text == null || text.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
				{
					if (0 < stringBuilder.Length)
					{
						sqlCommand.CommandText = stringBuilder.ToString();
						sqlCommand.CommandType = CommandType.Text;
						OnPreExecuteCommandInternal(sqlCommand);
						using (GetDatabaseConcurrencyMonitorScope())
						{
							sqlCommand.ExecuteNonQuery();
						}
						stringBuilder.Length = 0;
					}
				}
				else if (0 < text.Length || 0 < stringBuilder.Length)
				{
					text = ((!IsSqlAzure) ? StripSqlLocalNonCompliantText(text) : StripSqlAzureNonCompliantText(text));
					stringBuilder.Append(text);
					stringBuilder.Append("\r\n");
				}
			}
			while (text != null);
		}
		catch (Exception exception)
		{
			LogException(exception, sqlCommand);
			throw;
		}
		finally
		{
			CloseConnection(sqlConnection);
		}
	}

	public int Fill(DataSet dataSet, SqlCommand selectCommand, bool retryForDeadlock = false)
	{
		return Fill(dataSet, 0, 0, "Table", selectCommand, retryForDeadlock);
	}

	public int Fill(DataSet dataSet, string sourceTable, SqlCommand selectCommand, bool retryForDeadlock = false)
	{
		return Fill(dataSet, 0, 0, sourceTable, selectCommand, retryForDeadlock);
	}

	public int Fill(DataSet dataSet, int startRecord, int maxRecords, string sourceTable, SqlCommand selectCommand, bool retryForDeadlock = false)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		if (dataSet == null)
		{
			throw new ArgumentNullException("dataSet");
		}
		if (sourceTable == null)
		{
			throw new ArgumentNullException("sourceTable");
		}
		if (selectCommand == null)
		{
			throw new ArgumentNullException("selectCommand");
		}
		int result = -1;
		bool flag = false;
		int retries = 0;
		SqlQueryData val = new SqlQueryData();
		checked
		{
			try
			{
				SqlQueryData.SaveToThreadContext(val);
				SqlDataAdapter sqlDataAdapter = null;
				SqlConnection sqlConnection = null;
				bool flag2 = false;
				try
				{
					do
					{
						try
						{
							val.Retries = retries;
							SPExecutionTimeCounter val2 = new SPExecutionTimeCounter();
							try
							{
								sqlConnection = OpenConnection();
								flag2 = true;
							}
							finally
							{
								if (val2 != null)
								{
									val.ConnectionDuration = Convert.ToDouble(val2.Value, CultureInfo.InvariantCulture);
									val2.Dispose();
								}
							}
							selectCommand.Connection = sqlConnection;
							OnPreExecuteCommandInternal(selectCommand);
							sqlDataAdapter = new SqlDataAdapter(selectCommand);
							using (GetDatabaseConcurrencyMonitorScope())
							{
								result = sqlDataAdapter.Fill(dataSet, startRecord, maxRecords, sourceTable);
							}
							flag = false;
						}
						catch (SqlException ex)
						{
							if (ShouldRetryForException(ex, retryForDeadlock) && retries++ < MaximumRetryCount)
							{
								LogException(ex, selectCommand, bWillRetry: true);
								CloseConnection(sqlConnection);
								flag = true;
								continue;
							}
							if (!flag2 || IsConnectionException(ex))
							{
								val.ConnectionExceptions += 1;
							}
							else
							{
								val.QueryExceptions += 1;
							}
							val.ExceptionNumber = ex.Number;
							throw;
						}
						finally
						{
							OnPostExecuteCommand(selectCommand, val);
						}
					}
					while (flag);
					return result;
				}
				catch (Exception exception)
				{
					LogException(exception, selectCommand);
					throw;
				}
				finally
				{
					selectCommand.Connection = null;
					CloseConnection(sqlConnection);
					sqlDataAdapter?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public void Fill(DataSet dataset, string[] tables, SqlCommand command, CommandBehavior behavior, bool retryForDeadlock = false)
	{
		if (command == null)
		{
			throw new ArgumentNullException("command");
		}
		OnExecuteReader(ref behavior);
		ProcessRetryableSqlCommand(command, retryForDeadlock, delegate(SqlCommand cmd)
		{
			using SqlDataReader reader = cmd.ExecuteReader(behavior);
			using SPSqlDataReader sPSqlDataReader = new SPSqlDataReader(reader);
			IEnumerable<string> enumerable = TableNameEnumerator(tables);
			foreach (string item in enumerable)
			{
				DataTable dataTable;
				if (dataset.Tables.Contains(item))
				{
					dataTable = dataset.Tables[item];
				}
				else
				{
					dataTable = new DataTable
					{
						Locale = dataset.Locale,
						TableName = item
					};
					dataset.Tables.Add(dataTable);
				}
				dataTable.Load(sPSqlDataReader);
				if (sPSqlDataReader.IsClosed)
				{
					break;
				}
			}
		});
	}

	private static IEnumerable<string> TableNameEnumerator(string[] tables)
	{
		try
		{
			for (int i = 0; i < tables.Length; i++)
			{
				yield return tables[i];
			}
		}
		finally
		{
		}
		for (int tableIndex = tables.Length; tableIndex < 2000; tableIndex = checked(tableIndex + 1))
		{
			yield return string.Format(CultureInfo.InvariantCulture, "Table{0}", new object[1] { tableIndex });
		}
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "DataSets with more that {0} tables are not supported.", new object[1] { 2000 }));
	}

	private void ProcessRetryableSqlCommand(SqlCommand command, bool retryForDeadlock, Action<SqlCommand> commandAction)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		int retries = 0;
		bool flag = false;
		SqlConnection sqlConnection = null;
		if (IsSqlAzure)
		{
			StripSqlAzureNonCompliantTextFromCommand(command);
		}
		checked
		{
			try
			{
				do
				{
					SqlQueryData val = new SqlQueryData();
					bool flag2 = false;
					try
					{
						SqlQueryData.SaveToThreadContext(val);
						val.Retries = retries;
						SPExecutionTimeCounter val2 = new SPExecutionTimeCounter();
						try
						{
							sqlConnection = OpenConnection();
							flag2 = true;
						}
						finally
						{
							if (val2 != null)
							{
								val.ConnectionDuration = Convert.ToDouble(val2.Value, CultureInfo.InvariantCulture);
								val2.Dispose();
							}
						}
						command.Connection = sqlConnection;
						OnPreExecuteCommandInternal(command);
						using (GetDatabaseConcurrencyMonitorScope())
						{
							commandAction(command);
						}
						flag = false;
					}
					catch (SqlException ex)
					{
						if (ShouldRetryForException(ex, retryForDeadlock) && retries++ < MaximumRetryCount)
						{
							LogException(ex, command, bWillRetry: true);
							CloseConnection(sqlConnection);
							flag = true;
							continue;
						}
						if (!flag2 || IsConnectionException(ex))
						{
							val.ConnectionExceptions += 1;
						}
						else
						{
							val.QueryExceptions += 1;
						}
						val.ExceptionNumber = ex.Number;
						throw;
					}
					finally
					{
						OnPostExecuteCommand(command, val);
						val.Dispose();
					}
				}
				while (flag);
			}
			catch (Exception exception)
			{
				LogException(exception, command);
				throw;
			}
			finally
			{
				command.Connection = null;
				CloseConnection(sqlConnection);
			}
		}
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public object ExecuteScalar(SqlCommand command)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		object result = null;
		SqlConnection sqlConnection = null;
		int retries = 0;
		bool flag = false;
		ThrowForWrongAuthMode();
		if (command == null)
		{
			throw new ArgumentNullException("command");
		}
		checked
		{
			try
			{
				do
				{
					SqlQueryData val = new SqlQueryData();
					bool flag2 = false;
					try
					{
						SqlQueryData.SaveToThreadContext(val);
						val.Retries = retries;
						SPExecutionTimeCounter val2 = new SPExecutionTimeCounter();
						try
						{
							sqlConnection = OpenConnection();
							flag2 = true;
						}
						finally
						{
							if (val2 != null)
							{
								val.ConnectionDuration = Convert.ToDouble(val2.Value, CultureInfo.InvariantCulture);
								val2.Dispose();
							}
						}
						command.Connection = sqlConnection;
						OnPreExecuteCommandInternal(command);
						using (GetDatabaseConcurrencyMonitorScope())
						{
							result = command.ExecuteScalar();
						}
						flag = false;
					}
					catch (SqlException ex)
					{
						if (ShouldRetryForException(ex) && retries++ < MaximumRetryCount)
						{
							LogException(ex, command, bWillRetry: true);
							CloseConnection(sqlConnection);
							flag = true;
							continue;
						}
						if (!flag2 || IsConnectionException(ex))
						{
							val.ConnectionExceptions += 1;
						}
						else
						{
							val.QueryExceptions += 1;
						}
						val.ExceptionNumber = ex.Number;
						throw;
					}
					finally
					{
						OnPostExecuteCommand(command, val);
						val.Dispose();
					}
				}
				while (flag);
				return result;
			}
			catch (Exception exception)
			{
				LogException(exception, command);
				throw;
			}
			finally
			{
				command.Connection = null;
				CloseConnection(sqlConnection);
			}
		}
	}

	public void TestConnection()
	{
		SqlConnection sqlConnection = OpenNonpooledConnection();
		sqlConnection.Close();
	}

	internal static string QuoteIdentifier(string identifier)
	{
		if (identifier == null)
		{
			return null;
		}
		return "[" + identifier.Replace("]", "]]") + "]";
	}

	internal static string QuoteString(string str)
	{
		return str.Replace("'", "''");
	}

	private string EffectiveConnectionString()
	{
		if (m_EffectiveConnectionString == null)
		{
			m_EffectiveConnectionString = m_ConnectionStringBuilder.ToString();
		}
		return m_EffectiveConnectionString;
	}

	private void ThrowForWrongAuthMode()
	{
		if (((m_IsSqlAzure.HasValue && m_IsSqlAzure.Value) || DataSourceLooksLikeAzure(m_ConnectionStringBuilder.DataSource)) && (m_ConnectionStringBuilder.IntegratedSecurity || string.IsNullOrEmpty(m_ConnectionStringBuilder.UserID) || string.IsNullOrEmpty(m_ConnectionStringBuilder.Password)))
		{
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "SQL Azure SQL does not support intergrated authentication"));
		}
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	protected virtual SqlConnection OpenConnection()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		string connectionString = EffectiveConnectionString();
		SqlConnection sqlConnection = new SqlConnection(connectionString);
		try
		{
			LogConnection(sqlConnection, verbose: true, m_partitionKey);
			Microsoft.Office.Server.Security.SecurityContext securityContext = null;
			try
			{
				ThrowForWrongAuthMode();
				if (m_Identity == SqlSessionIdentity.Process)
				{
					ULS.SendTraceTag(945906530u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "Reverting to process identity");
					securityContext = Microsoft.Office.Server.Security.SecurityContext.RevertToSelf();
				}
				ULS.SendTraceTag(945906531u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "Current user before SqlConnection.Open: {0}", ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx) ? GetCurrentUserForLogging() : null);
				if (DeveloperDashboard.IsEnabled)
				{
					RewriteConnectionString(sqlConnection);
				}
				string dataSource = sqlConnection.DataSource;
				SPExecutionTimeCounter val = new SPExecutionTimeCounter(100u);
				try
				{
					sqlConnection.Open();
				}
				finally
				{
					if (val != null)
					{
						if (val.ValueIsExcessive)
						{
							ULS.SendTraceTag(1671768u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SQL connection time: {0} for {1} ConnectionId: {2}", new object[3]
							{
								val.Value,
								GetConnectionStringForLogging(connectionString),
								sqlConnection.ClientConnectionId
							}));
						}
						else
						{
							ULS.SendTraceTag(1872911u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SQL connection time: {0} for {1} ConnectionId: {2}", new object[3]
							{
								val.Value,
								GetConnectionStringForLogging(connectionString),
								sqlConnection.ClientConnectionId
							}));
						}
						val.Dispose();
					}
				}
				try
				{
					string key = dataSource + "." + sqlConnection.DataSource;
					SqlSessionFailoverData value;
					if (!string.Equals(dataSource, sqlConnection.DataSource, StringComparison.OrdinalIgnoreCase))
					{
						SqlSessionFailoverData orAdd = s_FailoverData.GetOrAdd(key, (string s) => new SqlSessionFailoverData());
						if (!orAdd.HasFailedOver && DateTime.UtcNow.Subtract(orAdd.FirstFailoverTime).Seconds > 30)
						{
							ULSEvent.eventOSrvSqlServerFailoverDetected.Send(dataSource, sqlConnection.DataSource);
							s_FailoverData.AddOrUpdate(key, (string text) => new SqlSessionFailoverData(failedOver: true), delegate(string text, SqlSessionFailoverData oldValue)
							{
								oldValue.HasFailedOver = true;
								return oldValue;
							});
						}
					}
					else if (s_FailoverData.TryGetValue(key, out value))
					{
						ULSEvent.eventOSrvSqlServerFailbackDetected.Send(dataSource, sqlConnection.DataSource);
						s_FailoverData.TryRemove(key, out value);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2148450u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Exception thrown while detecting failover in SqlSession.OpenConnection: {0)}", ex.ToString());
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx))
				{
					ULS.SendTraceTag(945906534u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "Current user after SqlConnection.Open: {0}", GetCurrentUserForLogging());
				}
				bool flag = false;
				HttpContext current = HttpContext.Current;
				if (current != null && current.Items.Contains("OnOpenConnection"))
				{
					current.Items.Add("OnOpenConnection", true);
					current.Items.Remove("OnOpenConnection");
				}
				if (SPSqlIoMonitor.Enabled || ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx) || DeveloperDashboard.IsEnabled)
				{
					try
					{
						sqlConnection.InfoMessage += HandleInfoMessage;
						using SqlCommand sqlCommand = new SqlCommand("SET STATISTICS IO ON");
						sqlCommand.Connection = sqlConnection;
						using (GetDatabaseConcurrencyMonitorScope())
						{
							sqlCommand.ExecuteNonQuery();
						}
					}
					catch
					{
					}
				}
			}
			finally
			{
				securityContext?.Dispose();
			}
		}
		catch (Exception exception)
		{
			try
			{
				LogException(exception, sqlConnection);
			}
			finally
			{
				if (sqlConnection.State != ConnectionState.Closed)
				{
					sqlConnection.Close();
				}
			}
			throw;
		}
		return sqlConnection;
	}

	private void HandleInfoMessage(object sender, SqlInfoMessageEventArgs ea)
	{
		try
		{
			if (!SqlQueryData.GetThreadLock("InHandleMessage"))
			{
				return;
			}
			SqlQueryData fromThreadContext = SqlQueryData.GetFromThreadContext();
			foreach (SqlError error in ea.Errors)
			{
				int result = 0;
				int result2 = 0;
				int result3 = 0;
				int result4 = 0;
				bool flag = false;
				if (error.Number == 3615)
				{
					ULS.SendTraceTag(1717860914u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "SQL IO Statistics: Procedure {0}, {1}", error.Procedure, error.Message);
					MatchCollection matchCollection = s_StatsRegex.Matches(error.Message);
					if (matchCollection.Count == 1 && matchCollection[0].Groups.Count == 9 && int.TryParse(matchCollection[0].Groups[3].Value, out result) && int.TryParse(matchCollection[0].Groups[4].Value, out result3) && int.TryParse(matchCollection[0].Groups[6].Value, out result2) && int.TryParse(matchCollection[0].Groups[7].Value, out result4))
					{
						flag = true;
						string value = matchCollection[0].Groups[1].Value;
						string initialCatalog = m_ConnectionStringBuilder.InitialCatalog;
						SPSqlIoMonitor.IncrementCounter(initialCatalog, value, m_Caller, (long)result, (long)result3, (long)result2, (long)result4);
					}
				}
				else if (error.Number == 50000 && error.Message.StartsWith("SP_SQL_ERROR:"))
				{
					LogException(new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SQL Error: Procedure {0}, {1}", new object[2] { error.Procedure, error.Message })), bWillRetry: false);
				}
				checked
				{
					if (fromThreadContext != null)
					{
						if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx) || DeveloperDashboard.IsEnabled)
						{
							fromThreadContext.IOStatistics.Add(error.Procedure + ":" + error.Message);
						}
						if (flag)
						{
							int num = result + result2;
							fromThreadContext.NumLogicalReads += num;
							fromThreadContext.NumSqlPageReads += unchecked((long)num) + unchecked((long)result3) + result2 + result4;
						}
					}
				}
			}
		}
		catch
		{
		}
		finally
		{
			SqlQueryData.ReleaseThreadLock("InHandleMessage");
		}
	}

	private SqlConnection OpenNonpooledConnection()
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(EffectiveConnectionString());
		sqlConnectionStringBuilder.Pooling = false;
		SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ToString());
		try
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(943206498u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", "Opening non-pooled SQL connection.");
				LogConnection(sqlConnection, verbose: true, m_partitionKey);
			}
			Microsoft.Office.Server.Security.SecurityContext securityContext = null;
			try
			{
				if (m_Identity == SqlSessionIdentity.Process)
				{
					securityContext = Microsoft.Office.Server.Security.SecurityContext.RevertToSelf();
				}
				if (DeveloperDashboard.IsEnabled)
				{
					RewriteConnectionString(sqlConnection);
				}
				string dataSource = sqlConnection.DataSource;
				sqlConnection.Open();
				if (!string.Equals(dataSource, sqlConnection.DataSource, StringComparison.InvariantCultureIgnoreCase))
				{
					ULS.SendTraceTag(1954179956u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SQL Server failover connection detected. SQL Server {0} failing over to SQL server {1}.", new object[2] { dataSource, sqlConnection.DataSource }));
				}
			}
			finally
			{
				securityContext?.Dispose();
			}
		}
		catch (Exception exception)
		{
			try
			{
				LogException(exception, sqlConnection);
			}
			finally
			{
				if (sqlConnection.State != ConnectionState.Closed)
				{
					sqlConnection.Close();
				}
			}
			throw;
		}
		return sqlConnection;
	}

	protected virtual void CloseConnection(SqlConnection sqlConnection)
	{
		sqlConnection?.Close();
	}

	protected virtual void OnExecuteReader(ref CommandBehavior behavior)
	{
		behavior |= CommandBehavior.CloseConnection;
	}

	private void OnPreExecuteCommandInternal(SqlCommand command)
	{
		if (this.OnExecuteCommandEvent != null)
		{
			this.OnExecuteCommandEvent(this, command);
		}
		OnPreExecuteCommand(command);
	}

	protected virtual void OnPreExecuteCommand(SqlCommand command)
	{
		if (command.CommandTimeout != 0 && (m_MinimumCommandTimeout == 0 || command.CommandTimeout < m_MinimumCommandTimeout))
		{
			command.CommandTimeout = m_MinimumCommandTimeout;
		}
		bool flag = false;
		string text = null;
		checked
		{
			if (command.CommandType == CommandType.StoredProcedure)
			{
				m_Caller = command.CommandText;
			}
			else
			{
				int num = command.CommandText.IndexOf("/*<spsqlio caller=\"");
				if (num >= 0)
				{
					int num2 = command.CommandText.IndexOf("\" dbname=\"dbnameplaceholder\">*/", num);
					if (num2 >= 0)
					{
						if (flag)
						{
							text = command.CommandText.Substring(num + "/*<spsqlio caller=\"".Length, num2 - num - "/*<spsqlio caller=\"".Length);
							m_Caller = text;
						}
						else
						{
							m_Caller = command.CommandText.Substring(num + "/*<spsqlio caller=\"".Length, num2 - num - "/*<spsqlio caller=\"".Length);
						}
						command.CommandText = command.CommandText.Remove(num, num2 - num + "\" dbname=\"dbnameplaceholder\">*/".Length);
					}
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx))
			{
				LogCommand(command, verbose: true, m_partitionKey, m_SecurityOnOperationCheck, MaxRecommendedCommandTextLength);
				ULS.SendTraceTag(1954179947u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "SqlCommand StackTrace-Managed: {0}", new StackTrace());
			}
		}
	}

	protected virtual void OnPostExecuteCommand(SqlCommand command, SqlQueryData monitoringData)
	{
		int num = 250;
		if (monitoringData != null)
		{
			if (command.CommandType == CommandType.StoredProcedure)
			{
				monitoringData.Procedure = RemoveSchemaForDBObject(command.CommandText);
			}
			else
			{
				monitoringData.Procedure = "RAW_SQL_QUERY";
				monitoringData.Text = ((command.CommandText.Length > num) ? command.CommandText.Substring(0, num) : command.CommandText);
			}
			bool flag = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx) || DeveloperDashboard.IsEnabled;
			bool flag2 = monitoringData.Duration > SqlQueryData.MonitorableDuration;
			if (command.CommandType == CommandType.Text && command.CommandText.Length > MaxRecommendedCommandTextLength)
			{
				flag2 = true;
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable))
				{
					ULS.SendTraceTag(1717646386u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "A large block of literal text was sent to sql (length {0}).  This can result in blocking in sql and excessive memory use on the front end.  Verify that no binary parameters are being passed as literals, and consider breaking up batches into smaller components.  If this request is for a SharePoint list or list item, you may be able to resolve this by reducing the number of fields. Call stack: {1}", command.CommandText.Length, new StackTrace());
				}
			}
			string text;
			string text2;
			if (command.Connection != null)
			{
				text = command.Connection.Database;
				text2 = command.Connection.DataSource;
			}
			else if (m_ConnectionStringBuilder != null)
			{
				text = m_ConnectionStringBuilder.InitialCatalog;
				text2 = m_ConnectionStringBuilder.DataSource + ";" + m_ConnectionStringBuilder.FailoverPartner;
			}
			else
			{
				text = "unknown";
				text2 = "unknown";
			}
			monitoringData.Database = text;
			monitoringData.Server = text2;
			if (LogQueries)
			{
				ULS.SendTraceTag(7639496u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Query {0}, connection {1} for procedure {2} in database {3} on server {4}", monitoringData.Duration - monitoringData.ConnectionDuration, monitoringData.ConnectionDuration, monitoringData.Procedure, text, text2);
			}
			bool flag3 = false;
			if (flag2 || flag || flag3)
			{
				if (flag2)
				{
					ULS.SendTraceTag(1717646387u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Slow Query Duration: query {0}, connection {1} for procedure {2} in database {3} on server {4}", monitoringData.Duration - monitoringData.ConnectionDuration, monitoringData.ConnectionDuration, monitoringData.Procedure, text, text2);
				}
				string text3 = new StackTrace().ToString();
				if (!flag)
				{
					ULS.SendTraceTag(1717646388u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Slow Query StackTrace-Managed: {0}", text3);
				}
				if (!flag)
				{
					LogCommand(command, verbose: false, m_partitionKey, m_SecurityOnOperationCheck, MaxRecommendedCommandTextLength);
					return;
				}
				string text4 = BuildCommandTextForLogging(command, flag, MaxRecommendedCommandTextLength).ToString();
				monitoringData.Text = text4;
				monitoringData.CallStack = text3;
			}
			else
			{
				ULS.SendTraceTag(4801747u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Query Duration: query {0}, connection {1} for procedure {2} in database {3} on server {4}", monitoringData.Duration - monitoringData.ConnectionDuration, monitoringData.ConnectionDuration, monitoringData.Procedure, text, text2);
			}
		}
		else
		{
			ULS.SendTraceTag(4801748u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Query executed with no monitoring data");
		}
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public void ClearPool()
	{
		SqlConnection sqlConnection = new SqlConnection(EffectiveConnectionString());
		try
		{
			ULS.SendTraceTag(947204452u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Flushing connection pool '{0}'", GetConnectionStringForLogging(EffectiveConnectionString()));
			SqlConnection.ClearPool(sqlConnection);
		}
		catch (Exception exception)
		{
			LogException(exception, sqlConnection);
			throw;
		}
		finally
		{
			sqlConnection.Dispose();
		}
	}

	protected virtual void LogException(Exception exception, SqlConnection sqlConnection)
	{
		LogException(exception, bWillRetry: false);
		LogConnection(sqlConnection, verbose: false, m_partitionKey);
	}

	private void LogException(Exception exception, SqlCommand sqlCommand, bool bWillRetry)
	{
		LogException(exception, bWillRetry);
		LogCommand(sqlCommand, verbose: false, m_partitionKey, m_SecurityOnOperationCheck, MaxRecommendedCommandTextLength);
	}

	protected virtual void LogException(Exception exception, SqlCommand sqlCommand)
	{
		LogException(exception, sqlCommand, bWillRetry: false);
	}

	private static bool IsConnectionException(SqlException se)
	{
		if (se == null)
		{
			return false;
		}
		switch ((SqlExceptionNumber)se.Number)
		{
		case SqlExceptionNumber.ServerNotFound:
		case SqlExceptionNumber.NetworkProtocolFailure:
		case SqlExceptionNumber.ServerNotFound2:
		case SqlExceptionNumber.ServerOrInstanceNotReachable:
		case SqlExceptionNumber.CouldNotOpenConnection:
		case SqlExceptionNumber.NetworkNameNotAvailable:
		case SqlExceptionNumber.NotEnoughPermissions:
		case SqlExceptionNumber.TransportErrorNoProcessForPipe:
		case SqlExceptionNumber.LoginTimeout:
		case SqlExceptionNumber.CouldNotOpenConnection3:
		case SqlExceptionNumber.DatabaseNotFound:
		case SqlExceptionNumber.ServerNotConfigured:
		case SqlExceptionNumber.ConnectionResetByPeer2:
		case SqlExceptionNumber.ConnectionResetByPeer:
		case SqlExceptionNumber.CouldNotOpenConnection2:
		case SqlExceptionNumber.LoginAlreadyExists:
		case SqlExceptionNumber.LoginAlreadyHasUserOnDatabase:
		case SqlExceptionNumber.LoginDoesNotExist:
		case SqlExceptionNumber.ServerAccessDenied:
		case SqlExceptionNumber.LoginFailed:
			return true;
		default:
			return false;
		}
	}

	internal static string GetConnectionStringForLogging(string connectionString)
	{
		if (connectionString == null || connectionString.Length == 0)
		{
			return connectionString;
		}
		if (-1 == CultureInfo.InvariantCulture.CompareInfo.IndexOf(connectionString, "password", CompareOptions.OrdinalIgnoreCase) && -1 == CultureInfo.InvariantCulture.CompareInfo.IndexOf(connectionString, "pwd", CompareOptions.OrdinalIgnoreCase))
		{
			return connectionString;
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
		sqlConnectionStringBuilder.Password = "***";
		return sqlConnectionStringBuilder.ToString();
	}

	private void LogException(Exception exception, bool bWillRetry)
	{
		try
		{
			ULSTraceLevel level = ULSTraceLevel.High;
			if (bWillRetry)
			{
				level = ULSTraceLevel.Medium;
			}
			if (!(exception is SqlException ex))
			{
				ULS.SendTraceTag(1717646389u, ULSCat.msoulscat_WSS_Database, level, "{0}", exception);
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, level))
				{
					ULS.SendTraceTag(1717646390u, ULSCat.msoulscat_WSS_Database, level, "{0}", new StackTrace(3, fNeedFileInfo: true).ToString());
				}
				return;
			}
			switch ((SqlExceptionNumber)ex.Number)
			{
			case SqlExceptionNumber.ServerNotFound:
			case SqlExceptionNumber.ServerNotFound2:
			case SqlExceptionNumber.DatabaseNotFound:
			case SqlExceptionNumber.LoginFailed:
				if (s_LastFatalSqlException == (SqlExceptionNumber)ex.Number && (DateTime.Now - s_LastFatalSqlExceptionTime).TotalMinutes < 1.0)
				{
					return;
				}
				s_LastFatalSqlException = (SqlExceptionNumber)ex.Number;
				s_LastFatalSqlExceptionTime = DateTime.Now;
				break;
			}
			ULS.SendTraceTag(943206505u, ULSCat.msoulscat_WSS_Database, level, "{0}", ex);
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, level))
			{
				ULS.SendTraceTag(943206507u, ULSCat.msoulscat_WSS_Database, level, "{0}", new StackTrace(3, fNeedFileInfo: true).ToString());
			}
			if (!ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, level))
			{
				return;
			}
			foreach (SqlError error in ex.Errors)
			{
				ULS.SendTraceTag(943206506u, ULSCat.msoulscat_WSS_Database, level, "{0}", string.Format(CultureInfo.InvariantCulture, "SqlError: '{0}'\r\n  Source: '{1}' Number: {2} State: {3} Class: {4} Procedure: '{5}' LineNumber: {6} Server: '{7}'", error.Message, error.Source, error.Number, error.State, error.Class, error.Procedure, error.LineNumber, error.Server));
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4248594u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "SqlSession.LogException threw an exception: {0}", ex2.Message);
		}
	}

	private static void LogConnection(SqlConnection connection, bool verbose, SqlPartitionKey key)
	{
		if (connection == null)
		{
			return;
		}
		try
		{
			ULSTraceLevel level = (verbose ? ULSTraceLevel.Verbose : ULSTraceLevel.High);
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, level))
			{
				string text = ((key == null) ? "NULL" : key.ToString());
				ULS.SendTraceTag(1954179957u, ULSCat.msoulscat_WSS_Database, level, "{0}", string.Format(CultureInfo.InvariantCulture, "ConnectionString: '{0}'\r\n  Partition: {3} ConnectionState: {1} ConnectionTimeout: {2} ConnectionClientId:{4}", GetConnectionStringForLogging(connection.ConnectionString), connection.State, connection.ConnectionTimeout, text, connection.ClientConnectionId));
			}
		}
		catch
		{
		}
	}

	private static void LogCommand(SqlCommand sqlCommand, bool verbose, SqlPartitionKey partitionKey, bool securityOnOperationCheck, int maxRecommendedLength)
	{
		if (sqlCommand == null)
		{
			return;
		}
		try
		{
			LogConnection(sqlCommand.Connection, verbose, partitionKey);
			ULSTraceLevel level = (verbose ? ULSTraceLevel.Verbose : ULSTraceLevel.High);
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, level))
			{
				StringBuilder stringBuilder = BuildCommandTextForLogging(sqlCommand, verbose, maxRecommendedLength);
				ULS.SendTraceTag(1954179958u, ULSCat.msoulscat_WSS_Database, level, "{0}", stringBuilder.ToString());
			}
		}
		catch
		{
		}
	}

	private static StringBuilder BuildCommandTextForLogging(SqlCommand sqlCommand, bool verbose, int maxRecommendedLength)
	{
		int num = (verbose ? int.MaxValue : maxRecommendedLength);
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			string text = SanitizeCommandText(sqlCommand.CommandText);
			stringBuilder.AppendFormat("SqlCommand: '{0}'\r\n   CommandType: {1} CommandTimeout: {2}", (text.Length > num) ? text.Substring(0, num) : text, sqlCommand.CommandType, sqlCommand.CommandTimeout);
			foreach (SqlParameter parameter in sqlCommand.Parameters)
			{
				string text2 = null;
				bool flag = true;
				if (!(parameter.Value is DBNull))
				{
					switch (parameter.SqlDbType)
					{
					case SqlDbType.BigInt:
					case SqlDbType.Bit:
					case SqlDbType.Char:
					case SqlDbType.Decimal:
					case SqlDbType.Float:
					case SqlDbType.Int:
					case SqlDbType.Money:
					case SqlDbType.NChar:
					case SqlDbType.NText:
					case SqlDbType.NVarChar:
					case SqlDbType.Real:
					case SqlDbType.UniqueIdentifier:
					case SqlDbType.SmallDateTime:
					case SqlDbType.SmallInt:
					case SqlDbType.SmallMoney:
					case SqlDbType.Timestamp:
					case SqlDbType.TinyInt:
					case SqlDbType.VarChar:
						if (parameter.Value != null)
						{
							text2 = parameter.Value.ToString();
						}
						break;
					case SqlDbType.DateTime:
						if (parameter.Value != null)
						{
							text2 = ((DateTime)parameter.Value).ToString(CultureInfo.InvariantCulture);
						}
						break;
					default:
						flag = false;
						break;
					}
				}
				if (flag)
				{
					if (text2 != null && text2 != null && 64 <= text2.Length)
					{
						text2 = text2.Substring(0, 64) + "...";
					}
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n   Parameter: '{0}' Type: {1} Size: {2} Direction: {3} Value: '{4}'", parameter.ParameterName, parameter.SqlDbType, parameter.Size, parameter.Direction, text2);
				}
				else
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n   Parameter: '{0}' Type: {1} Size: {2} Direction: {3}", parameter.ParameterName, parameter.SqlDbType, parameter.Size, parameter.Direction);
				}
			}
		}
		catch
		{
		}
		return stringBuilder;
	}

	internal static string SanitizeCommandText(string command)
	{
		Match match = s_RegexClause.Match(command);
		if (match == null || !match.Success)
		{
			return command;
		}
		Match match2 = s_RegexText.Match(match.Value);
		if (match2 == null || !match2.Success)
		{
			return command;
		}
		return command.Replace(match2.Value, "<credentials>");
	}

	internal static bool DataSourceLooksLikeAzure(string dataSource)
	{
		if (!string.IsNullOrEmpty(dataSource))
		{
			return s_RegexAzureServer.IsMatch(dataSource);
		}
		return false;
	}

	[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
	private static string GetCurrentUserForLogging()
	{
		using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
		if (windowsIdentity == null)
		{
			return "(null)";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Name: ");
		stringBuilder.Append(windowsIdentity.Name);
		stringBuilder.Append(" SID: ");
		if (null == windowsIdentity.User)
		{
			stringBuilder.Append("(null)");
		}
		else
		{
			stringBuilder.Append(windowsIdentity.User.ToString());
		}
		stringBuilder.Append(" ImpersonationLevel: ");
		stringBuilder.Append(windowsIdentity.ImpersonationLevel.ToString());
		return stringBuilder.ToString();
	}

	protected virtual SqlBulkCopy CreateSqlBulkCopy(SqlConnection sqlConnection, SqlBulkCopyOptions bulkCopyOptions)
	{
		return new SqlBulkCopy(sqlConnection, bulkCopyOptions, null);
	}

	private static void RewriteConnectionString(SqlConnection connection)
	{
		if (connection.State == ConnectionState.Closed)
		{
			SPMonitoredScope current = SPMonitoredScope.Current;
			if (current != null)
			{
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
				sqlConnectionStringBuilder.ApplicationName = string.Format(CultureInfo.InvariantCulture, "SharePoint Diagnostics:{0}#{1}", new object[2]
				{
					ULS.CorrelationGetVisibleID(),
					current.ScopeId
				});
				sqlConnectionStringBuilder.Pooling = false;
				connection.ConnectionString = sqlConnectionStringBuilder.ConnectionString;
			}
		}
	}

	private static string RemoveSchemaForDBObject(string objectName)
	{
		if (string.IsNullOrEmpty(objectName))
		{
			return string.Empty;
		}
		int num = objectName.IndexOf('.');
		if (num < 0)
		{
			return objectName;
		}
		checked
		{
			if (num == objectName.Length - 1)
			{
				return string.Empty;
			}
			return objectName.Substring(num + 1);
		}
	}

	private IDisposable GetDatabaseConcurrencyMonitorScope()
	{
		return new DummyDatabaseConcurrencyMonitor();
	}
}
