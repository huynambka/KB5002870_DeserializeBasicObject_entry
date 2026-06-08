using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities.Sql;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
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

	private Guid m_id;

	private bool m_LogIOStatistics;

	private bool m_BindRequestGuid = true;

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

	internal bool LogIOStatistics
	{
		get
		{
			return m_LogIOStatistics;
		}
		set
		{
			m_LogIOStatistics = value;
		}
	}

	internal bool BindRequestGuid
	{
		get
		{
			return m_BindRequestGuid;
		}
		set
		{
			m_BindRequestGuid = value;
		}
	}

	internal bool SecurityOnOperationCheck
	{
		get
		{
			return m_SecurityOnOperationCheck;
		}
		set
		{
			m_SecurityOnOperationCheck = value;
		}
	}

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

	public Guid Id => m_id;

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

	public SqlSession(SPDatabase database, SqlSessionIdentity identity, bool bindReqGuid, bool? isSqlAzure, SqlPartitionKey partitionKey)
		: this(database.ConnectionString, identity, database.ServiceInstance.DatabaseService.CommandTimeout, bindReqGuid, isSqlAzure, partitionKey)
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
		m_id = Guid.NewGuid();
		m_EffectiveConnectionString = null;
		m_BindRequestGuid = bindReqGuid;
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
		m_id = session.m_id;
		m_BindRequestGuid = session.m_BindRequestGuid;
		m_LogIOStatistics = session.m_LogIOStatistics;
		m_SecurityOnOperationCheck = session.m_SecurityOnOperationCheck;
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

	private void BindRequestGuidParameter(ref SqlCommand command)
	{
		StringBuilder stringBuilder = new StringBuilder(command.CommandText.Trim());
		stringBuilder.Replace("dbo.", "");
		bool found;
		List<StoredProcedureParameterInfo> parameters = SPStoredProcedures.GetParameters(stringBuilder.ToString(), out found);
		if (!found)
		{
			return;
		}
		SPMonitoredScope current = SPMonitoredScope.Current;
		for (int i = 0; i < parameters.Count; i++)
		{
			StoredProcedureParameterInfo storedProcedureParameterInfo = parameters[i];
			if (storedProcedureParameterInfo.Name == SPConstants.RequestGuid)
			{
				SqlParameter sqlParameter = ((!command.Parameters.Contains(SPConstants.RequestGuid)) ? command.Parameters.Add(SPConstants.RequestGuid, SqlDbType.UniqueIdentifier) : command.Parameters[SPConstants.RequestGuid]);
				sqlParameter.Value = current?.Id ?? ULS.CorrelationGetVisibleID();
				sqlParameter.Direction = ParameterDirection.Input;
				break;
			}
		}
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
		string text = "InIsSqlEdition" + sqlEdition;
		if (SPThreadContext.Get(text) != null)
		{
			return false;
		}
		SPThreadContext.Set(text, true);
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(EffectiveConnectionString());
			try
			{
				using (SecurityContext.RevertToSelf())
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
			SPThreadContext.Set(text, null);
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
		if (BindRequestGuid && command.CommandType == CommandType.StoredProcedure)
		{
			BindRequestGuidParameter(ref command);
		}
		try
		{
			do
			{
				SqlQueryData sqlQueryData = new SqlQueryData();
				bool flag2 = false;
				try
				{
					SqlQueryData.SaveToThreadContext(sqlQueryData);
					sqlQueryData.Retries = retries;
					SPExecutionTimeCounter sPExecutionTimeCounter = new SPExecutionTimeCounter();
					try
					{
						sqlConnection = OpenConnection();
						flag2 = true;
						sqlQueryData.ClientConnectionId = sqlConnection.ClientConnectionId;
					}
					finally
					{
						if (sPExecutionTimeCounter != null)
						{
							sqlQueryData.ConnectionDuration = Convert.ToDouble(sPExecutionTimeCounter.Value, CultureInfo.InvariantCulture);
							sPExecutionTimeCounter.Dispose();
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
						command.ExecuteNonQuery();
					}
					flag = false;
					SPSqlExceptionsMonitor.ReportSuccess(sqlConnection.DataSource, sqlConnection.Database);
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
						sqlQueryData.ConnectionExceptions++;
					}
					else
					{
						sqlQueryData.QueryExceptions++;
					}
					sqlQueryData.ExceptionNumber = ex.Number;
					throw;
				}
				finally
				{
					OnPostExecuteCommand(command, sqlQueryData);
					sqlQueryData.Dispose();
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
		return -1;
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
			using (new SqlQueryData())
			{
				using (GetDatabaseConcurrencyMonitorScope())
				{
					sqlBulkCopy.WriteToServer(table);
				}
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
			using (new SqlQueryData())
			{
				using (GetDatabaseConcurrencyMonitorScope())
				{
					sqlBulkCopy.WriteToServer(rows);
				}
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
			using (new SqlQueryData())
			{
				using (GetDatabaseConcurrencyMonitorScope())
				{
					sqlBulkCopy.WriteToServer(reader);
				}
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
		SqlQueryData sqlQueryData = null;
		bool flag = true;
		flag = false;
		try
		{
			if (!flag)
			{
				SPMonitoredScope current = SPMonitoredScope.Current;
				if (sqlQueryData == null)
				{
					flag = true;
					sqlQueryData = new SqlQueryData();
				}
			}
			else
			{
				sqlQueryData = new SqlQueryData();
			}
			return ExecuteReader(command, CommandBehavior.Default, sqlQueryData, retryForDeadLock);
		}
		finally
		{
			if (flag)
			{
				sqlQueryData?.Dispose();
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
		SqlQueryData sqlQueryData = null;
		bool flag = true;
		flag = false;
		try
		{
			if (!flag)
			{
				SPMonitoredScope current = SPMonitoredScope.Current;
				if (sqlQueryData == null)
				{
					flag = true;
					sqlQueryData = new SqlQueryData();
				}
			}
			else
			{
				sqlQueryData = new SqlQueryData();
			}
			return ExecuteReader(command, behavior, sqlQueryData, retryForDeadLock: false);
		}
		finally
		{
			if (flag)
			{
				sqlQueryData?.Dispose();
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
		if (BindRequestGuid && command.CommandType == CommandType.StoredProcedure)
		{
			BindRequestGuidParameter(ref command);
		}
		OnExecuteReader(ref behavior);
		SqlQueryData.SaveToThreadContext(monitoringData);
		try
		{
			do
			{
				bool flag2 = false;
				try
				{
					ThrowForWrongAuthMode();
					monitoringData.Retries = retries;
					SPExecutionTimeCounter sPExecutionTimeCounter = new SPExecutionTimeCounter();
					try
					{
						sqlConnection = OpenConnection();
						flag2 = true;
						monitoringData.ClientConnectionId = sqlConnection.ClientConnectionId;
					}
					finally
					{
						if (sPExecutionTimeCounter != null)
						{
							monitoringData.ConnectionDuration = Convert.ToDouble(sPExecutionTimeCounter.Value, CultureInfo.InvariantCulture);
							sPExecutionTimeCounter.Dispose();
						}
					}
					command.Connection = sqlConnection;
					OnPreExecuteCommandInternal(command);
					using (GetDatabaseConcurrencyMonitorScope())
					{
						result = command.ExecuteReader(behavior);
					}
					flag = false;
					SPSqlExceptionsMonitor.ReportSuccess(sqlConnection.DataSource, sqlConnection.Database);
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
						monitoringData.ConnectionExceptions++;
					}
					else
					{
						monitoringData.QueryExceptions++;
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
		using SqlQueryData sqlQueryData = new SqlQueryData();
		SqlQueryData.SaveToThreadContext(sqlQueryData);
		SqlDataAdapter sqlDataAdapter = null;
		SqlConnection sqlConnection = null;
		bool flag2 = false;
		try
		{
			do
			{
				try
				{
					sqlQueryData.Retries = retries;
					SPExecutionTimeCounter sPExecutionTimeCounter = new SPExecutionTimeCounter();
					try
					{
						sqlConnection = OpenConnection();
						flag2 = true;
					}
					finally
					{
						if (sPExecutionTimeCounter != null)
						{
							sqlQueryData.ConnectionDuration = Convert.ToDouble(sPExecutionTimeCounter.Value, CultureInfo.InvariantCulture);
							sPExecutionTimeCounter.Dispose();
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
					SPSqlExceptionsMonitor.ReportSuccess(sqlConnection.DataSource, sqlConnection.Database);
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
						sqlQueryData.ConnectionExceptions++;
					}
					else
					{
						sqlQueryData.QueryExceptions++;
					}
					sqlQueryData.ExceptionNumber = ex.Number;
					throw;
				}
				finally
				{
					OnPostExecuteCommand(selectCommand, sqlQueryData);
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
		for (int tableIndex = tables.Length; tableIndex < 2000; tableIndex++)
		{
			yield return string.Format(CultureInfo.InvariantCulture, "Table{0}", new object[1] { tableIndex });
		}
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "DataSets with more that {0} tables are not supported.", new object[1] { 2000 }));
	}

	private void ProcessRetryableSqlCommand(SqlCommand command, bool retryForDeadlock, Action<SqlCommand> commandAction)
	{
		int retries = 0;
		bool flag = false;
		SqlConnection sqlConnection = null;
		if (IsSqlAzure)
		{
			StripSqlAzureNonCompliantTextFromCommand(command);
		}
		if (BindRequestGuid && command.CommandType == CommandType.StoredProcedure)
		{
			BindRequestGuidParameter(ref command);
		}
		try
		{
			do
			{
				SqlQueryData sqlQueryData = new SqlQueryData();
				bool flag2 = false;
				try
				{
					SqlQueryData.SaveToThreadContext(sqlQueryData);
					sqlQueryData.Retries = retries;
					SPExecutionTimeCounter sPExecutionTimeCounter = new SPExecutionTimeCounter();
					try
					{
						sqlConnection = OpenConnection();
						flag2 = true;
					}
					finally
					{
						if (sPExecutionTimeCounter != null)
						{
							sqlQueryData.ConnectionDuration = Convert.ToDouble(sPExecutionTimeCounter.Value, CultureInfo.InvariantCulture);
							sPExecutionTimeCounter.Dispose();
						}
					}
					command.Connection = sqlConnection;
					OnPreExecuteCommandInternal(command);
					using (GetDatabaseConcurrencyMonitorScope())
					{
						commandAction(command);
					}
					flag = false;
					SPSqlExceptionsMonitor.ReportSuccess(sqlConnection.DataSource, sqlConnection.Database);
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
						sqlQueryData.ConnectionExceptions++;
					}
					else
					{
						sqlQueryData.QueryExceptions++;
					}
					sqlQueryData.ExceptionNumber = ex.Number;
					throw;
				}
				finally
				{
					OnPostExecuteCommand(command, sqlQueryData);
					sqlQueryData.Dispose();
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

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public object ExecuteScalar(SqlCommand command)
	{
		object result = null;
		SqlConnection sqlConnection = null;
		int retries = 0;
		bool flag = false;
		ThrowForWrongAuthMode();
		if (command == null)
		{
			throw new ArgumentNullException("command");
		}
		if (BindRequestGuid && command.CommandType == CommandType.StoredProcedure)
		{
			BindRequestGuidParameter(ref command);
		}
		try
		{
			do
			{
				SqlQueryData sqlQueryData = new SqlQueryData();
				bool flag2 = false;
				try
				{
					SqlQueryData.SaveToThreadContext(sqlQueryData);
					sqlQueryData.Retries = retries;
					SPExecutionTimeCounter sPExecutionTimeCounter = new SPExecutionTimeCounter();
					try
					{
						sqlConnection = OpenConnection();
						flag2 = true;
					}
					finally
					{
						if (sPExecutionTimeCounter != null)
						{
							sqlQueryData.ConnectionDuration = Convert.ToDouble(sPExecutionTimeCounter.Value, CultureInfo.InvariantCulture);
							sPExecutionTimeCounter.Dispose();
						}
					}
					command.Connection = sqlConnection;
					OnPreExecuteCommandInternal(command);
					using (GetDatabaseConcurrencyMonitorScope())
					{
						result = command.ExecuteScalar();
					}
					flag = false;
					SPSqlExceptionsMonitor.ReportSuccess(sqlConnection.DataSource, sqlConnection.Database);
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
						sqlQueryData.ConnectionExceptions++;
					}
					else
					{
						sqlQueryData.QueryExceptions++;
					}
					sqlQueryData.ExceptionNumber = ex.Number;
					throw;
				}
				finally
				{
					OnPostExecuteCommand(command, sqlQueryData);
					sqlQueryData.Dispose();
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
		string connectionString = EffectiveConnectionString();
		SqlConnection sqlConnection = new SqlConnection(connectionString);
		try
		{
			LogConnection(sqlConnection, verbose: true, m_partitionKey);
			SecurityContext securityContext = null;
			try
			{
				ThrowForWrongAuthMode();
				if (m_Identity == SqlSessionIdentity.Process)
				{
					ULS.SendTraceTag(945906530u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "Reverting to process identity");
					securityContext = SecurityContext.RevertToSelf();
				}
				ULS.SendTraceTag(945906531u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "Current user before SqlConnection.Open: {0}", ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx) ? GetCurrentUserForLogging() : null);
				if (DeveloperDashboard.IsEnabled)
				{
					RewriteConnectionString(sqlConnection);
				}
				string dataSource = sqlConnection.DataSource;
				SPExecutionTimeCounter sPExecutionTimeCounter = new SPExecutionTimeCounter(100u);
				try
				{
					sqlConnection.Open();
				}
				finally
				{
					if (sPExecutionTimeCounter != null)
					{
						if (sPExecutionTimeCounter.ValueIsExcessive)
						{
							ULS.SendTraceTag(1671768u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SQL connection time: {0} for {1} ConnectionId: {2}", new object[3]
							{
								sPExecutionTimeCounter.Value,
								GetConnectionStringForLogging(connectionString),
								sqlConnection.ClientConnectionId
							}));
						}
						else
						{
							ULS.SendTraceTag(1872911u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SQL connection time: {0} for {1} ConnectionId: {2}", new object[3]
							{
								sPExecutionTimeCounter.Value,
								GetConnectionStringForLogging(connectionString),
								sqlConnection.ClientConnectionId
							}));
						}
						sPExecutionTimeCounter.Dispose();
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
							ULSEvent.eventWSSSqlServerFailoverDetected.Send(dataSource, sqlConnection.DataSource);
							s_FailoverData.AddOrUpdate(key, (string text2) => new SqlSessionFailoverData(failedOver: true), delegate(string text2, SqlSessionFailoverData oldValue)
							{
								oldValue.HasFailedOver = true;
								return oldValue;
							});
						}
					}
					else if (s_FailoverData.TryGetValue(key, out value))
					{
						ULSEvent.eventWSSSqlServerFailbackDetected.Send(dataSource, sqlConnection.DataSource);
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
				if (SPThreadContext.Get("OnOpenConnection") == null)
				{
					SPThreadContext.Set("OnOpenConnection", true);
					flag = SPSqlIoMonitor.Enabled || (m_LogIOStatistics && ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx)) || DeveloperDashboard.IsEnabled;
					SPThreadContext.Set("OnOpenConnection", null);
				}
				if (flag)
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
				if (RoutingDestination == null && IsSqlAzure)
				{
					try
					{
						object value2 = sqlConnection.GetType().GetProperty("InnerConnection", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(sqlConnection);
						string text = (string)value2.GetType().GetProperty("RoutingDestination", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(value2);
						if (text == null)
						{
							ULS.SendTraceTag(20979846u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Redirection is not enabled on {0}", GetConnectionStringForLogging(connectionString));
							RoutingDestination = string.Empty;
						}
						else
						{
							RoutingDestination = text;
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(20979847u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "We failed to get the routing destination from sql connection object {0}", ex2);
						RoutingDestination = string.Empty;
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
						SPSqlIoMonitor.IncrementCounter(initialCatalog, value, m_Caller, result, result3, result2, result4);
					}
				}
				else if (error.Number == 50000 && error.Message.StartsWith("SP_SQL_ERROR:"))
				{
					LogException(new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SQL Error: Procedure {0}, {1}", new object[2] { error.Procedure, error.Message })), bWillRetry: false);
				}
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
						fromThreadContext.NumSqlPageReads += (long)num + (long)result3 + result2 + result4;
						SPAggregateResourceTally.ChargeCurrent(SPResourceKind.SqlReads, num);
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
			SecurityContext securityContext = null;
			try
			{
				if (m_Identity == SqlSessionIdentity.Process)
				{
					securityContext = SecurityContext.RevertToSelf();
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
		SPSqlLatencyMonitor.RegisterSqlServer(ConnectionString);
		SPAggregateResourceTally.CheckCurrent(SPResourceKind.SqlReads, 0);
		SPAggregateResourceTally.CheckCurrent(SPResourceKind.SqlDuration, 0);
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
				}
				else
				{
					string text4 = BuildCommandTextForLogging(command, flag, MaxRecommendedCommandTextLength).ToString();
					monitoringData.Text = text4;
					monitoringData.CallStack = text3;
				}
			}
			else
			{
				ULS.SendTraceTag(4801747u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Query Duration: query {0}, connection {1} for procedure {2} in database {3} on server {4}", monitoringData.Duration - monitoringData.ConnectionDuration, monitoringData.ConnectionDuration, monitoringData.Procedure, text, text2);
			}
			SPAggregateResourceTally.ChargeCurrent(SPResourceKind.SqlDuration, (int)monitoringData.Duration);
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
			if (exception is SqlException ex)
			{
				SPSqlExceptionsMonitor.ReportException(EffectiveConnectionString(), (ex.Number == 0) ? int.MaxValue : ex.Number, bWillRetry);
			}
			ULSTraceLevel level = ULSTraceLevel.High;
			if (bWillRetry)
			{
				level = ULSTraceLevel.Medium;
			}
			if (!(exception is SqlException ex2))
			{
				ULS.SendTraceTag(1717646389u, ULSCat.msoulscat_WSS_Database, level, "{0}", exception);
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, level))
				{
					ULS.SendTraceTag(1717646390u, ULSCat.msoulscat_WSS_Database, level, "{0}", new StackTrace(3, fNeedFileInfo: true).ToString());
				}
				return;
			}
			switch ((SqlExceptionNumber)ex2.Number)
			{
			case SqlExceptionNumber.ServerNotFound:
			case SqlExceptionNumber.ServerNotFound2:
			case SqlExceptionNumber.DatabaseNotFound:
			case SqlExceptionNumber.LoginFailed:
				if (s_LastFatalSqlException == (SqlExceptionNumber)ex2.Number && (DateTime.Now - s_LastFatalSqlExceptionTime).TotalMinutes < 1.0)
				{
					return;
				}
				s_LastFatalSqlException = (SqlExceptionNumber)ex2.Number;
				s_LastFatalSqlExceptionTime = DateTime.Now;
				break;
			}
			ULS.SendTraceTag(943206505u, ULSCat.msoulscat_WSS_Database, level, "{0}", ex2);
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, level))
			{
				ULS.SendTraceTag(943206507u, ULSCat.msoulscat_WSS_Database, level, "{0}", new StackTrace(3, fNeedFileInfo: true).ToString());
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, level))
			{
				foreach (SqlError error in ex2.Errors)
				{
					ULS.SendTraceTag(943206506u, ULSCat.msoulscat_WSS_Database, level, "{0}", string.Format(CultureInfo.InvariantCulture, "SqlError: '{0}'\r\n  Source: '{1}' Number: {2} State: {3} Class: {4} Procedure: '{5}' LineNumber: {6} Server: '{7}'", error.Message, error.Source, error.Number, error.State, error.Class, error.Procedure, error.LineNumber, error.Server));
				}
			}
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(GetConnectionStringForLogging(EffectiveConnectionString()));
			switch ((SqlExceptionNumber)ex2.Number)
			{
			case SqlExceptionNumber.ServerAccessDenied:
				ULSEvent.eventWSSUncleanDatabase.Send(sqlConnectionStringBuilder.InitialCatalog, sqlConnectionStringBuilder.DataSource);
				break;
			case SqlExceptionNumber.NetworkProtocolFailure:
				ULSEvent.eventWSSNetworkProtocolFailure.Send(ex2.Message);
				break;
			case SqlExceptionNumber.ServerNotFound:
			case SqlExceptionNumber.ServerNotFound2:
				ULSEvent.eventWSSServerNotFound.Send((sqlConnectionStringBuilder.DataSource == null) ? "" : sqlConnectionStringBuilder.DataSource, ex2.Message);
				break;
			case SqlExceptionNumber.DatabaseFull:
				ULSEvent.eventWSSDatabaseFull.Send(sqlConnectionStringBuilder.DataSource, sqlConnectionStringBuilder.InitialCatalog, ex2.Message);
				break;
			case SqlExceptionNumber.DatabaseReadOnly:
				ULSEvent.eventWSSDatabaseReadOnly.Send(sqlConnectionStringBuilder.DataSource, ex2.Message);
				break;
			case SqlExceptionNumber.DatabaseNotFound:
				ULSEvent.eventWSSDatabaseNotFound.Send((sqlConnectionStringBuilder.InitialCatalog == null) ? "" : sqlConnectionStringBuilder.InitialCatalog, sqlConnectionStringBuilder.DataSource, ex2.Message);
				break;
			case SqlExceptionNumber.LoginFailedOnDatabase:
			case SqlExceptionNumber.LoginFailed:
				if ((m_IsSqlAzure.HasValue && m_IsSqlAzure.Value) || DataSourceLooksLikeAzure(sqlConnectionStringBuilder.DataSource))
				{
					string text = "";
					if (!string.IsNullOrEmpty(sqlConnectionStringBuilder.Password))
					{
						byte[] bytes = new UTF8Encoding().GetBytes(sqlConnectionStringBuilder.Password);
						using SHA256 sHA = SHA256.Create();
						byte[] inArray = sHA.ComputeHash(bytes);
						text = Convert.ToBase64String(inArray);
						text = text.Substring(0, 10);
					}
					ULSEvent.eventWSSAzureLoginFailed.Send((sqlConnectionStringBuilder.InitialCatalog == null) ? "" : sqlConnectionStringBuilder.InitialCatalog, sqlConnectionStringBuilder.DataSource, ex2.Message + " UserName:" + sqlConnectionStringBuilder.UserID + " Password SHA256 Hash: " + text);
				}
				else
				{
					ULSEvent.eventWSSLoginFailed.Send((sqlConnectionStringBuilder.InitialCatalog == null) ? "" : sqlConnectionStringBuilder.InitialCatalog, sqlConnectionStringBuilder.DataSource, ex2.Message);
				}
				break;
			case SqlExceptionNumber.NotEnoughPermissions:
				ULSEvent.eventWSSNotEnoughPermission.Send(string.IsNullOrEmpty(sqlConnectionStringBuilder.UserID) ? GetCurrentUserForLogging() : sqlConnectionStringBuilder.UserID, sqlConnectionStringBuilder.InitialCatalog, sqlConnectionStringBuilder.DataSource, ex2.Message);
				break;
			default:
				ULSEvent.eventULS5586.Send(ex2.Number, ex2.Message);
				break;
			case SqlExceptionNumber.TransactionMisMatch:
			case SqlExceptionNumber.DuplicateUniqueIndex:
			case SqlExceptionNumber.PrimaryKeyViolation:
				break;
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(4248594u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "SqlSession.LogException threw an exception: {0}", ex3.Message);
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
				ULS.SendTraceTag(1091802u, ULSCat.msoulscat_WSS_Database, level, "SecurityOnOperationCheck = {0}", securityOnOperationCheck.ToString());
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
		if (num == objectName.Length - 1)
		{
			return string.Empty;
		}
		return objectName.Substring(num + 1);
	}

	private void CheckForPossibleUnsafeUpdates()
	{
		try
		{
			if (HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				HttpRequest request = HttpContext.Current.Request;
				if (request.RequestType.Equals("GET", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(1445958u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "Possible unsafe update of Content DB: {0}", new StackTrace());
				}
			}
		}
		catch
		{
		}
	}

	private IDisposable GetDatabaseConcurrencyMonitorScope()
	{
		return new DummyDatabaseConcurrencyMonitor();
	}
}
