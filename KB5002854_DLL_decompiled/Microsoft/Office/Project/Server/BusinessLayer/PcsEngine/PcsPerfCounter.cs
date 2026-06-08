using System;
using System.Diagnostics;
using System.Linq;
using System.Management;
using Microsoft.Office.Project.Server.BusinessLayer.Perfmon;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal sealed class PcsPerfCounter : DisposeBase
{
	private const int m_wakeupTime = 60000;

	private PcsPeriodicTask m_wakeThreadTimer;

	private readonly CalcServiceManager m_calcSvcManager;

	private PcsTaskWorker m_SampleDataTask;

	private static ulong s_SytemTotalMemory = 0uL;

	private static bool s_IsMemoryCollected = false;

	private static PerfmonTimerCountWindow timerCounters = new PerfmonTimerCountWindow(new PCID[2]
	{
		PCID.PcsUsage_NumberOf_UserInactivityReached,
		PCID.PcsUsage_NumberOf_UserInactivityRecoveries
	}, 60);

	internal PcsPerfCounter(CalcServiceManager calcSvcManager)
	{
		if (calcSvcManager == null)
		{
			throw new ArgumentNullException("calcSvcManager");
		}
		m_calcSvcManager = calcSvcManager;
		if (!s_IsMemoryCollected)
		{
			string queryString = "SELECT Capacity FROM Win32_PhysicalMemory";
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(queryString);
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				s_SytemTotalMemory += System.Convert.ToUInt64(item.Properties["Capacity"].Value);
			}
			if (s_SytemTotalMemory == 0)
			{
				ULS.SendTraceTag(38135965u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Unable to retrieve system memory from Win32_PhysicalMemory management object, trying to retrieve from Win32_ComputerSystem");
				queryString = "Select TotalPhysicalMemory from Win32_ComputerSystem";
				managementObjectSearcher = new ManagementObjectSearcher(queryString);
				ManagementObject managementObject2 = managementObjectSearcher.Get().OfType<ManagementObject>().FirstOrDefault();
				s_SytemTotalMemory = System.Convert.ToUInt64(managementObject2.Properties["TotalPhysicalMemory"].Value);
				if (s_SytemTotalMemory == 0)
				{
					ULS.SendTraceTag(38135966u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Unable to retrieve system memory");
				}
			}
			s_IsMemoryCollected = true;
		}
		m_SampleDataTask = new PcsTaskWorker(EnsureSampleDataTask);
		m_wakeThreadTimer = new PcsPeriodicTask("PcsPerfCounter:EnsurePerfCounters", EnsurePerfCounters, TimeSpan.FromMilliseconds(m_calcSvcManager.PcsOptions.PerformanceCounterRefreshPeriodMillis), fStartImmediately: false);
	}

	public void IncrementUserInactivity()
	{
		timerCounters.UpdateValue(PCID.PcsUsage_NumberOf_UserInactivityReached, 1);
	}

	public void IncrementUserInactivityRecovery()
	{
		timerCounters.UpdateValue(PCID.PcsUsage_NumberOf_UserInactivityRecoveries, 1);
	}

	public void EnsurePerfCounters()
	{
		m_SampleDataTask.OnEvent();
	}

	private void EnsureSampleDataTask()
	{
		try
		{
			string schedulingEngineProcessName = m_calcSvcManager.PcsOptions.SchedulingEngineProcessName;
			Process[] processesByName = Process.GetProcessesByName(schedulingEngineProcessName);
			int num = processesByName.Count();
			long num2 = 0L;
			long num3 = 0L;
			Process[] array = processesByName;
			foreach (Process process in array)
			{
				num2 += process.PrivateMemorySize64;
				num3 += process.PeakWorkingSet64;
			}
			ULS.PerfmonSet(PCID.PcsUsage_AvgMemory_UsedPerWorker, (int)((num > 0) ? (num2 / ((long)num * 1024L)) : 0));
			ULS.PerfmonSet(PCID.PcsUsage_AvgPeakMemory_UsedPerWorker, (int)((num > 0) ? (num3 / ((long)num * 1024L)) : 0));
			ULS.PerfmonSet(PCID.PcsUsage_PctMemory_UsedforWorkers, (int)((s_SytemTotalMemory != 0) ? (num2 * 100 / (long)s_SytemTotalMemory) : 0));
			ULS.PerfmonSet(PCID.PcsUsage_PctPeakMemory_UsedforWorkers, (int)((s_SytemTotalMemory != 0) ? (num3 * 100 / (long)s_SytemTotalMemory) : 0));
			ULS.PerfmonSet(PCID.PcsUsage_Workers_Loaded, m_calcSvcManager.AppPool.TotalWorkerCount);
			timerCounters.UpdateCounters();
		}
		catch (PlatformNotSupportedException ex)
		{
			ULS.SendTraceTag(1422107u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Encountered an system Error while updating perf counter error={0}", ex);
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(4573332u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Encountered an Unauthorized Access Exception while updating perf counter error = {0}", ex2);
		}
	}

	protected sealed override void DisposeManaged()
	{
		DisposeBase.DisposeMember(ref m_wakeThreadTimer);
		DisposeBase.DisposeMember(ref m_SampleDataTask);
	}

	protected sealed override void DisposeUnmanaged()
	{
	}
}
