using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Management;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Usage;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[Guid("8923E8C1-E1E9-48b1-9874-3EE67552C4CC")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDiagnosticsEventLogProvider : SPDiagnosticsProvider
{
	[Persisted]
	private List<ushort> m_ExcludedEvents;

	[Persisted]
	private List<ushort> m_IncludedEvents;

	public IList<ushort> ExcludedEvents
	{
		get
		{
			if (m_ExcludedEvents == null)
			{
				m_ExcludedEvents = new List<ushort>();
			}
			return m_ExcludedEvents;
		}
	}

	public IList<ushort> IncludedEvents
	{
		get
		{
			if (m_IncludedEvents == null)
			{
				m_IncludedEvents = new List<ushort>();
				m_IncludedEvents.Add(3201);
				m_IncludedEvents.Add(3202);
				m_IncludedEvents.Add(5074);
				m_IncludedEvents.Add(5075);
				m_IncludedEvents.Add(5076);
				m_IncludedEvents.Add(5077);
				m_IncludedEvents.Add(5079);
				m_IncludedEvents.Add(5080);
				m_IncludedEvents.Add(5117);
				m_IncludedEvents.Add(5186);
				m_IncludedEvents.Add(1001);
				m_IncludedEvents.Add(6);
				m_IncludedEvents.Add(106);
				m_IncludedEvents.Add(110);
				m_IncludedEvents.Add(111);
				m_IncludedEvents.Add(112);
				m_IncludedEvents.Add(113);
				m_IncludedEvents.Add(7034);
				m_IncludedEvents.Add(7031);
				m_IncludedEvents.Add(3);
				m_IncludedEvents.Add(8032);
				m_IncludedEvents.Add(8320);
				m_IncludedEvents.Add(8062);
				m_IncludedEvents.Add(3279);
				m_IncludedEvents.Add(8356);
				m_IncludedEvents.Add(8357);
				m_IncludedEvents.Add(8361);
				m_IncludedEvents.Add(8362);
				m_IncludedEvents.Add(8363);
				m_IncludedEvents.Add(8364);
				m_IncludedEvents.Add(8372);
				m_IncludedEvents.Add(8373);
				m_IncludedEvents.Add(8374);
				m_IncludedEvents.Add(8375);
				m_IncludedEvents.Add(8376);
				m_IncludedEvents.Add(12219);
				m_IncludedEvents.Add(12240);
				m_IncludedEvents.Add(101);
				m_IncludedEvents.Add(104);
				m_IncludedEvents.Add(102);
				m_IncludedEvents.Add(100);
				m_IncludedEvents.Add(41);
				m_IncludedEvents.Add(12);
				m_IncludedEvents.Add(5615);
				m_IncludedEvents.Add(0);
				m_IncludedEvents.Add(7777);
				m_IncludedEvents.Add(4999);
			}
			return m_IncludedEvents;
		}
	}

	public override string TableName => "NTEventLog";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			List<SPColumnDefinition> list = new List<SPColumnDefinition>();
			list.Add(new SPColumnDefinition("LogType", SqlDbType.TinyInt));
			list.Add(new SPColumnDefinition("Severity", SqlDbType.TinyInt));
			list.Add(new SPColumnDefinition("Source", SqlDbType.NVarChar, -1));
			list.Add(new SPColumnDefinition("Event", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Category", SqlDbType.NVarChar, -1));
			list.Add(new SPColumnDefinition("Description", SqlDbType.NVarChar, -1));
			return list;
		}
	}

	public override string Description => SPResource.GetString("SPDiagnosticsEventLogProviderDescription");

	public SPDiagnosticsEventLogProvider()
	{
	}

	public SPDiagnosticsEventLogProvider(SPService service)
		: base(SPResource.GetString("SPDiagnosticsEventLogProviderTitle"), "job-diagnostics-event-log-provider", "every 1 minutes", service, SPJobLockType.None)
	{
		m_ExcludedEvents = new List<ushort>();
		m_ExcludedEvents.Add(10016);
	}

	public override void Sync()
	{
		ULS.SendTraceTag(862286899u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "SPDiagnosticsEventLogProvider.Sync");
		try
		{
			string text = ManagementDateTimeConverter.ToDmtfDateTime(GetLastSyncUtc(Environment.MachineName).ToLocalTime());
			ManagementScope scope = new ManagementScope("\\\\.\\root\\CIMV2");
			SelectQuery query = new SelectQuery("SELECT * FROM Win32_NTLogEvent WHERE TimeGenerated > '" + text + "' AND (Logfile = 'Application' OR Logfile = 'System')");
			LogEventSet(scope, query);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(942963000u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "EventLogProvider:  Exception thrown while writing event to logging db: {0}", ex.ToString());
		}
	}

	private void LogEventSet(ManagementScope scope, SelectQuery query)
	{
		using SPBulkUsageDBProcessor sPBulkUsageDBProcessor = new SPBulkUsageDBProcessor(TableName, base.SqlSession);
		using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(scope, query))
		{
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				try
				{
					ushort num = (ushort)item.Properties["EventCode"].Value;
					if (ExcludedEvents.Contains(num))
					{
						continue;
					}
					byte b = (byte)item.Properties["EventType"].Value;
					if (b <= 2 || IncludedEvents.Contains(num))
					{
						DateTime dateTime = ManagementDateTimeConverter.ToDateTime(item.Properties["TimeGenerated"].Value as string);
						string text = item.Properties["Message"].Value as string;
						if (text == null)
						{
							text = string.Empty;
						}
						string text2 = item.Properties["CategoryString"].Value as string;
						if (string.IsNullOrEmpty(text2))
						{
							text2 = string.Empty;
						}
						DateTime dateTime2 = dateTime.ToUniversalTime();
						bool flag = !string.Equals(item.Properties["Logfile"].Value as string, "Application", StringComparison.Ordinal);
						string text3 = item.Properties["SourceName"].Value as string;
						sPBulkUsageDBProcessor.WriteToCache(dateTime2, Columns, Environment.MachineName, Convert.ToInt16(flag), b, text3, num, text2, text);
						NTEventLogEntry usageEvent = new NTEventLogEntry(dateTime2, Environment.MachineName, flag, b, text3, num, text2, (text.Length > 9000) ? text.Substring(0, 9000) : text);
						SPSimpleUsageEventLog.WriteLog(usageEvent);
					}
				}
				catch (Exception ex)
				{
					SqlException ex2 = ex as SqlException;
					if (ex2.Number == 1105)
					{
						throw;
					}
					ULS.SendTraceTag(942962999u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "EventLogProvider:  Exception thrown while writing event to logging db: {0}", ex.ToString());
				}
			}
		}
		sPBulkUsageDBProcessor.SubmitCacheDataToDatabase();
	}

	protected override void OnPreCreate()
	{
		SPFarm farm = base.Farm;
		if (farm != null && farm.InitializationSettings.IsEnabled)
		{
			SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
			if (initializationSettings.GetValue<bool>("Enableeventlogprovider"))
			{
				base.IsDisabled = false;
			}
		}
	}

	public override void OnProvisioning()
	{
		base.OnProvisioning();
		SPUsageUtility.CreateTableValuedFunction(TableName, "MachineName_LogTime", "@MachineName as nvarchar(128), @StartTime as DateTime, @EndTime as DateTime", "IX_MachineName", "MachineName = @MachineName AND LogTime >= @StartTime AND LogTime < @EndTime");
	}
}
