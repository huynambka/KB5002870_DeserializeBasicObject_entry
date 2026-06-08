using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPWebFrontEndDiagnosticsPerformanceCounterProvider : SPDiagnosticsPerformanceCounterProvider
{
	public static string ObjectName => "job-diagnostics-performance-counter-wfe-provider";

	public override string Description => SPResource.GetString("SPWebFrontEndDiagnosticsPerfMonProviderDescription");

	public SPWebFrontEndDiagnosticsPerformanceCounterProvider()
	{
	}

	public SPWebFrontEndDiagnosticsPerformanceCounterProvider(SPService service)
		: base(SPResource.GetString("SPWebFrontEndDiagnosticsPerfMonProviderTitle"), ObjectName, "every 1 minutes", service, SPJobLockType.None)
	{
		m_Categories = new List<SPPerformanceCategoryDefinition>();
		SPFarm farm = service.Farm;
		if (farm == null || !farm.Properties.ContainsKey("DoNotStorePerfCountersInUsageDB") || farm.Properties["DoNotStorePerfCountersInUsageDB"].GetType() != typeof(bool) || !(bool)farm.Properties["DoNotStorePerfCountersInUsageDB"])
		{
			m_Categories.AddRange(new SPPerformanceCategoryDefinition[3]
			{
				new SPGeneralPerformanceCategoryDefinition(SPPerformanceCategoryDefinition.s_WebServiceCategory, SPPerformanceCategoryDefinition.s_WebServiceDefaultCounterNames, monitorAllInstances: true),
				new SPGeneralPerformanceCategoryDefinition("Process", new List<string> { "Private Bytes", "ID Process" }, new List<string> { "OWSTIMER", "W3WP" }),
				new SPGeneralPerformanceCategoryDefinition("Processor", new List<string> { "% Processor Time" }, new List<string> { "_Total" })
			});
			SPServerPerformanceInspector.Local.EnsureThrottleCountersToDiagnosticProvider(this);
			foreach (SPPerformanceCategoryDefinition category in m_Categories)
			{
				category.ProviderName = Name;
			}
		}
		if (!(farm != null) || !farm.InitializationSettings.IsEnabled)
		{
			return;
		}
		SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
		if (initializationSettings.GetValue<bool>("AddAccessServicesPerfCounter"))
		{
			m_Categories.AddRange(new SPPerformanceCategoryDefinition[6]
			{
				new SPGeneralPerformanceCategoryDefinition("Processor", new List<string> { "% Processor Time" }, new List<string> { "_Total" }),
				new SPGeneralPerformanceCategoryDefinition("Access Services: Secure Store Services", new List<string> { "Application login set processing time", "Application login retrieve processing time", "Application login delete processing time", "Application login create processing time", "Server login set processing time", "Server login retrieve processing time", "Server login delete processing time", "Server login create processing time" }),
				new SPGeneralPerformanceCategoryDefinition("Access Services: Data Access Layer", new List<string>
				{
					"Avg. DAC Extraction Duration", "Avg. DAC Installation Duration", "Avg. Get Object Schema Duration", "Avg. SQL Write Failures", "SQL Write Attempts", "SQL Connection Attempts", "Unique SQL Connection Attempts", "Unique Successful SQL Connections", "SQL Connection Retry Attempts", "Successful SQL Connection Retries",
					"Avg. SQL Connection Retry Failures"
				}),
				new SPGeneralPerformanceCategoryDefinition("Access Services: WFE Proxy", new List<string> { "Total Available ADS Servers", "Total Healthy Available ADS Servers", "Requests per second", "Active Requests" }),
				new SPGeneralPerformanceCategoryDefinition("Access Services: Template Manager", new List<string> { "Avg. SPApp Installation Duration", "Avg. SPApp Extraction Duration" }),
				new SPGeneralPerformanceCategoryDefinition("Access Services: Access Data Services", new List<string> { "Average Data Store Request Processing Time", "Data Store Requests/sec", "Availability of Access Workload", "Availability of Application Workload", "Capacity of Access Workload", "Capacity of Application Workload" })
			});
			foreach (SPPerformanceCategoryDefinition category2 in m_Categories)
			{
				category2.ProviderName = Name;
			}
		}
		if (initializationSettings.GetValue<bool>("DiagnosticsMemoryHeapSizes"))
		{
			m_Categories.AddRange(new SPPerformanceCategoryDefinition[3]
			{
				new SPGeneralPerformanceCategoryDefinition("Memory", new List<string> { "Available Mbytes", "Available Bytes" }),
				new SPGeneralPerformanceCategoryDefinition("SharePoint Foundation", new List<string> { "Global Heap size" }, monitorAllInstances: true),
				new SPGeneralPerformanceCategoryDefinition(".NET CLR Memory", new List<string> { "Gen 0 heap size", "Gen 1 heap size", "Gen 2 heap size", "Large Object Heap size" }, new List<string> { "_Global_", "OWSTIMER", "W3WP" })
			});
			foreach (SPPerformanceCategoryDefinition category3 in m_Categories)
			{
				category3.ProviderName = Name;
			}
		}
		if (initializationSettings.GetValue<bool>("DiagnosticsDistributedCacheCounters"))
		{
			m_Categories.AddRange(new SPPerformanceCategoryDefinition[2]
			{
				new SPGeneralPerformanceCategoryDefinition("AppFabric Caching:Host", new List<string> { "Total Data Size Bytes", "Total Requests Served /sec", "Total Failure Exceptions /sec", "Total Connections Count", "Total Requests Served" }),
				new SPGeneralPerformanceCategoryDefinition("AppFabric Caching:Cache", new List<string> { "Total Data Size Bytes", "Total Object Count" }, monitorAllInstances: true)
			});
			foreach (SPPerformanceCategoryDefinition category4 in m_Categories)
			{
				category4.ProviderName = Name;
			}
		}
		if (initializationSettings.GetValue<bool>("DiagnosticsProcessCPUCounters"))
		{
			m_Categories.AddRange(new SPPerformanceCategoryDefinition[1]
			{
				new SPGeneralPerformanceCategoryDefinition("Process", new List<string> { "% Processor Time" }, new List<string> { "_Total", "Idle", "OWSTIMER", "W3WP" })
			});
			foreach (SPPerformanceCategoryDefinition category5 in m_Categories)
			{
				category5.ProviderName = Name;
			}
		}
		if (!SPGlobal.IsSPO)
		{
			return;
		}
		m_Categories.AddRange(new SPPerformanceCategoryDefinition[1]
		{
			new SPGeneralPerformanceCategoryDefinition("SharePoint Foundation", new List<string> { "Config Total Read Operations", "Config Total Read SLA Operations", "Config Total Write Operations", "Config Total Write SLA Operations" }, monitorAllInstances: true)
		});
		foreach (SPPerformanceCategoryDefinition category6 in m_Categories)
		{
			category6.ProviderName = Name;
		}
	}

	public override void Sync()
	{
		lock (SPDiagnosticsPerformanceCounterProvider.s_CounterCollectionLock)
		{
			using (new SPMonitoredScope("WFE Perf Counter Collection"))
			{
				StringBuilder stringBuilder = new StringBuilder(1024);
				using (m_BulkProcessor = new SPBulkUsageDBProcessor(TableName, base.SqlSession))
				{
					foreach (SPPerformanceCategoryDefinition category in m_Categories)
					{
						try
						{
							CollectCounter(category, null);
						}
						catch (Win32Exception ex)
						{
							if (ex.ErrorCode != -1073738816)
							{
								stringBuilder.Append(category.CategoryName + ex.Message);
							}
						}
						catch (Exception ex2)
						{
							stringBuilder.Append(category.CategoryName + ex2.Message);
						}
					}
					m_BulkProcessor.SubmitCacheDataToDatabase();
				}
				if (stringBuilder.Length > 0)
				{
					ULS.SendTraceTag(1593564u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Error when collecting performance counters {0}", stringBuilder.ToString());
				}
			}
		}
	}

	protected override void OnPreCreate()
	{
		SPFarm farm = base.Farm;
		if (farm != null && farm.InitializationSettings.IsEnabled)
		{
			SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
			if (initializationSettings.GetValue<bool>("Enableperfcounterwfeprovider"))
			{
				base.IsDisabled = false;
			}
		}
	}
}
