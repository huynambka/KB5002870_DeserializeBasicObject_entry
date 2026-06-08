using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019CA RID: 6602
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPWebFrontEndDiagnosticsPerformanceCounterProvider : SPDiagnosticsPerformanceCounterProvider
	{
		// Token: 0x17005283 RID: 21123
		// (get) Token: 0x06010A3F RID: 68159 RVA: 0x00662320 File Offset: 0x00660520
		public static string ObjectName
		{
			get
			{
				return "job-diagnostics-performance-counter-wfe-provider";
			}
		}

		// Token: 0x17005284 RID: 21124
		// (get) Token: 0x06010A40 RID: 68160 RVA: 0x00662327 File Offset: 0x00660527
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPWebFrontEndDiagnosticsPerfMonProviderDescription", new object[0]);
			}
		}

		// Token: 0x06010A41 RID: 68161 RVA: 0x00662339 File Offset: 0x00660539
		public SPWebFrontEndDiagnosticsPerformanceCounterProvider()
		{
		}

		// Token: 0x06010A42 RID: 68162 RVA: 0x00662344 File Offset: 0x00660544
		public SPWebFrontEndDiagnosticsPerformanceCounterProvider(SPService service)
			: base(SPResource.GetString("SPWebFrontEndDiagnosticsPerfMonProviderTitle", new object[0]), SPWebFrontEndDiagnosticsPerformanceCounterProvider.ObjectName, "every 1 minutes", service, SPJobLockType.None)
		{
			this.m_Categories = new List<SPPerformanceCategoryDefinition>();
			SPFarm farm = service.Farm;
			if (farm == null || !farm.Properties.ContainsKey("DoNotStorePerfCountersInUsageDB") || farm.Properties["DoNotStorePerfCountersInUsageDB"].GetType() != typeof(bool) || !(bool)farm.Properties["DoNotStorePerfCountersInUsageDB"])
			{
				this.m_Categories.AddRange(new SPPerformanceCategoryDefinition[]
				{
					new SPGeneralPerformanceCategoryDefinition(SPPerformanceCategoryDefinition.s_WebServiceCategory, SPPerformanceCategoryDefinition.s_WebServiceDefaultCounterNames, true),
					new SPGeneralPerformanceCategoryDefinition("Process", new List<string> { "Private Bytes", "ID Process" }, new List<string> { "OWSTIMER", "W3WP" }),
					new SPGeneralPerformanceCategoryDefinition("Processor", new List<string> { "% Processor Time" }, new List<string> { "_Total" })
				});
				SPServerPerformanceInspector.Local.EnsureThrottleCountersToDiagnosticProvider(this);
				foreach (SPPerformanceCategoryDefinition spperformanceCategoryDefinition in this.m_Categories)
				{
					spperformanceCategoryDefinition.ProviderName = this.Name;
				}
			}
			if (farm != null && farm.InitializationSettings.IsEnabled)
			{
				SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
				bool value = initializationSettings.GetValue<bool>("AddAccessServicesPerfCounter");
				if (value)
				{
					this.m_Categories.AddRange(new SPPerformanceCategoryDefinition[]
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
					foreach (SPPerformanceCategoryDefinition spperformanceCategoryDefinition2 in this.m_Categories)
					{
						spperformanceCategoryDefinition2.ProviderName = this.Name;
					}
				}
				if (initializationSettings.GetValue<bool>("DiagnosticsMemoryHeapSizes"))
				{
					this.m_Categories.AddRange(new SPPerformanceCategoryDefinition[]
					{
						new SPGeneralPerformanceCategoryDefinition("Memory", new List<string> { "Available Mbytes", "Available Bytes" }),
						new SPGeneralPerformanceCategoryDefinition("SharePoint Foundation", new List<string> { "Global Heap size" }, true),
						new SPGeneralPerformanceCategoryDefinition(".NET CLR Memory", new List<string> { "Gen 0 heap size", "Gen 1 heap size", "Gen 2 heap size", "Large Object Heap size" }, new List<string> { "_Global_", "OWSTIMER", "W3WP" })
					});
					foreach (SPPerformanceCategoryDefinition spperformanceCategoryDefinition3 in this.m_Categories)
					{
						spperformanceCategoryDefinition3.ProviderName = this.Name;
					}
				}
				if (initializationSettings.GetValue<bool>("DiagnosticsDistributedCacheCounters"))
				{
					this.m_Categories.AddRange(new SPPerformanceCategoryDefinition[]
					{
						new SPGeneralPerformanceCategoryDefinition("AppFabric Caching:Host", new List<string> { "Total Data Size Bytes", "Total Requests Served /sec", "Total Failure Exceptions /sec", "Total Connections Count", "Total Requests Served" }),
						new SPGeneralPerformanceCategoryDefinition("AppFabric Caching:Cache", new List<string> { "Total Data Size Bytes", "Total Object Count" }, true)
					});
					foreach (SPPerformanceCategoryDefinition spperformanceCategoryDefinition4 in this.m_Categories)
					{
						spperformanceCategoryDefinition4.ProviderName = this.Name;
					}
				}
				if (initializationSettings.GetValue<bool>("DiagnosticsProcessCPUCounters"))
				{
					this.m_Categories.AddRange(new SPPerformanceCategoryDefinition[]
					{
						new SPGeneralPerformanceCategoryDefinition("Process", new List<string> { "% Processor Time" }, new List<string> { "_Total", "Idle", "OWSTIMER", "W3WP" })
					});
					foreach (SPPerformanceCategoryDefinition spperformanceCategoryDefinition5 in this.m_Categories)
					{
						spperformanceCategoryDefinition5.ProviderName = this.Name;
					}
				}
				if (SPGlobal.IsSPO)
				{
					this.m_Categories.AddRange(new SPPerformanceCategoryDefinition[]
					{
						new SPGeneralPerformanceCategoryDefinition("SharePoint Foundation", new List<string> { "Config Total Read Operations", "Config Total Read SLA Operations", "Config Total Write Operations", "Config Total Write SLA Operations" }, true)
					});
					foreach (SPPerformanceCategoryDefinition spperformanceCategoryDefinition6 in this.m_Categories)
					{
						spperformanceCategoryDefinition6.ProviderName = this.Name;
					}
				}
			}
		}

		// Token: 0x06010A43 RID: 68163 RVA: 0x00662B40 File Offset: 0x00660D40
		public override void Sync()
		{
			lock (SPDiagnosticsPerformanceCounterProvider.s_CounterCollectionLock)
			{
				using (new SPMonitoredScope("WFE Perf Counter Collection"))
				{
					StringBuilder stringBuilder = new StringBuilder(1024);
					using (this.m_BulkProcessor = new SPBulkUsageDBProcessor(this.TableName, base.SqlSession))
					{
						foreach (SPPerformanceCategoryDefinition spperformanceCategoryDefinition in this.m_Categories)
						{
							try
							{
								this.CollectCounter(spperformanceCategoryDefinition, null);
							}
							catch (Win32Exception ex)
							{
								if (ex.ErrorCode != -1073738816)
								{
									stringBuilder.Append(spperformanceCategoryDefinition.CategoryName + ex.Message);
								}
							}
							catch (Exception ex2)
							{
								stringBuilder.Append(spperformanceCategoryDefinition.CategoryName + ex2.Message);
							}
						}
						this.m_BulkProcessor.SubmitCacheDataToDatabase();
					}
					if (stringBuilder.Length > 0)
					{
						ULS.SendTraceTag(1593564U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Error when collecting performance counters {0}", new object[] { stringBuilder.ToString() });
					}
				}
			}
		}

		// Token: 0x06010A44 RID: 68164 RVA: 0x00662D0C File Offset: 0x00660F0C
		protected override void OnPreCreate()
		{
			SPFarm farm = base.Farm;
			if (farm != null && farm.InitializationSettings.IsEnabled)
			{
				SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
				bool value = initializationSettings.GetValue<bool>("Enableperfcounterwfeprovider");
				if (value)
				{
					base.IsDisabled = false;
				}
			}
		}
	}
}
