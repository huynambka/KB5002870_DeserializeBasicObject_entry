using System;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class SPRegularCpuMonitor
{
	private const int c_cpuSpike = 95;

	private const int c_cpuHigh = 90;

	private const int c_cpuSomewhatHigh = 60;

	private static SPPerformanceCounter s_cpuMon;

	private static Timer s_cpuTimer;

	private static object s_initLock = new object();

	private static DateTime s_dtLastCall;

	private static DateTime s_dtLastSpikeReport;

	private static DateTime s_dtSpikeStart;

	private static int s_cmsPoll;

	private static int s_csCpuSpikeLengthCritical;

	private static void InitializeConfigSettings()
	{
		int defaultValue = -1;
		int defaultValue2 = int.MaxValue;
		SPServer local = SPServer.Local;
		SPTimerServiceInstance sPTimerServiceInstance = ((local == null) ? null : local.ServiceInstances.GetValue<SPTimerServiceInstance>());
		if (sPTimerServiceInstance != null && !sPTimerServiceInstance.AllowServiceJobs)
		{
			defaultValue = 1000;
			defaultValue2 = 15;
		}
		s_cmsPoll = SPMemoryInspector.GetServerProperty("CPU_Poll_Interval", defaultValue);
		s_csCpuSpikeLengthCritical = SPMemoryInspector.GetServerProperty("CPU_Poll_Critical_Spike_Length", defaultValue2);
		ULS.SendTraceTag(2122317u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Regular CPU Timer settings: poll frequency {0} ms, spike length {1} seconds", s_cmsPoll, s_csCpuSpikeLengthCritical);
	}

	private static void InitializePerfCounter()
	{
		s_cpuMon = new SPPerformanceCounter("Processor", "% Processor Time", "_Total", SPServer.Local.Name);
		ULS.SendTraceTag(2122318u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Perf counter created; Getting ready to call NextValue()");
		s_cpuMon.NextValue();
		s_dtLastCall = DateTime.UtcNow;
		s_dtSpikeStart = DateTime.MaxValue;
	}

	private static void InitializeTimer()
	{
		TimerCallback callback = OnRegularCpuTimerEvent;
		s_cpuTimer = new Timer(callback, null, 10000, s_cmsPoll);
		ULS.SendTraceTag(2122319u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Created CpuTimer successfully");
	}

	private static bool FInitialize()
	{
		bool result = true;
		try
		{
			s_dtLastCall = (s_dtSpikeStart = DateTime.UtcNow);
			InitializeConfigSettings();
			if (s_cmsPoll < 0)
			{
				return true;
			}
			InitializePerfCounter();
			InitializeTimer();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2122320u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Failed to initialize CpuRegularMonitor due to exception: {0}", ex.Message);
			Uninitialize();
			result = false;
		}
		return result;
	}

	private static void Uninitialize()
	{
		if (s_cpuTimer != null)
		{
			s_cpuTimer.Dispose();
			s_cpuTimer = null;
		}
		if (s_cpuMon != null)
		{
			s_cpuMon.Dispose();
			s_cpuMon = null;
		}
	}

	private static void OnRegularCpuTimerEvent(object obj)
	{
		CpuMonitorProcCore();
	}

	private static void CpuMonitorProcCore()
	{
		try
		{
			float num = s_cpuMon.NextValue();
			DateTime utcNow = DateTime.UtcNow;
			if (num >= 95f)
			{
				if (s_dtSpikeStart == DateTime.MaxValue)
				{
					s_dtSpikeStart = (s_dtLastSpikeReport = s_dtLastCall);
				}
				if ((utcNow - s_dtLastSpikeReport).TotalSeconds > (double)s_csCpuSpikeLengthCritical)
				{
					s_dtLastSpikeReport = utcNow;
					ULS.SendTraceTag(2122321u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Monitorable, "CPU Spike since {0:HH:mm:ss.ff}", s_dtSpikeStart);
				}
				else
				{
					ULS.SendTraceTag(2122322u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "CPU Spike since {0:HH:mm:ss.ff}", s_dtSpikeStart);
				}
			}
			else
			{
				if (s_dtSpikeStart != DateTime.MaxValue)
				{
					ULS.SendTraceTag(2122323u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "CPU Spike from {0:HH:mm:ss.ff} to {1:HH:mm:ss.ff}", s_dtSpikeStart, s_dtLastCall);
					ULSEvent.eventCPUSpike.Send(s_dtSpikeStart, s_dtLastCall);
					s_dtSpikeStart = DateTime.MaxValue;
				}
				if (num >= 90f)
				{
					ULS.SendTraceTag(2122324u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "High CPU Usage: {0} since {1:HH:mm:ss.ff}", (int)num, s_dtLastCall);
				}
				else if (num >= 60f)
				{
					ULS.SendTraceTag(2122325u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Somewhat high CPU Usage: {0} since {1:HH:mm:ss.ff}", (int)num, s_dtLastCall);
				}
				else
				{
					ULS.SendTraceTag(2122326u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "CPU Usage: {0} since {1:HH:mm:ss.ff}", (int)num, s_dtLastCall);
				}
			}
			s_dtLastCall = utcNow;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2122327u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Exception in CpuMonitorProc: {0}", ex.Message);
		}
	}

	public static bool FUpdateConfig()
	{
		bool flag = true;
		lock (s_initLock)
		{
			if (s_cpuTimer == null)
			{
				flag = FInitialize();
			}
			else
			{
				InitializeConfigSettings();
				if (s_cmsPoll < 0)
				{
					Uninitialize();
				}
				else
				{
					s_cpuTimer.Change(s_cmsPoll, s_cmsPoll);
				}
				flag = true;
			}
			if (flag)
			{
				ULS.SendTraceTag(2122328u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Updated Regular CPU Timer: poll frequency {0} ms, spike length {1} seconds", s_cmsPoll, s_csCpuSpikeLengthCritical);
			}
		}
		return flag;
	}
}
