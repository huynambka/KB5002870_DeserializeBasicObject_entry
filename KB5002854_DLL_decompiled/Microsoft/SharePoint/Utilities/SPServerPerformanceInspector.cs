using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPServerPerformanceInspector
{
	private List<SPPerformanceInspector> m_PerformanceInspectors = new List<SPPerformanceInspector>();

	private static SPServerPerformanceInspector m_Instance = new SPServerPerformanceInspector();

	public static SPServerPerformanceInspector Local => m_Instance;

	private SPServerPerformanceInspector()
	{
		List<SPWebApplication> localWebApplications = GetLocalWebApplications();
		foreach (SPWebApplication item in localWebApplications)
		{
			m_PerformanceInspectors.Add(SPPerformanceInspector.GetInspector(item));
		}
	}

	public List<SPWebApplication> GetLocalWebApplications()
	{
		List<SPWebApplication> list = new List<SPWebApplication>();
		SPServer local = SPServer.Local;
		if (local != null)
		{
			SPWebServiceInstance localContent = SPWebServiceInstance.LocalContent;
			if (localContent != null)
			{
				SPWebService sPWebService = (SPWebService)localContent.Service;
				if (sPWebService != null)
				{
					foreach (SPWebApplication webApplication in sPWebService.WebApplications)
					{
						if (webApplication is SPAdministrationWebApplication)
						{
							continue;
						}
						List<SPIisWebSite> list2 = null;
						try
						{
							list2 = webApplication.GetLocalIisWebSites();
							foreach (SPIisWebSite item in list2)
							{
								if (item != null && item.ServerState == SPIisWebSite.SPIisServerState.Started)
								{
									list.Add(webApplication);
									break;
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(963196017u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Monitorable, "Fail to load running IIS site with the error {0}", ex.Message);
						}
						finally
						{
							if (list2 != null)
							{
								for (int i = 0; i < list2.Count; i++)
								{
									if (list2[i] != null)
									{
										list2[i].Dispose();
									}
								}
							}
						}
					}
				}
			}
		}
		return list;
	}

	public bool IsServerBusy()
	{
		bool result = false;
		foreach (SPPerformanceInspector performanceInspector in m_PerformanceInspectors)
		{
			if (performanceInspector.IsInThrottling())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void EnsureThrottleCountersToDiagnosticProvider(SPDiagnosticsPerformanceCounterProvider provider)
	{
		if (provider == null)
		{
			return;
		}
		List<SPPerformanceMonitorCreationData> list = SPHttpThrottleSettings.CreateDefaultPerformanceCounters();
		foreach (SPPerformanceMonitorCreationData item in list)
		{
			SPDiagnosticsPerformanceCounterProvider.AddCounterToDiagnosticProvider(provider, item);
		}
		foreach (SPPerformanceInspector performanceInspector in m_PerformanceInspectors)
		{
			SPHttpThrottleSettings httpThrottleSettings = performanceInspector.HttpThrottleSettings;
			if (!(httpThrottleSettings != null))
			{
				continue;
			}
			foreach (SPPerformanceMonitorCreationData performanceMonitor in httpThrottleSettings.PerformanceMonitors)
			{
				SPDiagnosticsPerformanceCounterProvider.AddCounterToDiagnosticProvider(provider, performanceMonitor);
			}
		}
	}
}
