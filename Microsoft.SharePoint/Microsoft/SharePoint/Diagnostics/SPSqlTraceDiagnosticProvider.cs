using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Threading;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019D5 RID: 6613
	internal abstract class SPSqlTraceDiagnosticProvider : SPDiagnosticsProvider, IDisposable
	{
		// Token: 0x170052AA RID: 21162
		// (get) Token: 0x06010A9A RID: 68250 RVA: 0x00664448 File Offset: 0x00662648
		protected virtual SqlTraceEvents[] Events
		{
			get
			{
				return new SqlTraceEvents[]
				{
					SqlTraceEvents.RPCCompleted,
					SqlTraceEvents.SqlBatchCompleted
				};
			}
		}

		// Token: 0x170052AB RID: 21163
		// (get) Token: 0x06010A9B RID: 68251 RVA: 0x00664469 File Offset: 0x00662669
		protected virtual List<SqlTraceFilter> Filters
		{
			get
			{
				return this.DefaultFilters;
			}
		}

		// Token: 0x170052AC RID: 21164
		// (get) Token: 0x06010A9C RID: 68252 RVA: 0x00664474 File Offset: 0x00662674
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					lock (this)
					{
						if (this.m_Columns == null)
						{
							List<SPColumnDefinition> list = new List<SPColumnDefinition>();
							foreach (SqlTraceColumns sqlTraceColumns in SPSqlTraceDiagnosticProvider.s_DefaultColumns)
							{
								list.Add(this.GenerateColumnDefinition(sqlTraceColumns));
							}
							this.m_Columns = list;
						}
					}
				}
				return this.m_Columns;
			}
		}

		// Token: 0x06010A9D RID: 68253 RVA: 0x006644FC File Offset: 0x006626FC
		public void Dispose()
		{
			if (this.m_EventsLock != null)
			{
				this.m_EventsLock.Dispose();
				this.m_EventsLock = null;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x170052AD RID: 21165
		// (get) Token: 0x06010A9E RID: 68254 RVA: 0x0066451E File Offset: 0x0066271E
		private int UsageDbId
		{
			get
			{
				if (this.m_UsageDbId == null)
				{
					this.LookupUsageDbId();
				}
				return this.m_UsageDbId.Value;
			}
		}

		// Token: 0x170052AE RID: 21166
		// (get) Token: 0x06010A9F RID: 68255 RVA: 0x00664540 File Offset: 0x00662740
		private SqlTraceParameters TraceDefinition
		{
			get
			{
				SqlTraceParameters sqlTraceParameters = new SqlTraceParameters();
				foreach (SqlTraceEvents sqlTraceEvents in this.Events)
				{
					foreach (SqlTraceColumns sqlTraceColumns in SPSqlTraceDiagnosticProvider.s_DefaultColumns)
					{
						sqlTraceParameters.AddEventAndColumn(sqlTraceEvents.ToString(), sqlTraceColumns.ToString());
					}
				}
				return sqlTraceParameters;
			}
		}

		// Token: 0x170052AF RID: 21167
		// (get) Token: 0x06010AA0 RID: 68256 RVA: 0x006645B0 File Offset: 0x006627B0
		private SqlTraceParameters MergedTraceDefinition
		{
			get
			{
				SqlTraceParameters traceDefinition = this.TraceDefinition;
				traceDefinition.AddFilters(this.Filters.ToArray());
				return traceDefinition;
			}
		}

		// Token: 0x06010AA1 RID: 68257 RVA: 0x006645D6 File Offset: 0x006627D6
		protected SPSqlTraceDiagnosticProvider()
		{
		}

		// Token: 0x06010AA2 RID: 68258 RVA: 0x006645F4 File Offset: 0x006627F4
		protected SPSqlTraceDiagnosticProvider(string displayTitle, string name, string schedule, SPService service)
			: base(displayTitle, name, schedule, service, SPJobLockType.Job)
		{
		}

		// Token: 0x06010AA3 RID: 68259 RVA: 0x00664618 File Offset: 0x00662818
		public override void Sync()
		{
			this.InitializeBackgroundThreads();
			SPDatabaseService value = base.Farm.Services.GetValue<SPDatabaseService>();
			foreach (SPServiceInstance spserviceInstance in value.Instances)
			{
				SPDatabaseServiceInstance spdatabaseServiceInstance = (SPDatabaseServiceInstance)spserviceInstance;
				if (!spdatabaseServiceInstance.Server.IsSqlAzure)
				{
					this.RecordStoredTracesInUsageDatabase(spdatabaseServiceInstance);
				}
			}
		}

		// Token: 0x06010AA4 RID: 68260 RVA: 0x00664690 File Offset: 0x00662890
		public override void Unprovision()
		{
			this.OnUnprovisioning();
		}

		// Token: 0x06010AA5 RID: 68261 RVA: 0x00664698 File Offset: 0x00662898
		public SPColumnDefinition GenerateColumnDefinition(SqlTraceColumns column)
		{
			string text = column.ToString();
			switch (column)
			{
			case SqlTraceColumns.TextData:
				return new SPColumnDefinition(text, SqlDbType.NVarChar, -1);
			case SqlTraceColumns.BinaryData:
				return new SPColumnDefinition(text, SqlDbType.VarBinary, -1);
			case SqlTraceColumns.DatabaseID:
			case SqlTraceColumns.ClientProcessID:
			case SqlTraceColumns.SPID:
				return new SPColumnDefinition(text, SqlDbType.Int);
			case SqlTraceColumns.TransactionID:
			case SqlTraceColumns.LineNumber:
			case SqlTraceColumns.NTDomainName:
				goto IL_00AB;
			case SqlTraceColumns.NTUserName:
			case SqlTraceColumns.ClientHostName:
			case SqlTraceColumns.ApplicationName:
			case SqlTraceColumns.SqlSecurityLoginName:
				break;
			case SqlTraceColumns.Duration:
			case SqlTraceColumns.Reads:
			case SqlTraceColumns.Writes:
			case SqlTraceColumns.CPU:
				return new SPColumnDefinition(text, SqlDbType.BigInt);
			case SqlTraceColumns.StartTime:
			case SqlTraceColumns.EndTime:
				return new SPColumnDefinition(text, SqlDbType.DateTime);
			default:
				switch (column)
				{
				case SqlTraceColumns.ObjectName:
				case SqlTraceColumns.DatabaseName:
					break;
				default:
					goto IL_00AB;
				}
				break;
			}
			return new SPColumnDefinition(text, SqlDbType.NVarChar, 128);
			IL_00AB:
			throw new ArgumentOutOfRangeException("column", column + " needs a mapped type in this switch");
		}

		// Token: 0x06010AA6 RID: 68262 RVA: 0x0066476A File Offset: 0x0066296A
		protected virtual void InitializeInstanceForTracing(string instanceName)
		{
		}

		// Token: 0x06010AA7 RID: 68263 RVA: 0x0066476C File Offset: 0x0066296C
		private void InitializeBackgroundThreads()
		{
			SPDatabaseService value = base.Farm.Services.GetValue<SPDatabaseService>();
			lock (SPSqlTraceDiagnosticProvider.s_StreamInitialized)
			{
				foreach (SPServiceInstance spserviceInstance in value.Instances)
				{
					SPDatabaseServiceInstance spdatabaseServiceInstance = (SPDatabaseServiceInstance)spserviceInstance;
					if (this.ShouldMonitor(spdatabaseServiceInstance))
					{
						string normalizedDataSource = spdatabaseServiceInstance.NormalizedDataSource;
						SqlTraceParameters mergedTraceDefinition = this.MergedTraceDefinition;
						mergedTraceDefinition.DataSource = normalizedDataSource;
						if (mergedTraceDefinition.ConnectionString == null || mergedTraceDefinition.ConnectionString == "")
						{
							SqlTraceHelper.UpdateTraceParametersConnectionString(mergedTraceDefinition);
						}
						if (this.ShouldCreateTrace(normalizedDataSource, mergedTraceDefinition))
						{
							ULS.SendTraceTag(2431127U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Creating SQL trace on {0}", new object[] { normalizedDataSource });
							try
							{
								this.InitializeInstanceForTracing(normalizedDataSource);
								SPSqlTraceDiagnosticProvider.SqlTraceHandler sqlTraceHandler = new SPSqlTraceDiagnosticProvider.SqlTraceHandler(spdatabaseServiceInstance, this);
								SqlTraceStreamer sqlTraceStreamer = new SqlTraceStreamer();
								SPUsageApplicationProxy @default = SPUsageApplicationProxy.Default;
								if (@default != null)
								{
									SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(@default.DatabaseConnectionString);
									if (normalizedDataSource.Equals(sqlConnectionStringBuilder.DataSource, StringComparison.OrdinalIgnoreCase))
									{
										mergedTraceDefinition.AddFilter(new SqlTraceFilter(SqlTraceColumns.DatabaseID, "<>", this.UsageDbId));
									}
								}
								this.ClearLegacySqlTraces(mergedTraceDefinition);
								mergedTraceDefinition.AddFilter(new SqlTraceFilter(SqlTraceColumns.ObjectID, "<>", 0));
								sqlTraceStreamer.Init(mergedTraceDefinition);
								sqlTraceStreamer.OnEvent(new SqlTraceOnEvent(sqlTraceHandler.Add));
								sqlTraceStreamer.Start();
								SPSqlTraceDiagnosticProvider.s_StreamInitialized[normalizedDataSource + ":" + this.Name] = sqlTraceStreamer.TraceId;
								string text = null;
								foreach (KeyValuePair<string, int> keyValuePair in SPSqlTraceDiagnosticProvider.s_StreamInitialized)
								{
									if (!(keyValuePair.Key == normalizedDataSource + ":" + this.Name))
									{
										string[] array = keyValuePair.Key.Split(new char[] { ':' });
										if (array.Length > 0 && array[0].Equals(normalizedDataSource, StringComparison.OrdinalIgnoreCase) && keyValuePair.Value == sqlTraceStreamer.TraceId)
										{
											text = keyValuePair.Key;
											break;
										}
									}
								}
								if (text != null)
								{
									SPSqlTraceDiagnosticProvider.s_StreamInitialized[text] = -1;
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(2381025U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed to check usage db server {0}", new object[] { ex.Message });
							}
						}
					}
				}
			}
		}

		// Token: 0x06010AA8 RID: 68264 RVA: 0x00664A64 File Offset: 0x00662C64
		private bool ShouldMonitor(SPDatabaseServiceInstance dbInstance)
		{
			bool flag = false;
			foreach (SPDatabase spdatabase in dbInstance.Databases)
			{
				if (spdatabase.SqlSession.IsSqlAzure)
				{
					flag = true;
					break;
				}
			}
			return !flag && dbInstance.Databases.Count > 0;
		}

		// Token: 0x06010AA9 RID: 68265 RVA: 0x00664AD0 File Offset: 0x00662CD0
		private bool ShouldCreateTrace(string datasource, SqlTraceParameters parameters)
		{
			string text = datasource + ":" + this.Name;
			if (!SPSqlTraceDiagnosticProvider.s_StreamInitialized.ContainsKey(text))
			{
				return true;
			}
			if (SPSqlTraceDiagnosticProvider.s_StreamInitialized[text] == -1)
			{
				return true;
			}
			try
			{
				using (SqlConnection sqlConnection = new SqlConnection(parameters.ConnectionString))
				{
					sqlConnection.Open();
					using (SqlCommand sqlCommand = new SqlCommand(" \r\n                    Select Count(1) from sys.traces where id=@traceId", sqlConnection))
					{
						sqlCommand.Parameters.Add(new SqlParameter("@traceId", SqlDbType.Int)).Value = SPSqlTraceDiagnosticProvider.s_StreamInitialized[text];
						if ((int)sqlCommand.ExecuteScalar() == 0)
						{
							return true;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2381027U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Exception querying for existing trace. Exception: {0}", new object[] { ex.Message });
			}
			return false;
		}

		// Token: 0x06010AAA RID: 68266 RVA: 0x00664BE0 File Offset: 0x00662DE0
		private void ClearLegacySqlTraces(SqlTraceParameters parameters)
		{
			using (SqlConnection sqlConnection = new SqlConnection(parameters.ConnectionString))
			{
				List<int> list = new List<int>();
				sqlConnection.Open();
				DateTime dateTime = Process.GetCurrentProcess().StartTime.ToUniversalTime();
				using (SqlCommand sqlCommand = new SqlCommand(" \r\n                    Select id from sys.traces where id>1 and is_default=0 and DateAdd(Minute,DateDiff(Minute,GETDATE(),GETUTCDATE()),start_time)<@TimerStartTime"))
				{
					sqlCommand.Connection = sqlConnection;
					sqlCommand.Parameters.Add(new SqlParameter("@TimerStartTime", SqlDbType.DateTime)).Value = dateTime;
					try
					{
						using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
						{
							while (sqlDataReader.Read())
							{
								int @int = sqlDataReader.GetInt32(0);
								list.Add(@int);
							}
						}
					}
					catch (SqlException ex)
					{
						ULS.SendTraceTag(2381056U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed to get legacy traces, {0}", new object[] { ex.Message });
					}
				}
				foreach (int num in list)
				{
					using (SqlCommand sqlCommand2 = new SqlCommand(" \r\n                                exec sp_trace_setstatus @traceId,0;\r\n                                exec sp_trace_setstatus @traceId,2;", sqlConnection))
					{
						sqlCommand2.Parameters.Add(new SqlParameter("@traceId", SqlDbType.Int)).Value = num;
						try
						{
							sqlCommand2.ExecuteNonQuery();
						}
						catch (SqlException ex2)
						{
							ULS.SendTraceTag(2381057U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed to get remove trace id:{0} error:{1}", new object[] { num, ex2.Message });
						}
					}
				}
			}
		}

		// Token: 0x06010AAB RID: 68267 RVA: 0x00664E28 File Offset: 0x00663028
		private void RecordStoredTracesInUsageDatabase(SPDatabaseServiceInstance inst)
		{
			if (this.m_EventsLock.TryEnterWriteLock(10000))
			{
				List<SqlTraceEvent> list;
				try
				{
					if (this.m_Events.TryGetValue(inst.NormalizedDataSource, out list))
					{
						this.m_Events[inst.NormalizedDataSource] = new List<SqlTraceEvent>();
					}
				}
				finally
				{
					this.m_EventsLock.ExitWriteLock();
				}
				this.PreProcessEvents(list, inst);
				this.RecordTraceEvents(list);
			}
		}

		// Token: 0x06010AAC RID: 68268 RVA: 0x00664EA0 File Offset: 0x006630A0
		internal virtual void PreProcessEvents(List<SqlTraceEvent> events, SPDatabaseServiceInstance inst)
		{
		}

		// Token: 0x06010AAD RID: 68269 RVA: 0x00664EA4 File Offset: 0x006630A4
		private void RecordTraceEvents(List<SqlTraceEvent> events)
		{
			if (events == null)
			{
				return;
			}
			foreach (SqlTraceEvent sqlTraceEvent in events)
			{
				if (sqlTraceEvent.endTime < new DateTime(2000, 1, 1))
				{
					sqlTraceEvent.endTime = sqlTraceEvent.startTime;
				}
				base.WriteDataRowToServer(sqlTraceEvent.startTime.ToUniversalTime(), sqlTraceEvent.serverName, new object[]
				{
					this.SafeEventType(sqlTraceEvent.databaseName),
					sqlTraceEvent.databaseID,
					string.IsNullOrEmpty(sqlTraceEvent.objectName) ? string.Empty : sqlTraceEvent.objectName,
					sqlTraceEvent.startTime.ToUniversalTime(),
					sqlTraceEvent.endTime.ToUniversalTime(),
					sqlTraceEvent.duration,
					sqlTraceEvent.reads,
					sqlTraceEvent.writes,
					sqlTraceEvent.cpu,
					sqlTraceEvent.textData,
					(sqlTraceEvent.binaryData == null) ? new byte[0] : sqlTraceEvent.binaryData,
					this.SafeEventType(sqlTraceEvent.ntUserName),
					this.SafeEventType(sqlTraceEvent.clientHostName),
					sqlTraceEvent.clientProcessID,
					this.SafeEventType(sqlTraceEvent.applicationName),
					this.SafeEventType(sqlTraceEvent.sqlSecurityLoginName),
					sqlTraceEvent.spid
				});
			}
		}

		// Token: 0x06010AAE RID: 68270 RVA: 0x00665060 File Offset: 0x00663260
		private object SafeEventType(object value)
		{
			if (value == null)
			{
				value = string.Empty;
			}
			return value;
		}

		// Token: 0x170052B0 RID: 21168
		// (get) Token: 0x06010AAF RID: 68271 RVA: 0x0066506D File Offset: 0x0066326D
		public List<SqlTraceFilter> DefaultFilters
		{
			get
			{
				return this.InitDefaultFilters();
			}
		}

		// Token: 0x06010AB0 RID: 68272 RVA: 0x00665078 File Offset: 0x00663278
		private List<SqlTraceFilter> InitDefaultFilters()
		{
			return new List<SqlTraceFilter>
			{
				new SqlTraceFilter(SqlTraceColumns.ApplicationName, "not like", "SQL Profiler"),
				new SqlTraceFilter(SqlTraceColumns.ApplicationName, "not like", "SQLAgent%"),
				new SqlTraceFilter(SqlTraceColumns.ApplicationName, "not like", "SQLTrace"),
				new SqlTraceFilter(SqlTraceColumns.Mode, ">=", 4),
				new SqlTraceFilter(SqlTraceColumns.Mode, "<=", 8),
				new SqlTraceFilter(SqlTraceColumns.ClientProcessID, "<>", 0)
			};
		}

		// Token: 0x06010AB1 RID: 68273 RVA: 0x0066511C File Offset: 0x0066331C
		private void LookupUsageDbId()
		{
			using (SqlCommand sqlCommand = new SqlCommand("select db_id()"))
			{
				using (SqlDataReader sqlDataReader = this.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						this.m_UsageDbId = new int?((int)sqlDataReader.GetInt16(0));
					}
				}
			}
		}

		// Token: 0x0400AA7D RID: 43645
		private static Dictionary<string, int> s_StreamInitialized = new Dictionary<string, int>();

		// Token: 0x0400AA7E RID: 43646
		private Dictionary<string, List<SqlTraceEvent>> m_Events = new Dictionary<string, List<SqlTraceEvent>>();

		// Token: 0x0400AA7F RID: 43647
		private List<SPColumnDefinition> m_Columns;

		// Token: 0x0400AA80 RID: 43648
		private ReaderWriterLockSlim m_EventsLock = new ReaderWriterLockSlim();

		// Token: 0x0400AA81 RID: 43649
		private int? m_UsageDbId;

		// Token: 0x0400AA82 RID: 43650
		private static SqlTraceColumns[] s_DefaultColumns = new SqlTraceColumns[]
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

		// Token: 0x020019D6 RID: 6614
		private class SqlTraceHandler
		{
			// Token: 0x06010AB3 RID: 68275 RVA: 0x00665209 File Offset: 0x00663409
			public SqlTraceHandler(SPDatabaseServiceInstance inst, SPSqlTraceDiagnosticProvider provider)
			{
				this.m_Instance = inst;
				this.m_Provider = provider;
			}

			// Token: 0x06010AB4 RID: 68276 RVA: 0x00665220 File Offset: 0x00663420
			public bool Add(SqlTraceEvent traceEvent)
			{
				if (!Enum.IsDefined(typeof(SqlTraceEvents), traceEvent.Type))
				{
					return true;
				}
				if (this.m_Provider.m_EventsLock.TryEnterReadLock(10000))
				{
					List<SqlTraceEvent> list;
					try
					{
						if (!this.m_Provider.m_Events.TryGetValue(this.m_Instance.NormalizedDataSource, out list))
						{
							list = (this.m_Provider.m_Events[this.m_Instance.NormalizedDataSource] = new List<SqlTraceEvent>());
						}
					}
					finally
					{
						this.m_Provider.m_EventsLock.ExitReadLock();
					}
					if (traceEvent.serverName == null)
					{
						traceEvent.serverName = this.m_Instance.NormalizedDataSource;
					}
					list.Add(traceEvent);
				}
				return true;
			}

			// Token: 0x0400AA83 RID: 43651
			private SPDatabaseServiceInstance m_Instance;

			// Token: 0x0400AA84 RID: 43652
			private SPSqlTraceDiagnosticProvider m_Provider;
		}
	}
}
