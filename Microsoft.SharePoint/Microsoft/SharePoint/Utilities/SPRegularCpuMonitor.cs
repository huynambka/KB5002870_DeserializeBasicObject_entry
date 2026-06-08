using System;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200209C RID: 8348
	internal static class SPRegularCpuMonitor
	{
		// Token: 0x06014858 RID: 84056 RVA: 0x007F1908 File Offset: 0x007EFB08
		private static void InitializeConfigSettings()
		{
			int num = -1;
			int num2 = int.MaxValue;
			SPServer local = SPServer.Local;
			SPTimerServiceInstance sptimerServiceInstance = ((local == null) ? null : local.ServiceInstances.GetValue<SPTimerServiceInstance>());
			if (sptimerServiceInstance != null && !sptimerServiceInstance.AllowServiceJobs)
			{
				num = 1000;
				num2 = 15;
			}
			SPRegularCpuMonitor.s_cmsPoll = SPMemoryInspector.GetServerProperty<int>("CPU_Poll_Interval", num);
			SPRegularCpuMonitor.s_csCpuSpikeLengthCritical = SPMemoryInspector.GetServerProperty<int>("CPU_Poll_Critical_Spike_Length", num2);
			ULS.SendTraceTag(2122317U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Regular CPU Timer settings: poll frequency {0} ms, spike length {1} seconds", new object[]
			{
				SPRegularCpuMonitor.s_cmsPoll,
				SPRegularCpuMonitor.s_csCpuSpikeLengthCritical
			});
		}

		// Token: 0x06014859 RID: 84057 RVA: 0x007F19B4 File Offset: 0x007EFBB4
		private static void InitializePerfCounter()
		{
			SPRegularCpuMonitor.s_cpuMon = new SPPerformanceCounter("Processor", "% Processor Time", "_Total", SPServer.Local.Name);
			ULS.SendTraceTag(2122318U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Perf counter created; Getting ready to call NextValue()");
			SPRegularCpuMonitor.s_cpuMon.NextValue();
			SPRegularCpuMonitor.s_dtLastCall = DateTime.UtcNow;
			SPRegularCpuMonitor.s_dtSpikeStart = DateTime.MaxValue;
		}

		// Token: 0x0601485A RID: 84058 RVA: 0x007F1A1C File Offset: 0x007EFC1C
		private static void InitializeTimer()
		{
			TimerCallback timerCallback = new TimerCallback(SPRegularCpuMonitor.OnRegularCpuTimerEvent);
			SPRegularCpuMonitor.s_cpuTimer = new Timer(timerCallback, null, 10000, SPRegularCpuMonitor.s_cmsPoll);
			ULS.SendTraceTag(2122319U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Created CpuTimer successfully");
		}

		// Token: 0x0601485B RID: 84059 RVA: 0x007F1A64 File Offset: 0x007EFC64
		private static bool FInitialize()
		{
			bool flag = true;
			try
			{
				SPRegularCpuMonitor.s_dtLastCall = (SPRegularCpuMonitor.s_dtSpikeStart = DateTime.UtcNow);
				SPRegularCpuMonitor.InitializeConfigSettings();
				if (SPRegularCpuMonitor.s_cmsPoll < 0)
				{
					return true;
				}
				SPRegularCpuMonitor.InitializePerfCounter();
				SPRegularCpuMonitor.InitializeTimer();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2122320U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Failed to initialize CpuRegularMonitor due to exception: {0}", new object[] { ex.Message });
				SPRegularCpuMonitor.Uninitialize();
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601485C RID: 84060 RVA: 0x007F1AE4 File Offset: 0x007EFCE4
		private static void Uninitialize()
		{
			if (SPRegularCpuMonitor.s_cpuTimer != null)
			{
				SPRegularCpuMonitor.s_cpuTimer.Dispose();
				SPRegularCpuMonitor.s_cpuTimer = null;
			}
			if (SPRegularCpuMonitor.s_cpuMon != null)
			{
				SPRegularCpuMonitor.s_cpuMon.Dispose();
				SPRegularCpuMonitor.s_cpuMon = null;
			}
		}

		// Token: 0x0601485D RID: 84061 RVA: 0x007F1B14 File Offset: 0x007EFD14
		private static void OnRegularCpuTimerEvent(object obj)
		{
			SPRegularCpuMonitor.CpuMonitorProcCore();
		}

		// Token: 0x0601485E RID: 84062 RVA: 0x007F1B1C File Offset: 0x007EFD1C
		private static void CpuMonitorProcCore()
		{
			try
			{
				float num = SPRegularCpuMonitor.s_cpuMon.NextValue();
				DateTime utcNow = DateTime.UtcNow;
				if (num >= 95f)
				{
					if (SPRegularCpuMonitor.s_dtSpikeStart == DateTime.MaxValue)
					{
						SPRegularCpuMonitor.s_dtSpikeStart = (SPRegularCpuMonitor.s_dtLastSpikeReport = SPRegularCpuMonitor.s_dtLastCall);
					}
					if ((utcNow - SPRegularCpuMonitor.s_dtLastSpikeReport).TotalSeconds > (double)SPRegularCpuMonitor.s_csCpuSpikeLengthCritical)
					{
						SPRegularCpuMonitor.s_dtLastSpikeReport = utcNow;
						ULS.SendTraceTag(2122321U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Monitorable, "CPU Spike since {0:HH:mm:ss.ff}", new object[] { SPRegularCpuMonitor.s_dtSpikeStart });
					}
					else
					{
						ULS.SendTraceTag(2122322U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "CPU Spike since {0:HH:mm:ss.ff}", new object[] { SPRegularCpuMonitor.s_dtSpikeStart });
					}
				}
				else
				{
					if (SPRegularCpuMonitor.s_dtSpikeStart != DateTime.MaxValue)
					{
						ULS.SendTraceTag(2122323U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "CPU Spike from {0:HH:mm:ss.ff} to {1:HH:mm:ss.ff}", new object[]
						{
							SPRegularCpuMonitor.s_dtSpikeStart,
							SPRegularCpuMonitor.s_dtLastCall
						});
						ULSEvent.eventCPUSpike.Send(SPRegularCpuMonitor.s_dtSpikeStart, SPRegularCpuMonitor.s_dtLastCall);
						SPRegularCpuMonitor.s_dtSpikeStart = DateTime.MaxValue;
					}
					if (num >= 90f)
					{
						ULS.SendTraceTag(2122324U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "High CPU Usage: {0} since {1:HH:mm:ss.ff}", new object[]
						{
							(int)num,
							SPRegularCpuMonitor.s_dtLastCall
						});
					}
					else if (num >= 60f)
					{
						ULS.SendTraceTag(2122325U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Somewhat high CPU Usage: {0} since {1:HH:mm:ss.ff}", new object[]
						{
							(int)num,
							SPRegularCpuMonitor.s_dtLastCall
						});
					}
					else
					{
						ULS.SendTraceTag(2122326U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "CPU Usage: {0} since {1:HH:mm:ss.ff}", new object[]
						{
							(int)num,
							SPRegularCpuMonitor.s_dtLastCall
						});
					}
				}
				SPRegularCpuMonitor.s_dtLastCall = utcNow;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2122327U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Exception in CpuMonitorProc: {0}", new object[] { ex.Message });
			}
		}

		// Token: 0x0601485F RID: 84063 RVA: 0x007F1D68 File Offset: 0x007EFF68
		public static bool FUpdateConfig()
		{
			bool flag = true;
			lock (SPRegularCpuMonitor.s_initLock)
			{
				if (SPRegularCpuMonitor.s_cpuTimer == null)
				{
					flag = SPRegularCpuMonitor.FInitialize();
				}
				else
				{
					SPRegularCpuMonitor.InitializeConfigSettings();
					if (SPRegularCpuMonitor.s_cmsPoll < 0)
					{
						SPRegularCpuMonitor.Uninitialize();
					}
					else
					{
						SPRegularCpuMonitor.s_cpuTimer.Change(SPRegularCpuMonitor.s_cmsPoll, SPRegularCpuMonitor.s_cmsPoll);
					}
					flag = true;
				}
				if (flag)
				{
					ULS.SendTraceTag(2122328U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Updated Regular CPU Timer: poll frequency {0} ms, spike length {1} seconds", new object[]
					{
						SPRegularCpuMonitor.s_cmsPoll,
						SPRegularCpuMonitor.s_csCpuSpikeLengthCritical
					});
				}
			}
			return flag;
		}

		// Token: 0x0400D677 RID: 54903
		private const int c_cpuSpike = 95;

		// Token: 0x0400D678 RID: 54904
		private const int c_cpuHigh = 90;

		// Token: 0x0400D679 RID: 54905
		private const int c_cpuSomewhatHigh = 60;

		// Token: 0x0400D67A RID: 54906
		private static SPPerformanceCounter s_cpuMon;

		// Token: 0x0400D67B RID: 54907
		private static Timer s_cpuTimer;

		// Token: 0x0400D67C RID: 54908
		private static object s_initLock = new object();

		// Token: 0x0400D67D RID: 54909
		private static DateTime s_dtLastCall;

		// Token: 0x0400D67E RID: 54910
		private static DateTime s_dtLastSpikeReport;

		// Token: 0x0400D67F RID: 54911
		private static DateTime s_dtSpikeStart;

		// Token: 0x0400D680 RID: 54912
		private static int s_cmsPoll;

		// Token: 0x0400D681 RID: 54913
		private static int s_csCpuSpikeLengthCritical;
	}
}
