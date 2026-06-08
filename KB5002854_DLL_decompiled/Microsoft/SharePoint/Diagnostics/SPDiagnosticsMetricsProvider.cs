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

namespace Microsoft.SharePoint.Diagnostics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDiagnosticsMetricsProvider : SPDiagnosticsProvider
{
	private static object s_ProvisioningLock = new object();

	private static object s_SyncLock = new object();

	private static bool s_HasTraceSessionStarted = false;

	private static TraceEventSession s_TraceSession;

	private static SPDiagnosticsEventProcessor s_TraceEventProcessor;

	[Persisted]
	private SPDiagnosticDataStore m_DataStore;

	[Persisted]
	private List<SPEventCollectionSetting> m_EventCollectionSettings;

	public static SPDiagnosticsMetricsProvider Local
	{
		get
		{
			SPDiagnosticsMetricsProvider result = null;
			SPFarm local = SPFarm.Local;
			if (local != null && local.TimerService != null)
			{
				result = local.TimerService.GetChild<SPDiagnosticsMetricsProvider>("job-diagnostics-performance-metric-provider");
			}
			return result;
		}
	}

	public SPDiagnosticDataStore DataStore
	{
		get
		{
			return m_DataStore;
		}
		set
		{
			m_DataStore = value;
		}
	}

	public IList<SPEventCollectionSetting> EventCollectionSettings => m_EventCollectionSettings;

	public override string Description => "The diagnostic data provider that collects the perf metrics data";

	public override string TableName => "MonitoredScopes";

