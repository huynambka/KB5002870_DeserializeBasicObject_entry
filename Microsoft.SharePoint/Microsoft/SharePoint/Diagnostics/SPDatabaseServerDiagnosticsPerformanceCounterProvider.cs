using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019CB RID: 6603
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPDatabaseServerDiagnosticsPerformanceCounterProvider : SPDiagnosticsPerformanceCounterProvider
	{
		// Token: 0x17005285 RID: 21125
		// (get) Token: 0x06010A45 RID: 68165 RVA: 0x00662D53 File Offset: 0x00660F53
		internal static string ObjectName
		{
			get
			{
				return "job-diagnostics-performance-counter-sql-provider";
			}
		}

		// Token: 0x17005286 RID: 21126
		// (get) Token: 0x06010A46 RID: 68166 RVA: 0x00662D5A File Offset: 0x00660F5A
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPDatabaseServerDiagnosticsPerfMonProviderDescription", new object[0]);
			}
		}

		// Token: 0x06010A47 RID: 68167 RVA: 0x00662D6C File Offset: 0x00660F6C
		public SPDatabaseServerDiagnosticsPerformanceCounterProvider()
		{
		}

		// Token: 0x06010A48 RID: 68168 RVA: 0x00662D74 File Offset: 0x00660F74
		public SPDatabaseServerDiagnosticsPerformanceCounterProvider(SPService service)
			: base(SPResource.GetString("SPDatabaseServerDiagnosticsPerfMonProviderTitle", new object[0]), SPDatabaseServerDiagnosticsPerformanceCounterProvider.ObjectName, "every 1 minutes", service, SPJobLockType.Job)
		{
			this.m_Categories = new List<SPPerformanceCategoryDefinition>();
			this.m_Categories.AddRange(new SPPerformanceCategoryDefinition[]
			{
				new SPGeneralPerformanceCategoryDefinition("Processor", new List<string> { "% Processor Time" }, new List<string> { "_Total" }),
				new SPGeneralPerformanceCategoryDefinition("Memory", new List<string> { "Available Mbytes" }),
				new SPGeneralPerformanceCategoryDefinition("Process", new List<string> { "Thread Count" }, new List<string> { "sqlservr" })
			});
			SPFarm farm = service.Farm;
			if (farm != null && farm.InitializationSettings.IsEnabled)
			{
				SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
				bool value = initializationSettings.GetValue<bool>("AddLogicalDiskPerfCounter");
				if (value)
				{
					this.m_Categories.AddRange(new SPPerformanceCategoryDefinition[]
					{
						new SPGeneralPerformanceCategoryDefinition("LogicalDisk", new List<string> { "Avg. Disk Queue Length", "% Free Space", "Free Megabytes" }, true)
					});
				}
				bool value2 = initializationSettings.GetValue<bool>("AddDatabaseServerPerfCounter");
				if (value2)
				{
					this.m_Categories.AddRange(new SPPerformanceCategoryDefinition[]
					{
						new SPGeneralPerformanceCategoryDefinition("SQLServer:Wait Statistics", new List<string> { "Lock waits", "Page IO latch waits", "Network IO waits", "Page latch waits", "Non-Page latch waits" }, new List<string> { "Waits in progress" }),
						new SPGeneralPerformanceCategoryDefinition("SQLServer:Database Mirroring", new List<string> { "Transaction Delay" }, new List<string> { "_Total" }),
						new SPGeneralPerformanceCategoryDefinition("SQLServer:Transactions", new List<string> { "Transactions" }, true)
					});
				}
			}
			else
			{
				this.m_Categories.AddRange(new SPPerformanceCategoryDefinition[]
				{
					new SPGeneralPerformanceCategoryDefinition("LogicalDisk", new List<string> { "Avg. Disk Queue Length" }, true)
				});
			}
			foreach (SPPerformanceCategoryDefinition spperformanceCategoryDefinition in this.m_Categories)
			{
				spperformanceCategoryDefinition.ProviderName = this.Name;
			}
			base.IsDisabled = true;
		}

		// Token: 0x06010A49 RID: 68169 RVA: 0x00663058 File Offset: 0x00661258
		public override void Sync()
		{
			if (!string.IsNullOrEmpty(SPDatabaseServerDiagnosticsPerformanceCounterProvider.sqlsessionString) && !SPDatabaseServerDiagnosticsPerformanceCounterProvider.sqlsessionString.Equals(base.SqlSession.ConnectionString, StringComparison.OrdinalIgnoreCase))
			{
				SPDiagnosticsPerformanceCounterProvider.CounterCollection.InvalidateCollectionCache();
			}
			SPDatabaseServerDiagnosticsPerformanceCounterProvider.sqlsessionString = base.SqlSession.ConnectionString;
			List<SPServer> list = new List<SPServer>();
			foreach (SPServer spserver in SPFarm.Local.Servers)
			{
				SPDatabaseServiceInstanceCollection spdatabaseServiceInstanceCollection = new SPDatabaseServiceInstanceCollection(spserver);
				if (spdatabaseServiceInstanceCollection.Count > 0 && !spserver.IsSqlAzure)
				{
					list.Add(spserver);
				}
			}
			Dictionary<string, Exception> dictionary = new Dictionary<string, Exception>();
			using (this.m_BulkProcessor = new SPBulkUsageDBProcessor(this.TableName, base.SqlSession))
			{
				foreach (SPServer spserver2 in list)
				{
					Exception ex = null;
					if (this.ServerIsAvailableNow(spserver2.Name, ref ex))
					{
						lock (SPDiagnosticsPerformanceCounterProvider.s_CounterCollectionLock)
						{
							foreach (SPPerformanceCategoryDefinition spperformanceCategoryDefinition in this.m_Categories)
							{
								try
								{
									this.CollectCounter(spperformanceCategoryDefinition, spserver2.Name);
								}
								catch (Exception ex2)
								{
									dictionary.Add(spserver2.Name + " " + spperformanceCategoryDefinition.CategoryName, ex2);
								}
							}
							continue;
						}
					}
					if (ex != null)
					{
						dictionary.Add(spserver2.Name, ex);
					}
				}
				this.m_BulkProcessor.SubmitCacheDataToDatabase();
			}
			if (dictionary.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (KeyValuePair<string, Exception> keyValuePair in dictionary)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1};", new object[]
					{
						keyValuePair.Key,
						keyValuePair.Value.Message
					}));
				}
				stringBuilder.Append(SPResource.GetString("SPDatabaseServerDiagnosticsPerfMonProviderErrorMessage", new object[0]));
				ULS.SendTraceTag(1622739U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Error when collecting performance counters ", new object[] { stringBuilder.ToString() });
			}
		}

		// Token: 0x06010A4A RID: 68170 RVA: 0x0066332C File Offset: 0x0066152C
		private bool ServerIsAvailableNow(string machineName, ref Exception ex)
		{
			bool flag = false;
			try
			{
				using (RegistryKey.OpenRemoteBaseKey(RegistryHive.PerformanceData, machineName))
				{
					flag = true;
				}
			}
			catch (IOException ex2)
			{
				ULS.SendTraceTag(1701984051U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "IO Error when opening performance registry key on {0}. Error is {1} ", new object[] { machineName, ex2.Message });
				ex = ex2;
			}
			catch (UnauthorizedAccessException ex3)
			{
				ULS.SendTraceTag(1701984052U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "No registry rights when opening performance registry key on {0}. Error is {1} ", new object[] { machineName, ex3.Message });
				ex = ex3;
			}
			catch (SecurityException ex4)
			{
				ULS.SendTraceTag(1701984053U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "No permission when opening performance registry key on {0}. Error is {1} ", new object[] { machineName, ex4.Message });
				ex = ex4;
			}
			return flag;
		}

		// Token: 0x06010A4B RID: 68171 RVA: 0x00663434 File Offset: 0x00661634
		protected override void OnPreCreate()
		{
			SPFarm farm = base.Farm;
			if (farm != null && farm.InitializationSettings.IsEnabled)
			{
				SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
				bool value = initializationSettings.GetValue<bool>("Enableperfcountersqlprovider");
				if (value)
				{
					base.IsDisabled = false;
				}
			}
		}

		// Token: 0x0400AA6B RID: 43627
		private static string sqlsessionString = string.Empty;
	}
}
