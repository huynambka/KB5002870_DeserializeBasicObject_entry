using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Threading;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics;

internal abstract class SPSqlTraceDiagnosticProvider : SPDiagnosticsProvider, IDisposable
{
	private class SqlTraceHandler
	{
		private SPDatabaseServiceInstance m_Instance;

		private SPSqlTraceDiagnosticProvider m_Provider;

		public SqlTraceHandler(SPDatabaseServiceInstance inst, SPSqlTraceDiagnosticProvider provider)
		{
			m_Instance = inst;
			m_Provider = provider;
		}

		public bool Add(SqlTraceEvent traceEvent)
		{
			if (!Enum.IsDefined(typeof(SqlTraceEvents), traceEvent.Type))
			{
				return true;
			}
			bool flag = false;
			if (m_Provider.m_EventsLock.TryEnterReadLock(10000))
			{
				List<SqlTraceEvent> value;
				try
				{
					if (!m_Provider.m_Events.TryGetValue(m_Instance.NormalizedDataSource, out value))
					{
						List<SqlTraceEvent> list = (m_Provider.m_Events[m_Instance.NormalizedDataSource] = new List<SqlTraceEvent>());
						value = list;
					}
				}
				finally
				{
					m_Provider.m_EventsLock.ExitReadLock();
				}
				if (traceEvent.serverName == null)
				{
					traceEvent.serverName = m_Instance.NormalizedDataSource;
				}
				value.Add(traceEvent);
			}
			return true;
		}
	}

	private static Dictionary<string, int> s_StreamInitialized = new Dictionary<string, int>();

	private Dictionary<string, List<SqlTraceEvent>> m_Events = new Dictionary<string, List<SqlTraceEvent>>();

	private List<SPColumnDefinition> m_Columns;

	private ReaderWriterLockSlim m_EventsLock = new ReaderWriterLockSlim();

	private int? m_UsageDbId;

	private static SqlTraceColumns[] s_DefaultColumns = new SqlTraceColumns[17]
	{
		SqlTraceColumns.DatabaseName,
		SqlTraceColumns.DatabaseID,
		SqlTraceColumns.ObjectName,
		SqlTraceColumns.StartTime,
		SqlTraceColumns.EndTime,
		SqlTraceColumns.Duration,
		SqlTraceColumns.Reads,
		SqlTraceColumns.Writes,
		SqlTraceColumns.CPU,
		SqlTraceColumns.TextData,
		SqlTraceColumns.BinaryData,
		SqlTraceColumns.NTUserName,
		SqlTraceColumns.ClientHostName,
		SqlTraceColumns.ClientProcessID,
		SqlTraceColumns.ApplicationName,
		SqlTraceColumns.SqlSecurityLoginName,
		SqlTraceColumns.SPID
	};

	protected virtual SqlTraceEvents[] Events => new SqlTraceEvents[2]
	{
		SqlTraceEvents.RPCCompleted,
		SqlTraceEvents.SqlBatchCompleted
	};

