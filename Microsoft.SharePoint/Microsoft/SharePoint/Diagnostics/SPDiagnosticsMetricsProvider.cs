using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics.Eventing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02001998 RID: 6552
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDiagnosticsMetricsProvider : SPDiagnosticsProvider
	{
		// Token: 0x17005243 RID: 21059
		// (get) Token: 0x06010920 RID: 67872 RVA: 0x0065C11C File Offset: 0x0065A31C
		public static SPDiagnosticsMetricsProvider Local
		{
			get
			{
				SPDiagnosticsMetricsProvider spdiagnosticsMetricsProvider = null;
				SPFarm local = SPFarm.Local;
				if (local != null && local.TimerService != null)
				{
					spdiagnosticsMetricsProvider = local.TimerService.GetChild<SPDiagnosticsMetricsProvider>("job-diagnostics-performance-metric-provider");
				}
				return spdiagnosticsMetricsProvider;
			}
		}

		// Token: 0x17005244 RID: 21060
		// (get) Token: 0x06010921 RID: 67873 RVA: 0x0065C15A File Offset: 0x0065A35A
		// (set) Token: 0x06010922 RID: 67874 RVA: 0x0065C162 File Offset: 0x0065A362
		public SPDiagnosticDataStore DataStore
		{
			get
			{
				return this.m_DataStore;
			}
			set
			{
				this.m_DataStore = value;
			}
		}

		// Token: 0x17005245 RID: 21061
		// (get) Token: 0x06010923 RID: 67875 RVA: 0x0065C16B File Offset: 0x0065A36B
		public IList<SPEventCollectionSetting> EventCollectionSettings
		{
			get
			{
				return this.m_EventCollectionSettings;
			}
		}

		// Token: 0x17005246 RID: 21062
		// (get) Token: 0x06010924 RID: 67876 RVA: 0x0065C173 File Offset: 0x0065A373
		public override string Description
		{
			get
			{
				return "The diagnostic data provider that collects the perf metrics data";
			}
		}

		// Token: 0x17005247 RID: 21063
		// (get) Token: 0x06010925 RID: 67877 RVA: 0x0065C17A File Offset: 0x0065A37A
		public override string TableName
		{
			get
			{
				return "MonitoredScopes";
			}
		}

		// Token: 0x17005248 RID: 21064
		// (get) Token: 0x06010926 RID: 67878 RVA: 0x0065C181 File Offset: 0x0065A381
		public string MonitoredScopeDiagnosticsDataTableName
		{
			get
			{
				return "MonitoredScopeDiagnosticsData";
			}
		}

		// Token: 0x17005249 RID: 21065
		// (get) Token: 0x06010927 RID: 67879 RVA: 0x0065C188 File Offset: 0x0065A388
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return new List<SPColumnDefinition>
				{
					new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier),
					new SPColumnDefinition("Name", SqlDbType.NVarChar, 256),
					new SPColumnDefinition("ScopeId", SqlDbType.BigInt),
					new SPColumnDefinition("ParentId", SqlDbType.BigInt),
					new SPColumnDefinition("StartTime", SqlDbType.DateTime2),
					new SPColumnDefinition("EndTime", SqlDbType.DateTime2),
					new SPColumnDefinition("Flags", SqlDbType.BigInt)
				};
			}
		}

		// Token: 0x1700524A RID: 21066
		// (get) Token: 0x06010928 RID: 67880 RVA: 0x0065C21C File Offset: 0x0065A41C
		public IList<SPColumnDefinition> MonitoredScopeDiagnosticsDataColumns
		{
			get
			{
				return new List<SPColumnDefinition>
				{
					new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier),
					new SPColumnDefinition("ScopeId", SqlDbType.BigInt),
					new SPColumnDefinition("Name", SqlDbType.NVarChar, 256),
					new SPColumnDefinition("Flag", SqlDbType.BigInt),
					new SPColumnDefinition("ValueInt", SqlDbType.BigInt),
					new SPColumnDefinition("ValueFloat", SqlDbType.Float),
					new SPColumnDefinition("ValueString", SqlDbType.NVarChar, 512),
					new SPColumnDefinition("ValueBinary", SqlDbType.VarBinary, -1)
				};
			}
		}

		// Token: 0x06010929 RID: 67881 RVA: 0x0065C2C7 File Offset: 0x0065A4C7
		public SPDiagnosticsMetricsProvider()
		{
		}

		// Token: 0x0601092A RID: 67882 RVA: 0x0065C2D0 File Offset: 0x0065A4D0
		public SPDiagnosticsMetricsProvider(SPService service)
			: base(SPResource.GetString(SPGlobal.ServerCulture, "PerfMetricProviderJobName", new object[0]), "job-diagnostics-performance-metric-provider", "every 1 minutes", service, SPJobLockType.None)
		{
			this.m_DataStore = new SPUsageDBScopeStore();
			this.m_EventCollectionSettings = new List<SPEventCollectionSetting>
			{
				new SPEventCollectionSetting(SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, 1UL, 4, true)
			};
		}

		// Token: 0x0601092B RID: 67883 RVA: 0x0065C330 File Offset: 0x0065A530
		internal IList<Tuple<string, IList<SqlParameter>, string>> GetStoredProcedureDefinition()
		{
			List<Tuple<string, IList<SqlParameter>, string>> list = new List<Tuple<string, IList<SqlParameter>, string>>();
			list.Add(new Tuple<string, IList<SqlParameter>, string>("proc_GetMonitoredScopes", new List<SqlParameter>
			{
				new SqlParameter("CorrelationId", SqlDbType.UniqueIdentifier)
			}, string.Format(CultureInfo.InvariantCulture, "\r\n                            AS\r\n                            BEGIN\r\n                                SET NOCOUNT ON;\r\n                                 SELECT TOP(1000000) CorrelationId, Name, ScopeId, ParentId,StartTime, EndTime, RowCreatedTime, MachineName FROM {0} WITH(NOLOCK)\r\n                                 WHERE CorrelationId=@CorrelationId ORDER BY StartTime\r\n                            END", new object[] { this.TableName })));
			list.Add(new Tuple<string, IList<SqlParameter>, string>("proc_GetMonitoredScope", new List<SqlParameter>
			{
				new SqlParameter("CorrelationId", SqlDbType.UniqueIdentifier),
				new SqlParameter("ScopeId", SqlDbType.BigInt)
			}, string.Format(CultureInfo.InvariantCulture, "\r\n                            AS\r\n                            BEGIN\r\n                                SET NOCOUNT ON;\r\n                                SELECT TOP(1) CorrelationId, Name, ScopeId, ParentId,StartTime, EndTime, RowCreatedTime, MachineName FROM {0}  WITH(NOLOCK)\r\n                                WHERE CorrelationId=@CorrelationId AND ScopeId=@ScopeId\r\n                            END", new object[] { this.TableName })));
			Tuple<string, IList<SqlParameter>, string> tuple = new Tuple<string, IList<SqlParameter>, string>("proc_GetDiagnosticsData", new List<SqlParameter>
			{
				new SqlParameter("CorrelationId", SqlDbType.UniqueIdentifier),
				new SqlParameter("ScopeId", SqlDbType.BigInt),
				new SqlParameter("Name", SqlDbType.NVarChar, 256)
			}, string.Format(CultureInfo.InvariantCulture, "\r\n                         AS\r\n                         BEGIN\r\n                             SET NOCOUNT ON;\r\n                             SELECT TOP(1000000) CorrelationId,ScopeId,Name, ValueInt,  ValueFloat, Valuestring,ValueBinary, LogTime, RowCreatedTime  \r\n                             From {0}  WITH(NOLOCK)\r\n                             WHERE\r\n                                CorrelationId=@CorrelationId AND \r\n                                (@ScopeId is NULL OR ScopeId=@ScopeId) AND\r\n                                (@Name is NULL OR Name LIKE @Name)\r\n                             ORDER BY LogTime\r\n                         END", new object[] { this.MonitoredScopeDiagnosticsDataTableName }));
			tuple.Item2[1].IsNullable = true;
			tuple.Item2[2].IsNullable = true;
			list.Add(tuple);
			list.Add(new Tuple<string, IList<SqlParameter>, string>("proc_GetCorrelationIdAndUsers", new List<SqlParameter>
			{
				new SqlParameter("StartTime", SqlDbType.DateTime2)
			}, string.Format(CultureInfo.InvariantCulture, "\r\n                            AS\r\n                            BEGIN\r\n                               SET NOCOUNT ON;\r\n                               SELECT CorrelationId,Name,ValueString FROM {0}  WITH(NOLOCK)\r\n                               WHERE\r\n                                    CorrelationId in (SELECT DISTINCT(CorrelationId) From {0}  WITH(NOLOCK) WHERE RowCreatedTime>@StartTime)\r\n                                    AND Name='CurrentUser'\r\n                               ORDER BY LogTime\r\n                            END", new object[] { this.MonitoredScopeDiagnosticsDataTableName })));
			return list;
		}

		// Token: 0x0601092C RID: 67884 RVA: 0x0065C4DC File Offset: 0x0065A6DC
		public override void OnProvisioning()
		{
			lock (SPDiagnosticsMetricsProvider.s_ProvisioningLock)
			{
				base.Provision();
				this.CreateTable(this.MonitoredScopeDiagnosticsDataTableName, this.MonitoredScopeDiagnosticsDataColumns);
				this.EnsureWCFSettings();
				base.CreateIndex(this.TableName, "IX_CorrelationId", new List<SPColumnDefinition>
				{
					new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier),
					new SPColumnDefinition("ScopeId", SqlDbType.UniqueIdentifier)
				}, true);
				base.CreateIndex(this.TableName, "IX_RowCreatedTimeCorrelationId", new List<SPColumnDefinition>
				{
					new SPColumnDefinition("RowCreatedTime", SqlDbType.DateTime),
					new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier)
				});
				base.CreateIndex(this.MonitoredScopeDiagnosticsDataTableName, "IX_CorrelationId", new List<SPColumnDefinition>
				{
					new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier),
					new SPColumnDefinition("ScopeId", SqlDbType.UniqueIdentifier)
				});
				base.CreateIndex(this.MonitoredScopeDiagnosticsDataTableName, "IX_RowCreatedTimeCorrelationId", new List<SPColumnDefinition>
				{
					new SPColumnDefinition("RowCreatedTime", SqlDbType.DateTime),
					new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier),
					new SPColumnDefinition("Name", SqlDbType.NVarChar, 256)
				}, true);
				foreach (Tuple<string, IList<SqlParameter>, string> tuple in this.GetStoredProcedureDefinition())
				{
					base.CreateStoredProcedure(tuple.Item1, tuple.Item2, tuple.Item3);
				}
				this.EnsureAppPoolPermissions();
			}
		}

		// Token: 0x0601092D RID: 67885 RVA: 0x0065C6B4 File Offset: 0x0065A8B4
		public override void OnUnprovisioning()
		{
			lock (SPDiagnosticsMetricsProvider.s_ProvisioningLock)
			{
				base.OnUnprovisioning();
				this.DropTable(this.MonitoredScopeDiagnosticsDataTableName);
			}
		}

		// Token: 0x0601092E RID: 67886 RVA: 0x0065C808 File Offset: 0x0065AA08
		public override void Sync()
		{
			lock (SPDiagnosticsMetricsProvider.s_SyncLock)
			{
				if (!SPDiagnosticsMetricsProvider.s_HasTraceSessionStarted)
				{
					SPServer.EnsureUniqueEncodedServerIds();
					if (SPServer.RegistryEncodedServerId != SPServer.Local.EncodedServerId)
					{
						SPServer.RegistryEncodedServerId = SPServer.Local.EncodedServerId;
					}
					if (SPFarm.RegistryEncodedFarmId != SPFarm.Local.EncodedFarmId)
					{
						SPFarm.RegistryEncodedFarmId = SPFarm.Local.EncodedFarmId;
					}
					ThreadPool.QueueUserWorkItem(delegate(object param0)
					{
						try
						{
							if (this.EventCollectionSettings != null)
							{
								SPDiagnosticsMetricsProvider.s_TraceSession = new TraceEventSession("SharePointDiagnostics", null, SharePointDiagnosticsProviderTraceEventParser.ProviderGuid);
								foreach (SPEventCollectionSetting speventCollectionSetting2 in this.EventCollectionSettings)
								{
									SPDiagnosticsMetricsProvider.s_TraceSession.EnableProvider(speventCollectionSetting2.ProviderId, (TraceEventLevel)speventCollectionSetting2.Level, speventCollectionSetting2.MatchAnyKeywords, 0UL, speventCollectionSetting2.IsEnabled, null);
								}
								RealTimeETWTraceSource realTimeETWTraceSource = new RealTimeETWTraceSource("SharePointDiagnostics");
								SPDiagnosticsMetricsProvider.s_TraceEventProcessor = new SPDiagnosticsEventProcessor(realTimeETWTraceSource);
								SPDiagnosticsMetricsProvider.s_TraceEventProcessor.DataStore = this.DataStore;
							}
							SPDiagnosticsMetricsProvider.s_TraceEventProcessor.Start();
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1802057582U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Failure in the trace listener. error is {0}. Stack is {1}", new object[] { ex.Message, ex.StackTrace });
							SPDiagnosticsMetricsProvider.s_HasTraceSessionStarted = false;
						}
					});
					SPDiagnosticsMetricsProvider.s_HasTraceSessionStarted = true;
				}
				else if (base.LastRunTime < base.LastUpdateInfo.Time)
				{
					SPDiagnosticsMetricsProvider.s_TraceSession = new TraceEventSession("SharePointDiagnostics", null, SharePointDiagnosticsProviderTraceEventParser.ProviderGuid);
					foreach (SPEventCollectionSetting speventCollectionSetting in this.EventCollectionSettings)
					{
						SPDiagnosticsMetricsProvider.s_TraceSession.EnableProvider(speventCollectionSetting.ProviderId, (TraceEventLevel)speventCollectionSetting.Level, speventCollectionSetting.MatchAnyKeywords, 0UL, speventCollectionSetting.IsEnabled, null);
					}
				}
			}
		}

		// Token: 0x0601092F RID: 67887 RVA: 0x0065C940 File Offset: 0x0065AB40
		private void EnsureWCFSettings()
		{
			SPWcfServiceSettings spwcfServiceSettings = new SPWcfServiceSettings();
			SPWebService value = base.Farm.Services.GetValue<SPWebService>();
			if (!value.WcfServiceSettings.ContainsKey("DiagnosticsData.svc"))
			{
				ULS.SendTraceTag(4834761U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Setting the WCF Settings since DiagnosticData.svc settings doesn't exist");
				spwcfServiceSettings.CloseTimeout = TimeSpan.FromMinutes(1.0);
				spwcfServiceSettings.OpenTimeout = TimeSpan.FromMinutes(1.0);
				spwcfServiceSettings.MaxReceivedMessageSize = 67108864;
				spwcfServiceSettings.ReaderQuotasMaxArrayLength = 65536;
				spwcfServiceSettings.ReaderQuotasMaxBytesPerRead = 16777216;
				spwcfServiceSettings.ReaderQuotasMaxStringContentLength = 16777216;
				value.WcfServiceSettings["DiagnosticsData.svc"] = spwcfServiceSettings;
				value.Update();
				return;
			}
			ULS.SendTraceTag(4834762U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Skipping setting the WCF Settings since DiagnosticData.svc settings exists");
		}

		// Token: 0x06010930 RID: 67888 RVA: 0x0065CA14 File Offset: 0x0065AC14
		internal void EnsureAppPoolPermissions()
		{
			if (SPWebService.ContentService != null && SPWebService.ContentService.ApplicationPools != null)
			{
				foreach (SPApplicationPool spapplicationPool in SPWebService.ContentService.ApplicationPools)
				{
					try
					{
						if (spapplicationPool.ManagedAccount != null && !spapplicationPool.ManagedAccount.Sid.IsWellKnown(WellKnownSidType.LocalServiceSid))
						{
							string username = spapplicationPool.ManagedAccount.Username;
							if (!string.IsNullOrEmpty(username) && this.HasDBAccess(username))
							{
								foreach (Tuple<string, IList<SqlParameter>, string> tuple in this.GetStoredProcedureDefinition())
								{
									SPDatabase.GrantStoredProcedureAccess(username, tuple.Item1, base.SqlSession);
								}
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1126997U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "An error occured while trying to grant '{0}' of exec perm on the usage database.  The following information was provided with this error: {1}", new object[]
						{
							spapplicationPool.ManagedAccount.Username,
							ex.ToString()
						});
					}
				}
			}
		}

		// Token: 0x06010931 RID: 67889 RVA: 0x0065CB60 File Offset: 0x0065AD60
		internal bool HasDBAccess(string userName)
		{
			bool flag = false;
			if (userName == null)
			{
				return flag;
			}
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.AppendQuery("BEGIN TRAN ; ");
				spsqlCommand.AppendQuery("SELECT @id=principal_id from sys.database_principals where name = ");
				spsqlCommand.AppendLiteral(userName);
				spsqlCommand.AppendQuery("; ");
				spsqlCommand.AppendQuery("COMMIT");
				SqlParameter sqlParameter = spsqlCommand.Parameters.Add("@id", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				base.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (sqlParameter.Value == DBNull.Value)
				{
					return false;
				}
				flag = 0 != (int)sqlParameter.Value;
			}
			return flag;
		}

		// Token: 0x0400A931 RID: 43313
		private static object s_ProvisioningLock = new object();

		// Token: 0x0400A932 RID: 43314
		private static object s_SyncLock = new object();

		// Token: 0x0400A933 RID: 43315
		private static bool s_HasTraceSessionStarted = false;

		// Token: 0x0400A934 RID: 43316
		private static TraceEventSession s_TraceSession;

		// Token: 0x0400A935 RID: 43317
		private static SPDiagnosticsEventProcessor s_TraceEventProcessor;

		// Token: 0x0400A936 RID: 43318
		[Persisted]
		private SPDiagnosticDataStore m_DataStore;

		// Token: 0x0400A937 RID: 43319
		[Persisted]
		private List<SPEventCollectionSetting> m_EventCollectionSettings;
	}
}
