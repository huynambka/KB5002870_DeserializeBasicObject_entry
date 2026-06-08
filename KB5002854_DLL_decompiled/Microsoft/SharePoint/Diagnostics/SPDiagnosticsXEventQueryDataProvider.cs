using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class SPDiagnosticsXEventQueryDataProvider : SPDiagnosticsProvider
{
	private static Dictionary<string, Dictionary<Type, SPXEventQueryCollector>> s_DatabaseCollectors = new Dictionary<string, Dictionary<Type, SPXEventQueryCollector>>();

	private static bool s_IsRunning = false;

	[Persisted]
	private SPDiagnosticDataStore m_DataStore = new SPUsageDBScopeStore();

	[Persisted]
	private int m_EventDumpInterval = 5000;

	[Persisted]
	private bool m_EnableAuditDataCollection;

	internal static DateTime LastJobExecuteOUtcTime { get; set; }

	public int EventDumpInterval
	{
		get
		{
			return m_EventDumpInterval;
		}
		set
		{
			m_EventDumpInterval = value;
		}
	}

	public bool EnableAuditDataCollection
	{
		get
		{
			return m_EnableAuditDataCollection;
		}
		set
		{
			m_EnableAuditDataCollection = value;
		}
	}

	public override string TableName => string.Empty;

	public override IList<SPColumnDefinition> Columns => new List<SPColumnDefinition>();

	public SPDiagnosticDataStore DataStore => m_DataStore;

	public SPDiagnosticsXEventQueryDataProvider()
	{
	}

	public SPDiagnosticsXEventQueryDataProvider(SPService service)
		: base(SPResource.GetString(Thread.CurrentThread.CurrentUICulture, "DatabasePerfMetricProviderJobName"), "job-diagnostics-sql-performance-metric-provider", "every 1 minutes", service, SPJobLockType.Job)
	{
	}

	protected override void Ensure()
	{
	}

	public override void Sync()
	{
		SPDiagnosticsMetricsProvider local = SPDiagnosticsMetricsProvider.Local;
		LastJobExecuteOUtcTime = DateTime.UtcNow;
		if (!s_IsRunning && DataStore.IsReady && !local.IsDisabled && local.LastRunTime != DateTime.MinValue)
		{
			ThreadPool.QueueUserWorkItem(delegate
			{
				s_IsRunning = true;
				DoWork();
			});
		}
	}

	private void DoWork()
	{
		ULS.SendTraceTag(296002u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Start Sql Query data XEvent collector");
		lock (s_DatabaseCollectors)
		{
			while (!base.IsDisabled)
			{
				try
				{
					if (!JobHasTransferred())
					{
						using (new SPMonitoredScope("XEvent Processing", 5000u, new SPSqlQueryCounter(1000)))
						{
							InspectDatabaseServers();
						}
					}
					Thread.Sleep(m_EventDumpInterval);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(582802u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "XEvent collector experiences error {0} ", ex.Message);
				}
			}
			s_IsRunning = false;
			foreach (Dictionary<Type, SPXEventQueryCollector> value in s_DatabaseCollectors.Values)
			{
				foreach (KeyValuePair<Type, SPXEventQueryCollector> item in value)
				{
					try
					{
						item.Value.Stop();
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(296003u, ULSCat.msoulscat_WSS_Health, ex2, "Failed to Sql Query data XEvent collector on {0} ", item.Key);
					}
				}
				value.Clear();
			}
			s_DatabaseCollectors.Clear();
		}
	}

	private bool JobHasTransferred()
	{
		if (base.Schedule is SPMinuteSchedule)
		{
			SPMinuteSchedule sPMinuteSchedule = base.Schedule as SPMinuteSchedule;
			return LastJobExecuteOUtcTime.AddMinutes(2 * sPMinuteSchedule.Interval) < DateTime.UtcNow;
		}
		return true;
	}

	private void InspectDatabaseServers()
	{
		foreach (SPDatabaseServiceInstance instance in base.Farm.Services.GetValue<SPDatabaseService>().Instances)
		{
			if (ShouldMonitor(instance))
			{
				try
				{
					EnsureCollectors(instance);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(296004u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Failed to create XEvent collector on {0}. The error is {1}", instance.NormalizedDataSource, ex.Message);
				}
			}
		}
		foreach (KeyValuePair<string, Dictionary<Type, SPXEventQueryCollector>> s_DatabaseCollector in s_DatabaseCollectors)
		{
			foreach (KeyValuePair<Type, SPXEventQueryCollector> item in s_DatabaseCollector.Value)
			{
				try
				{
					item.Value.ProcessData();
					foreach (SPXEventQueryCollector.QueryData query in item.Value.Queries)
					{
						if (item.Key == typeof(SPDevDashboardQueryCollector))
						{
							if (query != null)
							{
								DataStore.Add(query.BuildSPDiagnosticsData());
							}
						}
						else if (item.Key == typeof(SPSQLIOIntensiveXEventQueryCollector) && query != null)
						{
							SqlTraceEvent sqlTraceEvent = query.BuildSPTraceEvent();
							sqlTraceEvent.serverName = s_DatabaseCollector.Key;
							WriteSQLIOIntensiveQueries(sqlTraceEvent);
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(17168010u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Failed to query for data on the XEvent collector on {0}. The error is {1}", item.Key, ex2.Message);
				}
				finally
				{
					if (item.Value != null)
					{
						item.Value.Clear();
					}
				}
			}
		}
	}

	private bool ShouldMonitor(SPDatabaseServiceInstance dbInstance)
	{
		return dbInstance.Databases.Count > 0;
	}

	private SPXEventQueryCollector CreateAndStartCollector<T>(SPDatabaseServiceInstance dbInstance, SPDatabase database) where T : SPXEventQueryCollector
	{
		string text = "";
		if (database == null)
		{
			text = dbInstance.GetMasterSession().ConnectionString;
			ClearLegacySessions(text);
		}
		else
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(database.DatabaseConnectionString);
			if (database.IsSqlAzure)
			{
				sqlConnectionStringBuilder.UserID = dbInstance.SecureDBCredential.Username;
				sqlConnectionStringBuilder.Password = dbInstance.SecureDBCredential.Password;
			}
			text = sqlConnectionStringBuilder.ConnectionString;
		}
		string sessionName = string.Format(CultureInfo.InvariantCulture, "SharePoint_Diagnostics_{0}", new object[1] { base.Farm.Id.ToString("N") });
		SPXEventQueryCollector sPXEventQueryCollector = SPXEventQueryCollector.CreateQueryCollector<T>(sessionName, text);
		try
		{
			sPXEventQueryCollector.Start();
		}
		catch (SqlException ex)
		{
			sPXEventQueryCollector = null;
			ULS.SendTraceTag(296005u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Failed to Sql Query data XEvent collector on {0} with error {1}", dbInstance.NormalizedDataSource, ex.Message);
		}
		return sPXEventQueryCollector;
	}

	private void ClearLegacySessions(string connString)
	{
		SqlSession sqlSession = new SqlSession(connString);
		List<string> list = new List<string>();
		using (SqlCommand command = new SqlCommand("SELECT name FROM sys.server_event_sessions WHERE name LIKE 'SharePoint_Diagnostics%' and startup_state=0"))
		{
			try
			{
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command);
				while (sqlDataReader.Read())
				{
					list.Add(sqlDataReader.GetString(0));
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(582803u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Cannot get legacy event sessions {0}", ex.Message);
			}
		}
		foreach (string item in list)
		{
			string cmdText = string.Format(CultureInfo.InvariantCulture, "DROP EVENT SESSION {0} ON SERVER", new object[1] { item });
			using SqlCommand command2 = new SqlCommand(cmdText);
			try
			{
				sqlSession.ExecuteNonQuery(command2);
			}
			catch (SqlException ex2)
			{
				ULS.SendTraceTag(582804u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Cannot drop legacy event sessions {0} because error {1}", item, ex2.Message);
			}
		}
	}

	private void EnsureCollectors(SPDatabaseServiceInstance databaseServiceInstance)
	{
		if (databaseServiceInstance.Server.IsSqlAzure)
		{
			ULS.SendTraceTag(21594136u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.VerboseEx, "We are not going to process XEvents to {0} because it causes issues with SQL Azure", databaseServiceInstance.NormalizedDataSource);
		}
		else if (!s_DatabaseCollectors.ContainsKey(databaseServiceInstance.NormalizedDataSource))
		{
			Dictionary<Type, SPXEventQueryCollector> dictionary = CreateCollectors(databaseServiceInstance, null);
			if (dictionary.Count > 0)
			{
				s_DatabaseCollectors.Add(databaseServiceInstance.NormalizedDataSource, dictionary);
			}
		}
	}

	private Dictionary<Type, SPXEventQueryCollector> CreateCollectors(SPDatabaseServiceInstance databaseServiceInstance, SPDatabase database)
	{
		Dictionary<Type, SPXEventQueryCollector> dictionary = new Dictionary<Type, SPXEventQueryCollector>();
		if (!SPGlobal.IsSPO)
		{
			SPXEventQueryCollector sPXEventQueryCollector = CreateAndStartCollector<SPDevDashboardQueryCollector>(databaseServiceInstance, database);
			if (sPXEventQueryCollector != null)
			{
				dictionary[sPXEventQueryCollector.GetType()] = sPXEventQueryCollector;
			}
		}
		if (database != null)
		{
			SPSQLIOIntensiveXEventQueryCollector sPSQLIOIntensiveXEventQueryCollector = (SPSQLIOIntensiveXEventQueryCollector)CreateAndStartCollector<SPSQLIOIntensiveXEventQueryCollector>(databaseServiceInstance, database);
			if (m_EnableAuditDataCollection)
			{
				SPFarm local = SPFarm.Local;
				if (local != null && local.AzureDBCredSettings != null)
				{
					SPFarmLevelAzureCredentials azureDBCredSettings = local.AzureDBCredSettings;
					if (azureDBCredSettings.AzureServerAdminCredentialSettingsForConnection != null)
					{
						sPSQLIOIntensiveXEventQueryCollector.AddIgnoredUser(azureDBCredSettings.AzureServerAdminCredentialSettingsForConnection.Username);
					}
					if (azureDBCredSettings.AzureContentDBOwnerCredentialSettings != null)
					{
						sPSQLIOIntensiveXEventQueryCollector.AddIgnoredUser(azureDBCredSettings.AzureContentDBOwnerCredentialSettings.Username);
					}
					if (azureDBCredSettings.AzureContentDBAccessCredentialSettings != null)
					{
						sPSQLIOIntensiveXEventQueryCollector.AddIgnoredUser(azureDBCredSettings.AzureContentDBAccessCredentialSettings.Username);
					}
					sPSQLIOIntensiveXEventQueryCollector.Stop();
					sPSQLIOIntensiveXEventQueryCollector.Start();
				}
			}
			if (sPSQLIOIntensiveXEventQueryCollector != null)
			{
				dictionary[sPSQLIOIntensiveXEventQueryCollector.GetType()] = sPSQLIOIntensiveXEventQueryCollector;
			}
		}
		return dictionary;
	}

	private void WriteSQLIOIntensiveQueries(SqlTraceEvent sqlEvent)
	{
		SPIOIntensiveQueryDiagnosticProvider local = SPIOIntensiveQueryDiagnosticProvider.Local;
		local.WriteDataRowToServer(sqlEvent.startTime, sqlEvent.serverName, sqlEvent.databaseName, sqlEvent.databaseID, sqlEvent.objectName, sqlEvent.startTime, sqlEvent.endTime, sqlEvent.duration, sqlEvent.reads, sqlEvent.writes, sqlEvent.cpu, sqlEvent.textData, (sqlEvent.binaryData == null) ? new byte[0] : sqlEvent.binaryData, sqlEvent.ntUserName, sqlEvent.clientHostName, sqlEvent.clientProcessID, sqlEvent.applicationName, sqlEvent.sqlSecurityLoginName, sqlEvent.spid);
	}
}
