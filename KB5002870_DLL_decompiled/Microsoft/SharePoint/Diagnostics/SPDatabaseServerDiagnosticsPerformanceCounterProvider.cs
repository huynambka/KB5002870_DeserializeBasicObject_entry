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

namespace Microsoft.SharePoint.Diagnostics;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDatabaseServerDiagnosticsPerformanceCounterProvider : SPDiagnosticsPerformanceCounterProvider
{
	private static string sqlsessionString = string.Empty;

	internal static string ObjectName => "job-diagnostics-performance-counter-sql-provider";

	public override string Description => SPResource.GetString("SPDatabaseServerDiagnosticsPerfMonProviderDescription");

	public SPDatabaseServerDiagnosticsPerformanceCounterProvider()
	{
	}

	public SPDatabaseServerDiagnosticsPerformanceCounterProvider(SPService service)
		: base(SPResource.GetString("SPDatabaseServerDiagnosticsPerfMonProviderTitle"), ObjectName, "every 1 minutes", service, SPJobLockType.Job)
	{
		m_Categories = new List<SPPerformanceCategoryDefinition>();
		m_Categories.AddRange(new SPPerformanceCategoryDefinition[3]
		{
			new SPGeneralPerformanceCategoryDefinition("Processor", new List<string> { "% Processor Time" }, new List<string> { "_Total" }),
			new SPGeneralPerformanceCategoryDefinition("Memory", new List<string> { "Available Mbytes" }),
			new SPGeneralPerformanceCategoryDefinition("Process", new List<string> { "Thread Count" }, new List<string> { "sqlservr" })
		});
		SPFarm farm = service.Farm;
		if (farm != null && farm.InitializationSettings.IsEnabled)
		{
			SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
			if (initializationSettings.GetValue<bool>("AddLogicalDiskPerfCounter"))
			{
				m_Categories.AddRange(new SPPerformanceCategoryDefinition[1]
				{
					new SPGeneralPerformanceCategoryDefinition("LogicalDisk", new List<string> { "Avg. Disk Queue Length", "% Free Space", "Free Megabytes" }, monitorAllInstances: true)
				});
			}
			if (initializationSettings.GetValue<bool>("AddDatabaseServerPerfCounter"))
			{
				m_Categories.AddRange(new SPPerformanceCategoryDefinition[3]
				{
					new SPGeneralPerformanceCategoryDefinition("SQLServer:Wait Statistics", new List<string> { "Lock waits", "Page IO latch waits", "Network IO waits", "Page latch waits", "Non-Page latch waits" }, new List<string> { "Waits in progress" }),
					new SPGeneralPerformanceCategoryDefinition("SQLServer:Database Mirroring", new List<string> { "Transaction Delay" }, new List<string> { "_Total" }),
					new SPGeneralPerformanceCategoryDefinition("SQLServer:Transactions", new List<string> { "Transactions" }, monitorAllInstances: true)
				});
			}
		}
		else
		{
			m_Categories.AddRange(new SPPerformanceCategoryDefinition[1]
			{
				new SPGeneralPerformanceCategoryDefinition("LogicalDisk", new List<string> { "Avg. Disk Queue Length" }, monitorAllInstances: true)
			});
		}
		foreach (SPPerformanceCategoryDefinition category in m_Categories)
		{
			category.ProviderName = Name;
		}
		base.IsDisabled = true;
	}

	public override void Sync()
	{
		if (!string.IsNullOrEmpty(sqlsessionString) && !sqlsessionString.Equals(base.SqlSession.ConnectionString, StringComparison.OrdinalIgnoreCase))
		{
			CounterCollection.InvalidateCollectionCache();
		}
		sqlsessionString = base.SqlSession.ConnectionString;
		List<SPServer> list = new List<SPServer>();
		foreach (SPServer server in SPFarm.Local.Servers)
		{
			SPDatabaseServiceInstanceCollection sPDatabaseServiceInstanceCollection = new SPDatabaseServiceInstanceCollection(server);
			if (sPDatabaseServiceInstanceCollection.Count > 0 && !server.IsSqlAzure)
			{
				list.Add(server);
			}
		}
		Dictionary<string, Exception> dictionary = new Dictionary<string, Exception>();
		using (m_BulkProcessor = new SPBulkUsageDBProcessor(TableName, base.SqlSession))
		{
			foreach (SPServer item in list)
			{
				Exception ex = null;
				if (ServerIsAvailableNow(item.Name, ref ex))
				{
					lock (SPDiagnosticsPerformanceCounterProvider.s_CounterCollectionLock)
					{
						foreach (SPPerformanceCategoryDefinition category in m_Categories)
						{
							try
							{
								CollectCounter(category, item.Name);
							}
							catch (Exception value)
							{
								dictionary.Add(item.Name + " " + category.CategoryName, value);
							}
						}
					}
				}
				else if (ex != null)
				{
					dictionary.Add(item.Name, ex);
				}
			}
			m_BulkProcessor.SubmitCacheDataToDatabase();
		}
		if (dictionary.Count <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, Exception> item2 in dictionary)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1};", new object[2]
			{
				item2.Key,
				item2.Value.Message
			}));
		}
		stringBuilder.Append(SPResource.GetString("SPDatabaseServerDiagnosticsPerfMonProviderErrorMessage"));
		ULS.SendTraceTag(1622739u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Error when collecting performance counters ", stringBuilder.ToString());
	}

	private bool ServerIsAvailableNow(string machineName, ref Exception ex)
	{
		bool result = false;
		try
		{
			using (RegistryKey.OpenRemoteBaseKey(RegistryHive.PerformanceData, machineName))
			{
				result = true;
			}
		}
		catch (IOException ex2)
		{
			ULS.SendTraceTag(1701984051u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "IO Error when opening performance registry key on {0}. Error is {1} ", machineName, ex2.Message);
			ex = ex2;
		}
		catch (UnauthorizedAccessException ex3)
		{
			ULS.SendTraceTag(1701984052u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "No registry rights when opening performance registry key on {0}. Error is {1} ", machineName, ex3.Message);
			ex = ex3;
		}
		catch (SecurityException ex4)
		{
			ULS.SendTraceTag(1701984053u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "No permission when opening performance registry key on {0}. Error is {1} ", machineName, ex4.Message);
			ex = ex4;
		}
		return result;
	}

	protected override void OnPreCreate()
	{
		SPFarm farm = base.Farm;
		if (farm != null && farm.InitializationSettings.IsEnabled)
		{
			SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
			if (initializationSettings.GetValue<bool>("Enableperfcountersqlprovider"))
			{
				base.IsDisabled = false;
			}
		}
	}
}