	protected virtual List<SqlTraceFilter> Filters => DefaultFilters;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				lock (this)
				{
					if (m_Columns == null)
					{
						List<SPColumnDefinition> list = new List<SPColumnDefinition>();
						SqlTraceColumns[] array = s_DefaultColumns;
						foreach (SqlTraceColumns column in array)
						{
							list.Add(GenerateColumnDefinition(column));
						}
						m_Columns = list;
					}
				}
			}
			return m_Columns;
		}
	}

	private int UsageDbId
	{
		get
		{
			if (!m_UsageDbId.HasValue)
			{
				LookupUsageDbId();
			}
			return m_UsageDbId.Value;
		}
	}

	private SqlTraceParameters TraceDefinition
	{
		get
		{
			SqlTraceParameters sqlTraceParameters = new SqlTraceParameters();
			SqlTraceEvents[] events = Events;
			foreach (SqlTraceEvents sqlTraceEvents in events)
			{
				SqlTraceColumns[] array = s_DefaultColumns;
				foreach (SqlTraceColumns sqlTraceColumns in array)
				{
					sqlTraceParameters.AddEventAndColumn(sqlTraceEvents.ToString(), sqlTraceColumns.ToString());
				}
			}
			return sqlTraceParameters;
		}
	}

	private SqlTraceParameters MergedTraceDefinition
	{
		get
		{
			SqlTraceParameters traceDefinition = TraceDefinition;
			traceDefinition.AddFilters(Filters.ToArray());
			return traceDefinition;
		}
	}

	public List<SqlTraceFilter> DefaultFilters => InitDefaultFilters();

	public void Dispose()
	{
		if (m_EventsLock != null)
		{
			m_EventsLock.Dispose();
			m_EventsLock = null;
		}
		GC.SuppressFinalize(this);
	}

	protected SPSqlTraceDiagnosticProvider()
	{
	}

	protected SPSqlTraceDiagnosticProvider(string displayTitle, string name, string schedule, SPService service)
		: base(displayTitle, name, schedule, service, SPJobLockType.Job)
	{
	}

	public override void Sync()
	{
		InitializeBackgroundThreads();
		SPDatabaseService value = base.Farm.Services.GetValue<SPDatabaseService>();
		foreach (SPDatabaseServiceInstance instance in value.Instances)
		{
			if (!instance.Server.IsSqlAzure)
			{
				RecordStoredTracesInUsageDatabase(instance);
			}
		}
	}

	public override void Unprovision()
	{
		OnUnprovisioning();
	}

	public SPColumnDefinition GenerateColumnDefinition(SqlTraceColumns column)
	{
		string name = column.ToString();
		switch (column)
		{
		case SqlTraceColumns.NTUserName:
		case SqlTraceColumns.ClientHostName:
		case SqlTraceColumns.ApplicationName:
		case SqlTraceColumns.SqlSecurityLoginName:
		case SqlTraceColumns.ObjectName:
		case SqlTraceColumns.DatabaseName:
			return new SPColumnDefinition(name, SqlDbType.NVarChar, 128);
		case SqlTraceColumns.StartTime:
		case SqlTraceColumns.EndTime:
			return new SPColumnDefinition(name, SqlDbType.DateTime);
		case SqlTraceColumns.Duration:
		case SqlTraceColumns.Reads:
		case SqlTraceColumns.Writes:
		case SqlTraceColumns.CPU:
			return new SPColumnDefinition(name, SqlDbType.BigInt);
		case SqlTraceColumns.DatabaseID:
		case SqlTraceColumns.ClientProcessID:
		case SqlTraceColumns.SPID:
			return new SPColumnDefinition(name, SqlDbType.Int);
		case SqlTraceColumns.TextData:
			return new SPColumnDefinition(name, SqlDbType.NVarChar, -1);
		case SqlTraceColumns.BinaryData:
			return new SPColumnDefinition(name, SqlDbType.VarBinary, -1);
		default:
			throw new ArgumentOutOfRangeException("column", string.Concat(column, " needs a mapped type in this switch"));
		}
	}

	protected virtual void InitializeInstanceForTracing(string instanceName)
	{
	}

	private void InitializeBackgroundThreads()
	{
		SPDatabaseService value = base.Farm.Services.GetValue<SPDatabaseService>();
		lock (s_StreamInitialized)
		{
			foreach (SPDatabaseServiceInstance instance in value.Instances)
			{
				if (!ShouldMonitor(instance))
				{
					continue;
				}
				string normalizedDataSource = instance.NormalizedDataSource;
				SqlTraceParameters mergedTraceDefinition = MergedTraceDefinition;
				mergedTraceDefinition.DataSource = normalizedDataSource;
				if (mergedTraceDefinition.ConnectionString == null || mergedTraceDefinition.ConnectionString == "")
				{
					SqlTraceHelper.UpdateTraceParametersConnectionString(mergedTraceDefinition);
				}
				if (!ShouldCreateTrace(normalizedDataSource, mergedTraceDefinition))
				{
					continue;
				}
				ULS.SendTraceTag(2431127u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Creating SQL trace on {0}", normalizedDataSource);
				try
				{
					InitializeInstanceForTracing(normalizedDataSource);
					SqlTraceHandler sqlTraceHandler = new SqlTraceHandler(instance, this);
					SqlTraceStreamer sqlTraceStreamer = new SqlTraceStreamer();
					SPUsageApplicationProxy sPUsageApplicationProxy = SPUsageApplicationProxy.Default;
					if (sPUsageApplicationProxy != null)
					{
						SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(sPUsageApplicationProxy.DatabaseConnectionString);
						if (normalizedDataSource.Equals(sqlConnectionStringBuilder.DataSource, StringComparison.OrdinalIgnoreCase))
						{
							mergedTraceDefinition.AddFilter(new SqlTraceFilter(SqlTraceColumns.DatabaseID, "<>", UsageDbId));
						}
					}
					ClearLegacySqlTraces(mergedTraceDefinition);
					mergedTraceDefinition.AddFilter(new SqlTraceFilter(SqlTraceColumns.ObjectID, "<>", 0));
					sqlTraceStreamer.Init(mergedTraceDefinition);
					sqlTraceStreamer.OnEvent(sqlTraceHandler.Add);
					sqlTraceStreamer.Start();
					s_StreamInitialized[normalizedDataSource + ":" + Name] = sqlTraceStreamer.TraceId;
					string text = null;
					foreach (KeyValuePair<string, int> item in s_StreamInitialized)
					{
						if (!(item.Key == normalizedDataSource + ":" + Name))
						{
							string[] array = item.Key.Split(':');
							if (array.Length > 0 && array[0].Equals(normalizedDataSource, StringComparison.OrdinalIgnoreCase) && item.Value == sqlTraceStreamer.TraceId)
							{
								text = item.Key;
								break;
							}
						}
					}
					if (text != null)
					{
						s_StreamInitialized[text] = -1;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2381025u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed to check usage db server {0}", ex.Message);
				}
			}
		}
	}

	private bool ShouldMonitor(SPDatabaseServiceInstance dbInstance)
	{
		bool flag = false;
		foreach (SPDatabase database in dbInstance.Databases)
		{
			if (database.SqlSession.IsSqlAzure)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return dbInstance.Databases.Count > 0;
		}
		return false;
	}

	private bool ShouldCreateTrace(string datasource, SqlTraceParameters parameters)
	{
		string key = datasource + ":" + Name;
		if (!s_StreamInitialized.ContainsKey(key))
		{
			return true;
		}
		if (s_StreamInitialized[key] == -1)
		{
			return true;
		}
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(parameters.ConnectionString);
			sqlConnection.Open();
			using SqlCommand sqlCommand = new SqlCommand(" \r\n                    Select Count(1) from sys.traces where id=@traceId", sqlConnection);
			sqlCommand.Parameters.Add(new SqlParameter("@traceId", SqlDbType.Int)).Value = s_StreamInitialized[key];
			if ((int)sqlCommand.ExecuteScalar() == 0)
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2381027u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Exception querying for existing trace. Exception: {0}", ex.Message);
		}
		return false;
	}

	private void ClearLegacySqlTraces(SqlTraceParameters parameters)
	{
		using SqlConnection sqlConnection = new SqlConnection(parameters.ConnectionString);
		List<int> list = new List<int>();
		sqlConnection.Open();
		DateTime dateTime = Process.GetCurrentProcess().StartTime.ToUniversalTime();
		using (SqlCommand sqlCommand = new SqlCommand(" \r\n                    Select id from sys.traces where id>1 and is_default=0 and DateAdd(Minute,DateDiff(Minute,GETDATE(),GETUTCDATE()),start_time)<@TimerStartTime"))
		{
			sqlCommand.Connection = sqlConnection;
			sqlCommand.Parameters.Add(new SqlParameter("@TimerStartTime", SqlDbType.DateTime)).Value = dateTime;
			try
			{
				using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				while (sqlDataReader.Read())
				{
					int @int = sqlDataReader.GetInt32(0);
					list.Add(@int);
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(2381056u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed to get legacy traces, {0}", ex.Message);
			}
		}
		foreach (int item in list)
		{
			using SqlCommand sqlCommand2 = new SqlCommand(" \r\n                                exec sp_trace_setstatus @traceId,0;\r\n                                exec sp_trace_setstatus @traceId,2;", sqlConnection);
			sqlCommand2.Parameters.Add(new SqlParameter("@traceId", SqlDbType.Int)).Value = item;
			try
			{
				sqlCommand2.ExecuteNonQuery();
			}
			catch (SqlException ex2)
			{
				ULS.SendTraceTag(2381057u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed to get remove trace id:{0} error:{1}", item, ex2.Message);
			}
		}
	}

	private void RecordStoredTracesInUsageDatabase(SPDatabaseServiceInstance inst)
	{
		if (!m_EventsLock.TryEnterWriteLock(10000))
		{
			return;
		}
		List<SqlTraceEvent> value;
		try
		{
			if (m_Events.TryGetValue(inst.NormalizedDataSource, out value))
			{
				m_Events[inst.NormalizedDataSource] = new List<SqlTraceEvent>();
			}
		}
		finally
		{
			m_EventsLock.ExitWriteLock();
		}
		PreProcessEvents(value, inst);
		RecordTraceEvents(value);
	}

	internal virtual void PreProcessEvents(List<SqlTraceEvent> events, SPDatabaseServiceInstance inst)
	{
	}

	private void RecordTraceEvents(List<SqlTraceEvent> events)
	{
		if (events == null)
		{
			return;
		}
		foreach (SqlTraceEvent @event in events)
		{
			if (@event.endTime < new DateTime(2000, 1, 1))
			{
				@event.endTime = @event.startTime;
			}
			WriteDataRowToServer(@event.startTime.ToUniversalTime(), @event.serverName, SafeEventType(@event.databaseName), @event.databaseID, string.IsNullOrEmpty(@event.objectName) ? string.Empty : @event.objectName, @event.startTime.ToUniversalTime(), @event.endTime.ToUniversalTime(), @event.duration, @event.reads, @event.writes, @event.cpu, @event.textData, (@event.binaryData == null) ? new byte[0] : @event.binaryData, SafeEventType(@event.ntUserName), SafeEventType(@event.clientHostName), @event.clientProcessID, SafeEventType(@event.applicationName), SafeEventType(@event.sqlSecurityLoginName), @event.spid);
		}
	}

	private object SafeEventType(object value)
	{
		if (value == null)
		{
			value = string.Empty;
		}
		return value;
	}

	private List<SqlTraceFilter> InitDefaultFilters()
	{
		List<SqlTraceFilter> list = new List<SqlTraceFilter>();
		list.Add(new SqlTraceFilter(SqlTraceColumns.ApplicationName, "not like", "SQL Profiler"));
		list.Add(new SqlTraceFilter(SqlTraceColumns.ApplicationName, "not like", "SQLAgent%"));
		list.Add(new SqlTraceFilter(SqlTraceColumns.ApplicationName, "not like", "SQLTrace"));
		list.Add(new SqlTraceFilter(SqlTraceColumns.Mode, ">=", 4));
		list.Add(new SqlTraceFilter(SqlTraceColumns.Mode, "<=", 8));
		list.Add(new SqlTraceFilter(SqlTraceColumns.ClientProcessID, "<>", 0));
		return list;
	}

	private void LookupUsageDbId()
	{
		using SqlCommand command = new SqlCommand("select db_id()");
		using SqlDataReader sqlDataReader = ExecuteReader(command);
		if (sqlDataReader.Read())
		{
			m_UsageDbId = sqlDataReader.GetInt16(0);
		}
	}
}
