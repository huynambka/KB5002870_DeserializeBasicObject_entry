using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020CD RID: 8397
	internal sealed class SPServerPerformanceInspector
	{
		// Token: 0x170062AC RID: 25260
		// (get) Token: 0x060149E0 RID: 84448 RVA: 0x007FA600 File Offset: 0x007F8800
		public static SPServerPerformanceInspector Local
		{
			get
			{
				return SPServerPerformanceInspector.m_Instance;
			}
		}

		// Token: 0x060149E1 RID: 84449 RVA: 0x007FA608 File Offset: 0x007F8808
		private SPServerPerformanceInspector()
		{
			List<SPWebApplication> localWebApplications = this.GetLocalWebApplications();
			foreach (SPWebApplication spwebApplication in localWebApplications)
			{
				this.m_PerformanceInspectors.Add(SPPerformanceInspector.GetInspector(spwebApplication));
			}
		}

		// Token: 0x060149E2 RID: 84450 RVA: 0x007FA678 File Offset: 0x007F8878
		public List<SPWebApplication> GetLocalWebApplications()
		{
			List<SPWebApplication> list = new List<SPWebApplication>();
			SPServer local = SPServer.Local;
			if (local != null)
			{
				SPWebServiceInstance localContent = SPWebServiceInstance.LocalContent;
				if (localContent != null)
				{
					SPWebService spwebService = (SPWebService)localContent.Service;
					if (spwebService != null)
					{
						foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
						{
							if (!(spwebApplication is SPAdministrationWebApplication))
							{
								List<SPIisWebSite> list2 = null;
								try
								{
									list2 = spwebApplication.GetLocalIisWebSites();
									foreach (SPIisWebSite spiisWebSite in list2)
									{
										if (spiisWebSite != null && spiisWebSite.ServerState == SPIisWebSite.SPIisServerState.Started)
										{
											list.Add(spwebApplication);
											break;
										}
									}
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(963196017U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Monitorable, "Fail to load running IIS site with the error {0}", new object[] { ex.Message });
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
			}
			return list;
		}

		// Token: 0x060149E3 RID: 84451 RVA: 0x007FA7F8 File Offset: 0x007F89F8
		public bool IsServerBusy()
		{
			bool flag = false;
			foreach (SPPerformanceInspector spperformanceInspector in this.m_PerformanceInspectors)
			{
				if (spperformanceInspector.IsInThrottling())
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x060149E4 RID: 84452 RVA: 0x007FA854 File Offset: 0x007F8A54
		public void EnsureThrottleCountersToDiagnosticProvider(SPDiagnosticsPerformanceCounterProvider provider)
		{
			if (provider == null)
			{
				return;
			}
			List<SPPerformanceMonitorCreationData> list = SPHttpThrottleSettings.CreateDefaultPerformanceCounters();
			foreach (SPPerformanceMonitorCreationData spperformanceMonitorCreationData in list)
			{
				SPDiagnosticsPerformanceCounterProvider.AddCounterToDiagnosticProvider(provider, spperformanceMonitorCreationData);
			}
			foreach (SPPerformanceInspector spperformanceInspector in this.m_PerformanceInspectors)
			{
				SPHttpThrottleSettings httpThrottleSettings = spperformanceInspector.HttpThrottleSettings;
				if (httpThrottleSettings != null)
				{
					foreach (SPPerformanceMonitorCreationData spperformanceMonitorCreationData2 in httpThrottleSettings.PerformanceMonitors)
					{
						SPDiagnosticsPerformanceCounterProvider.AddCounterToDiagnosticProvider(provider, spperformanceMonitorCreationData2);
					}
				}
			}
		}

		// Token: 0x0400D727 RID: 55079
		private List<SPPerformanceInspector> m_PerformanceInspectors = new List<SPPerformanceInspector>();

		// Token: 0x0400D728 RID: 55080
		private static SPServerPerformanceInspector m_Instance = new SPServerPerformanceInspector();
	}
}