	public string MonitoredScopeDiagnosticsDataTableName => "MonitoredScopeDiagnosticsData";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			List<SPColumnDefinition> list = new List<SPColumnDefinition>();
			list.Add(new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier));
			list.Add(new SPColumnDefinition("Name", SqlDbType.NVarChar, 256));
			list.Add(new SPColumnDefinition("ScopeId", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("ParentId", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("StartTime", SqlDbType.DateTime2));
			list.Add(new SPColumnDefinition("EndTime", SqlDbType.DateTime2));
			list.Add(new SPColumnDefinition("Flags", SqlDbType.BigInt));
			return list;
		}
	}

	public IList<SPColumnDefinition> MonitoredScopeDiagnosticsDataColumns
	{
		get
		{
			List<SPColumnDefinition> list = new List<SPColumnDefinition>();
			list.Add(new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier));
			list.Add(new SPColumnDefinition("ScopeId", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Name", SqlDbType.NVarChar, 256));
			list.Add(new SPColumnDefinition("Flag", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("ValueInt", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("ValueFloat", SqlDbType.Float));
			list.Add(new SPColumnDefinition("ValueString", SqlDbType.NVarChar, 512));
			list.Add(new SPColumnDefinition("ValueBinary", SqlDbType.VarBinary, -1));
			return list;
		}
	}

	public SPDiagnosticsMetricsProvider()
	{
	}

	public SPDiagnosticsMetricsProvider(SPService service)
		: base(SPResource.GetString(SPGlobal.ServerCulture, "PerfMetricProviderJobName"), "job-diagnostics-performance-metric-provider", "every 1 minutes", service, SPJobLockType.None)
	{
		m_DataStore = new SPUsageDBScopeStore();
		m_EventCollectionSettings = new List<SPEventCollectionSetting>
		{
			new SPEventCollectionSetting(SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, 1uL, 4, isEnabled: true)
		};
	}

	internal IList<Tuple<string, IList<SqlParameter>, string>> GetStoredProcedureDefinition()
	{
		List<Tuple<string, IList<SqlParameter>, string>> list = new List<Tuple<string, IList<SqlParameter>, string>>();
		list.Add(new Tuple<string, IList<SqlParameter>, string>("proc_GetMonitoredScopes", new List<SqlParameter>
		{
			new SqlParameter("CorrelationId", SqlDbType.UniqueIdentifier)
		}, string.Format(CultureInfo.InvariantCulture, "\r\n                            AS\r\n                            BEGIN\r\n                                SET NOCOUNT ON;\r\n                                 SELECT TOP(1000000) CorrelationId, Name, ScopeId, ParentId,StartTime, EndTime, RowCreatedTime, MachineName FROM {0} WITH(NOLOCK)\r\n                                 WHERE CorrelationId=@CorrelationId ORDER BY StartTime\r\n                            END", new object[1] { TableName })));
		list.Add(new Tuple<string, IList<SqlParameter>, string>("proc_GetMonitoredScope", new List<SqlParameter>
		{
			new SqlParameter("CorrelationId", SqlDbType.UniqueIdentifier),
			new SqlParameter("ScopeId", SqlDbType.BigInt)
		}, string.Format(CultureInfo.InvariantCulture, "\r\n                            AS\r\n                            BEGIN\r\n                                SET NOCOUNT ON;\r\n                                SELECT TOP(1) CorrelationId, Name, ScopeId, ParentId,StartTime, EndTime, RowCreatedTime, MachineName FROM {0}  WITH(NOLOCK)\r\n                                WHERE CorrelationId=@CorrelationId AND ScopeId=@ScopeId\r\n                            END", new object[1] { TableName })));
		Tuple<string, IList<SqlParameter>, string> tuple = new Tuple<string, IList<SqlParameter>, string>("proc_GetDiagnosticsData", new List<SqlParameter>
		{
			new SqlParameter("CorrelationId", SqlDbType.UniqueIdentifier),
			new SqlParameter("ScopeId", SqlDbType.BigInt),
			new SqlParameter("Name", SqlDbType.NVarChar, 256)
		}, string.Format(CultureInfo.InvariantCulture, "\r\n                         AS\r\n                         BEGIN\r\n                             SET NOCOUNT ON;\r\n                             SELECT TOP(1000000) CorrelationId,ScopeId,Name, ValueInt,  ValueFloat, Valuestring,ValueBinary, LogTime, RowCreatedTime  \r\n                             From {0}  WITH(NOLOCK)\r\n                             WHERE\r\n                                CorrelationId=@CorrelationId AND \r\n                                (@ScopeId is NULL OR ScopeId=@ScopeId) AND\r\n                                (@Name is NULL OR Name LIKE @Name)\r\n                             ORDER BY LogTime\r\n                         END", new object[1] { MonitoredScopeDiagnosticsDataTableName }));
		tuple.Item2[1].IsNullable = true;
		tuple.Item2[2].IsNullable = true;
		list.Add(tuple);
		list.Add(new Tuple<string, IList<SqlParameter>, string>("proc_GetCorrelationIdAndUsers", new List<SqlParameter>
		{
			new SqlParameter("StartTime", SqlDbType.DateTime2)
		}, string.Format(CultureInfo.InvariantCulture, "\r\n                            AS\r\n                            BEGIN\r\n                               SET NOCOUNT ON;\r\n                               SELECT CorrelationId,Name,ValueString FROM {0}  WITH(NOLOCK)\r\n                               WHERE\r\n                                    CorrelationId in (SELECT DISTINCT(CorrelationId) From {0}  WITH(NOLOCK) WHERE RowCreatedTime>@StartTime)\r\n                                    AND Name='CurrentUser'\r\n                               ORDER BY LogTime\r\n                            END", new object[1] { MonitoredScopeDiagnosticsDataTableName })));
		return list;
	}

	public override void OnProvisioning()
	{
		lock (s_ProvisioningLock)
		{
			base.Provision();
			CreateTable(MonitoredScopeDiagnosticsDataTableName, MonitoredScopeDiagnosticsDataColumns);
			EnsureWCFSettings();
			CreateIndex(TableName, "IX_CorrelationId", new List<SPColumnDefinition>
			{
				new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("ScopeId", SqlDbType.UniqueIdentifier)
			}, isClustered: true);
			CreateIndex(TableName, "IX_RowCreatedTimeCorrelationId", new List<SPColumnDefinition>
			{
				new SPColumnDefinition("RowCreatedTime", SqlDbType.DateTime),
				new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier)
			});
			CreateIndex(MonitoredScopeDiagnosticsDataTableName, "IX_CorrelationId", new List<SPColumnDefinition>
			{
				new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("ScopeId", SqlDbType.UniqueIdentifier)
			});
			CreateIndex(MonitoredScopeDiagnosticsDataTableName, "IX_RowCreatedTimeCorrelationId", new List<SPColumnDefinition>
			{
				new SPColumnDefinition("RowCreatedTime", SqlDbType.DateTime),
				new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("Name", SqlDbType.NVarChar, 256)
			}, isClustered: true);
			foreach (Tuple<string, IList<SqlParameter>, string> item in GetStoredProcedureDefinition())
			{
				CreateStoredProcedure(item.Item1, item.Item2, item.Item3);
			}
			EnsureAppPoolPermissions();
		}
	}

	public override void OnUnprovisioning()
	{
		lock (s_ProvisioningLock)
		{
			base.OnUnprovisioning();
			DropTable(MonitoredScopeDiagnosticsDataTableName);
		}
	}

	public override void Sync()
	{
		lock (s_SyncLock)
		{
			if (!s_HasTraceSessionStarted)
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
				ThreadPool.QueueUserWorkItem(delegate
				{
					try
					{
						if (EventCollectionSettings != null)
						{
							s_TraceSession = new TraceEventSession("SharePointDiagnostics", null, SharePointDiagnosticsProviderTraceEventParser.ProviderGuid);
							foreach (SPEventCollectionSetting eventCollectionSetting in EventCollectionSettings)
							{
								s_TraceSession.EnableProvider(eventCollectionSetting.ProviderId, (TraceEventLevel)eventCollectionSetting.Level, eventCollectionSetting.MatchAnyKeywords, 0uL, eventCollectionSetting.IsEnabled, null);
							}
							RealTimeETWTraceSource source = new RealTimeETWTraceSource("SharePointDiagnostics");
							s_TraceEventProcessor = new SPDiagnosticsEventProcessor(source);
							s_TraceEventProcessor.DataStore = DataStore;
						}
						s_TraceEventProcessor.Start();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1802057582u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Failure in the trace listener. error is {0}. Stack is {1}", ex.Message, ex.StackTrace);
						s_HasTraceSessionStarted = false;
					}
				});
				s_HasTraceSessionStarted = true;
			}
			else
			{
				if (!(base.LastRunTime < base.LastUpdateInfo.Time))
				{
					return;
				}
				s_TraceSession = new TraceEventSession("SharePointDiagnostics", null, SharePointDiagnosticsProviderTraceEventParser.ProviderGuid);
				{
					foreach (SPEventCollectionSetting eventCollectionSetting2 in EventCollectionSettings)
					{
						s_TraceSession.EnableProvider(eventCollectionSetting2.ProviderId, (TraceEventLevel)eventCollectionSetting2.Level, eventCollectionSetting2.MatchAnyKeywords, 0uL, eventCollectionSetting2.IsEnabled, null);
					}
					return;
				}
			}
		}
	}

	private void EnsureWCFSettings()
	{
		SPWcfServiceSettings sPWcfServiceSettings = new SPWcfServiceSettings();
		SPWebService value = base.Farm.Services.GetValue<SPWebService>();
		if (!value.WcfServiceSettings.ContainsKey("DiagnosticsData.svc"))
		{
			ULS.SendTraceTag(4834761u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Setting the WCF Settings since DiagnosticData.svc settings doesn't exist");
			sPWcfServiceSettings.CloseTimeout = TimeSpan.FromMinutes(1.0);
			sPWcfServiceSettings.OpenTimeout = TimeSpan.FromMinutes(1.0);
			sPWcfServiceSettings.MaxReceivedMessageSize = 67108864;
			sPWcfServiceSettings.ReaderQuotasMaxArrayLength = 65536;
			sPWcfServiceSettings.ReaderQuotasMaxBytesPerRead = 16777216;
			sPWcfServiceSettings.ReaderQuotasMaxStringContentLength = 16777216;
			value.WcfServiceSettings["DiagnosticsData.svc"] = sPWcfServiceSettings;
			value.Update();
		}
		else
		{
			ULS.SendTraceTag(4834762u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Skipping setting the WCF Settings since DiagnosticData.svc settings exists");
		}
	}

	internal void EnsureAppPoolPermissions()
	{
		if (!(SPWebService.ContentService != null) || SPWebService.ContentService.ApplicationPools == null)
		{
			return;
		}
		foreach (SPApplicationPool applicationPool in SPWebService.ContentService.ApplicationPools)
		{
			try
			{
				if (!(applicationPool.ManagedAccount != null) || applicationPool.ManagedAccount.Sid.IsWellKnown(WellKnownSidType.LocalServiceSid))
				{
					continue;
				}
				string username = applicationPool.ManagedAccount.Username;
				if (string.IsNullOrEmpty(username) || !HasDBAccess(username))
				{
					continue;
				}
				foreach (Tuple<string, IList<SqlParameter>, string> item in GetStoredProcedureDefinition())
				{
					SPDatabase.GrantStoredProcedureAccess(username, item.Item1, base.SqlSession);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1126997u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "An error occured while trying to grant '{0}' of exec perm on the usage database.  The following information was provided with this error: {1}", applicationPool.ManagedAccount.Username, ex.ToString());
			}
		}
	}

	internal bool HasDBAccess(string userName)
	{
		bool result = false;
		if (userName == null)
		{
			return result;
		}
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.AppendQuery("BEGIN TRAN ; ");
		sPSqlCommand.AppendQuery("SELECT @id=principal_id from sys.database_principals where name = ");
		sPSqlCommand.AppendLiteral(userName);
		sPSqlCommand.AppendQuery("; ");
		sPSqlCommand.AppendQuery("COMMIT");
		SqlParameter sqlParameter = sPSqlCommand.Parameters.Add("@id", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		base.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sqlParameter.Value == DBNull.Value)
		{
			return false;
		}
		return 0 != (int)sqlParameter.Value;
	}
}
