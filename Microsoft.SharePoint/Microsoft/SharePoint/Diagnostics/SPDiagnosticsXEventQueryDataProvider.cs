using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x0200199A RID: 6554
	internal sealed class SPDiagnosticsXEventQueryDataProvider : SPDiagnosticsProvider
	{
		// Token: 0x1700524E RID: 21070
		// (get) Token: 0x06010945 RID: 67909 RVA: 0x0065D201 File Offset: 0x0065B401
		// (set) Token: 0x06010946 RID: 67910 RVA: 0x0065D208 File Offset: 0x0065B408
		internal static DateTime LastJobExecuteOUtcTime { get; set; }

		// Token: 0x1700524F RID: 21071
		// (get) Token: 0x06010947 RID: 67911 RVA: 0x0065D210 File Offset: 0x0065B410
		// (set) Token: 0x06010948 RID: 67912 RVA: 0x0065D218 File Offset: 0x0065B418
		public int EventDumpInterval
		{
			get
			{
				return this.m_EventDumpInterval;
			}
			set
			{
				this.m_EventDumpInterval = value;
			}
		}

		// Token: 0x17005250 RID: 21072
		// (get) Token: 0x06010949 RID: 67913 RVA: 0x0065D221 File Offset: 0x0065B421
		// (set) Token: 0x0601094A RID: 67914 RVA: 0x0065D229 File Offset: 0x0065B429
		public bool EnableAuditDataCollection
		{
			get
			{
				return this.m_EnableAuditDataCollection;
			}
			set
			{
				this.m_EnableAuditDataCollection = value;
			}
		}

		// Token: 0x17005251 RID: 21073
		// (get) Token: 0x0601094B RID: 67915 RVA: 0x0065D232 File Offset: 0x0065B432
		public override string TableName
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17005252 RID: 21074
		// (get) Token: 0x0601094C RID: 67916 RVA: 0x0065D239 File Offset: 0x0065B439
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return new List<SPColumnDefinition>();
			}
		}

		// Token: 0x17005253 RID: 21075
		// (get) Token: 0x0601094D RID: 67917 RVA: 0x0065D240 File Offset: 0x0065B440
		public SPDiagnosticDataStore DataStore
		{
			get
			{
				return this.m_DataStore;
			}
		}

		// Token: 0x0601094E RID: 67918 RVA: 0x0065D248 File Offset: 0x0065B448
		public SPDiagnosticsXEventQueryDataProvider()
		{
		}

		// Token: 0x0601094F RID: 67919 RVA: 0x0065D268 File Offset: 0x0065B468
		public SPDiagnosticsXEventQueryDataProvider(SPService service)
			: base(SPResource.GetString(Thread.CurrentThread.CurrentUICulture, "DatabasePerfMetricProviderJobName", new object[0]), "job-diagnostics-sql-performance-metric-provider", "every 1 minutes", service, SPJobLockType.Job)
		{
		}

		// Token: 0x06010950 RID: 67920 RVA: 0x0065D2B7 File Offset: 0x0065B4B7
		protected override void Ensure()
		{
		}

		// Token: 0x06010951 RID: 67921 RVA: 0x0065D2C8 File Offset: 0x0065B4C8
		public override void Sync()
		{
			SPDiagnosticsMetricsProvider local = SPDiagnosticsMetricsProvider.Local;
			SPDiagnosticsXEventQueryDataProvider.LastJobExecuteOUtcTime = DateTime.UtcNow;
			if (!SPDiagnosticsXEventQueryDataProvider.s_IsRunning && this.DataStore.IsReady && !local.IsDisabled && local.LastRunTime != DateTime.MinValue)
			{
				ThreadPool.QueueUserWorkItem(delegate(object param0)
				{
					SPDiagnosticsXEventQueryDataProvider.s_IsRunning = true;
					this.DoWork();
				});
			}
		}

		// Token: 0x06010952 RID: 67922 RVA: 0x0065D32C File Offset: 0x0065B52C
		private void DoWork()
		{
			ULS.SendTraceTag(296002U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Start Sql Query data XEvent collector");
			lock (SPDiagnosticsXEventQueryDataProvider.s_DatabaseCollectors)
			{
				while (!base.IsDisabled)
				{
					try
					{
						if (!this.JobHasTransferred())
						{
							using (new SPMonitoredScope("XEvent Processing", 5000U, new ISPScopedPerformanceMonitor[]
							{
								new SPSqlQueryCounter(1000)
							}))
							{
								this.InspectDatabaseServers();
							}
						}
						Thread.Sleep(this.m_EventDumpInterval);
						continue;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(582802U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "XEvent collector experiences error {0} ", new object[] { ex.Message });
						continue;
					}
					break;
				}
				SPDiagnosticsXEventQueryDataProvider.s_IsRunning = false;
				foreach (Dictionary<Type, SPXEventQueryCollector> dictionary2 in SPDiagnosticsXEventQueryDataProvider.s_DatabaseCollectors.Values)
				{
					foreach (KeyValuePair<Type, SPXEventQueryCollector> keyValuePair in dictionary2)
					{
						try
						{
							keyValuePair.Value.Stop();
						}
						catch (Exception ex2)
						{
							ULS.SendExceptionTag(296003U, ULSCat.msoulscat_WSS_Health, ex2, "Failed to Sql Query data XEvent collector on {0} ", new object[] { keyValuePair.Key });
						}
					}
					dictionary2.Clear();
				}
				SPDiagnosticsXEventQueryDataProvider.s_DatabaseCollectors.Clear();
			}
		}

		// Token: 0x06010953 RID: 67923 RVA: 0x0065D53C File Offset: 0x0065B73C
		private bool JobHasTransferred()
		{
			if (base.Schedule is SPMinuteSchedule)
			{
				SPMinuteSchedule spminuteSchedule = base.Schedule as SPMinuteSchedule;
				return SPDiagnosticsXEventQueryDataProvider.LastJobExecuteOUtcTime.AddMinutes((double)(2 * spminuteSchedule.Interval)) < DateTime.UtcNow;
			}
			return true;
		}

		// Token: 0x06010954 RID: 67924 RVA: 0x0065D584 File Offset: 0x0065B784
		private void InspectDatabaseServers()
		{
			foreach (SPServiceInstance spserviceInstance in base.Farm.Services.GetValue<SPDatabaseService>().Instances)
			{
				SPDatabaseServiceInstance spdatabaseServiceInstance = (SPDatabaseServiceInstance)spserviceInstance;
				if (this.ShouldMonitor(spdatabaseServiceInstance))
				{
					try
					{
						this.EnsureCollectors(spdatabaseServiceInstance);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(296004U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Failed to create XEvent collector on {0}. The error is {1}", new object[] { spdatabaseServiceInstance.NormalizedDataSource, ex.Message });
					}
				}
			}
			foreach (KeyValuePair<string, Dictionary<Type, SPXEventQueryCollector>> keyValuePair in SPDiagnosticsXEventQueryDataProvider.s_DatabaseCollectors)
			{
				foreach (KeyValuePair<Type, SPXEventQueryCollector> keyValuePair2 in keyValuePair.Value)
				{
					try
					{
						keyValuePair2.Value.ProcessData();
						foreach (SPXEventQueryCollector.QueryData queryData in keyValuePair2.Value.Queries)
						{
							if (keyValuePair2.Key == typeof(SPDevDashboardQueryCollector))
							{
								if (queryData != null)
								{
									this.DataStore.Add(queryData.BuildSPDiagnosticsData());
								}
							}
							else if (keyValuePair2.Key == typeof(SPSQLIOIntensiveXEventQueryCollector) && queryData != null)
							{
								SqlTraceEvent sqlTraceEvent = queryData.BuildSPTraceEvent();
								sqlTraceEvent.serverName = keyValuePair.Key;
								this.WriteSQLIOIntensiveQueries(sqlTraceEvent);
							}
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(17168010U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Failed to query for data on the XEvent collector on {0}. The error is {1}", new object[] { keyValuePair2.Key, ex2.Message });
					}
					finally
					{
						if (keyValuePair2.Value != null)
						{
							keyValuePair2.Value.Clear();
						}
					}
				}
			}
		}

		// Token: 0x06010955 RID: 67925 RVA: 0x0065D834 File Offset: 0x0065BA34
		private bool ShouldMonitor(SPDatabaseServiceInstance dbInstance)
		{
			return dbInstance.Databases.Count > 0;
		}

		// Token: 0x06010956 RID: 67926 RVA: 0x0065D844 File Offset: 0x0065BA44
		private SPXEventQueryCollector CreateAndStartCollector<T>(SPDatabaseServiceInstance dbInstance, SPDatabase database) where T : SPXEventQueryCollector
		{
			string text;
			if (database == null)
			{
				text = dbInstance.GetMasterSession(true).ConnectionString;
				this.ClearLegacySessions(text);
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
			string text2 = string.Format(CultureInfo.InvariantCulture, "SharePoint_Diagnostics_{0}", new object[] { base.Farm.Id.ToString("N") });
			SPXEventQueryCollector spxeventQueryCollector = SPXEventQueryCollector.CreateQueryCollector<T>(text2, text);
			try
			{
				spxeventQueryCollector.Start();
			}
			catch (SqlException ex)
			{
				spxeventQueryCollector = null;
				ULS.SendTraceTag(296005U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Failed to Sql Query data XEvent collector on {0} with error {1}", new object[] { dbInstance.NormalizedDataSource, ex.Message });
			}
			return spxeventQueryCollector;
		}

		// Token: 0x06010957 RID: 67927 RVA: 0x0065D948 File Offset: 0x0065BB48
		private void ClearLegacySessions(string connString)
		{
			SqlSession sqlSession = new SqlSession(connString, null);
			List<string> list = new List<string>();
			using (SqlCommand sqlCommand = new SqlCommand("SELECT name FROM sys.server_event_sessions WHERE name LIKE 'SharePoint_Diagnostics%' and startup_state=0"))
			{
				try
				{
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							list.Add(sqlDataReader.GetString(0));
						}
					}
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(582803U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Cannot get legacy event sessions {0}", new object[] { ex.Message });
				}
			}
			foreach (string text in list)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "DROP EVENT SESSION {0} ON SERVER", new object[] { text });
				using (SqlCommand sqlCommand2 = new SqlCommand(text2))
				{
					try
					{
						sqlSession.ExecuteNonQuery(sqlCommand2);
					}
					catch (SqlException ex2)
					{
						ULS.SendTraceTag(582804U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Cannot drop legacy event sessions {0} because error {1}", new object[] { text, ex2.Message });
					}
				}
			}
		}

		// Token: 0x06010958 RID: 67928 RVA: 0x0065DACC File Offset: 0x0065BCCC
		private void EnsureCollectors(SPDatabaseServiceInstance databaseServiceInstance)
		{
			if (databaseServiceInstance.Server.IsSqlAzure)
			{
				ULS.SendTraceTag(21594136U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.VerboseEx, "We are not going to process XEvents to {0} because it causes issues with SQL Azure", new object[] { databaseServiceInstance.NormalizedDataSource });
				return;
			}
			if (!SPDiagnosticsXEventQueryDataProvider.s_DatabaseCollectors.ContainsKey(databaseServiceInstance.NormalizedDataSource))
			{
				Dictionary<Type, SPXEventQueryCollector> dictionary = this.CreateCollectors(databaseServiceInstance, null);
				if (dictionary.Count > 0)
				{
					SPDiagnosticsXEventQueryDataProvider.s_DatabaseCollectors.Add(databaseServiceInstance.NormalizedDataSource, dictionary);
				}
			}
		}

		// Token: 0x06010959 RID: 67929 RVA: 0x0065DB48 File Offset: 0x0065BD48
		private Dictionary<Type, SPXEventQueryCollector> CreateCollectors(SPDatabaseServiceInstance databaseServiceInstance, SPDatabase database)
		{
			Dictionary<Type, SPXEventQueryCollector> dictionary = new Dictionary<Type, SPXEventQueryCollector>();
			if (!SPGlobal.IsSPO)
			{
				SPXEventQueryCollector spxeventQueryCollector = this.CreateAndStartCollector<SPDevDashboardQueryCollector>(databaseServiceInstance, database);
				if (spxeventQueryCollector != null)
				{
					dictionary[spxeventQueryCollector.GetType()] = spxeventQueryCollector;
				}
			}
			if (database != null)
			{
				SPSQLIOIntensiveXEventQueryCollector spsqliointensiveXEventQueryCollector = (SPSQLIOIntensiveXEventQueryCollector)this.CreateAndStartCollector<SPSQLIOIntensiveXEventQueryCollector>(databaseServiceInstance, database);
				if (this.m_EnableAuditDataCollection)
				{
					SPFarm local = SPFarm.Local;
					if (local != null && local.AzureDBCredSettings != null)
					{
						SPFarmLevelAzureCredentials azureDBCredSettings = local.AzureDBCredSettings;
						if (azureDBCredSettings.AzureServerAdminCredentialSettingsForConnection != null)
						{
							spsqliointensiveXEventQueryCollector.AddIgnoredUser(azureDBCredSettings.AzureServerAdminCredentialSettingsForConnection.Username);
						}
						if (azureDBCredSettings.AzureContentDBOwnerCredentialSettings != null)
						{
							spsqliointensiveXEventQueryCollector.AddIgnoredUser(azureDBCredSettings.AzureContentDBOwnerCredentialSettings.Username);
						}
						if (azureDBCredSettings.AzureContentDBAccessCredentialSettings != null)
						{
							spsqliointensiveXEventQueryCollector.AddIgnoredUser(azureDBCredSettings.AzureContentDBAccessCredentialSettings.Username);
						}
						spsqliointensiveXEventQueryCollector.Stop();
						spsqliointensiveXEventQueryCollector.Start();
					}
				}
				if (spsqliointensiveXEventQueryCollector != null)
				{
					dictionary[spsqliointensiveXEventQueryCollector.GetType()] = spsqliointensiveXEventQueryCollector;
				}
			}
			return dictionary;
		}

		// Token: 0x0601095A RID: 67930 RVA: 0x0065DC48 File Offset: 0x0065BE48
		private void WriteSQLIOIntensiveQueries(SqlTraceEvent sqlEvent)
		{
			SPIOIntensiveQueryDiagnosticProvider local = SPIOIntensiveQueryDiagnosticProvider.Local;
			local.WriteDataRowToServer(sqlEvent.startTime, sqlEvent.serverName, new object[]
			{
				sqlEvent.databaseName,
				sqlEvent.databaseID,
				sqlEvent.objectName,
				sqlEvent.startTime,
				sqlEvent.endTime,
				sqlEvent.duration,
				sqlEvent.reads,
				sqlEvent.writes,
				sqlEvent.cpu,
				sqlEvent.textData,
				(sqlEvent.binaryData == null) ? new byte[0] : sqlEvent.binaryData,
				sqlEvent.ntUserName,
				sqlEvent.clientHostName,
				sqlEvent.clientProcessID,
				sqlEvent.applicationName,
				sqlEvent.sqlSecurityLoginName,
				sqlEvent.spid
			});
		}

		// Token: 0x0400A93E RID: 43326
		private static Dictionary<string, Dictionary<Type, SPXEventQueryCollector>> s_DatabaseCollectors = new Dictionary<string, Dictionary<Type, SPXEventQueryCollector>>();

		// Token: 0x0400A93F RID: 43327
		private static bool s_IsRunning = false;

		// Token: 0x0400A940 RID: 43328
		[Persisted]
		private SPDiagnosticDataStore m_DataStore = new SPUsageDBScopeStore();

		// Token: 0x0400A941 RID: 43329
		[Persisted]
		private int m_EventDumpInterval = 5000;

		// Token: 0x0400A942 RID: 43330
		[Persisted]
		private bool m_EnableAuditDataCollection;
	}
}
