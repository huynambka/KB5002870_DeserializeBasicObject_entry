using System;
using System.Diagnostics;
using Microsoft.Office.Access.Services.BackgroundTasks;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal abstract class ResourceManager
{
	protected const long NoSizeLimit = -1L;

	private const int StaleCleanupFactor = 10;

	private const int UsageUpdateIntervalMinutes = 1;

	private ExcelServerApp m_app;

	private UnusedItemManager m_unusedItemManager;

	private string m_nameForTrace;

	private TimeSpan m_periodicCleanupInterval;

	private TimeSpan m_stalePeriodicCleanupInterval;

	private TimeStamp m_lastEvictionTime;

	private bool m_hasAvailableResources = true;

	private bool m_notifiedOutOfResources;

	private bool m_notifiedUnusedItemManagerInBadState;

	private long m_wantedSize;

	private Process m_currProcess;

	private TimeSpan m_lastUserProcessorTime;

	internal abstract bool CachingEnabled { get; }

	internal abstract long MaxSize { get; }

	internal abstract double MaxUnusedRatio { get; }

	internal abstract long CurrentSize { get; }

	internal abstract TimeSpan MaxUnusedObjectAge { get; }

	internal TimeSpan StalePeriodicCleanupInterval
	{
		get
		{
			return m_stalePeriodicCleanupInterval;
		}
		set
		{
			m_stalePeriodicCleanupInterval = value;
		}
	}

	protected UnusedItemManager UnusedItemManager => m_unusedItemManager;

	protected ExcelServerApp App => m_app;

	internal ResourceManager()
	{
	}

	internal void Init(ExcelServerApp app, UnusedItemManager unusedItemManager, string nameForTrace, int periodicCleanupInterval, TaskModel model)
	{
		m_app = app;
		m_unusedItemManager = unusedItemManager;
		m_nameForTrace = nameForTrace;
		m_periodicCleanupInterval = TimeSpan.FromMilliseconds(periodicCleanupInterval);
		m_stalePeriodicCleanupInterval = TimeSpan.FromMilliseconds(periodicCleanupInterval * 10);
		m_lastEvictionTime = new TimeStamp();
		m_lastEvictionTime.Stamp();
		m_currProcess = Process.GetCurrentProcess();
		m_lastUserProcessorTime = m_currProcess.UserProcessorTime;
		m_app.BackgroundTaskManager.RegisterTask(nameForTrace + ".PerformCleanup", PerformCleanup, model);
		m_app.BackgroundTaskManager.RegisterTask(nameForTrace + ".LogResourceUsage", LogResourceUsage, model);
	}

	internal bool HasAvailableResources()
	{
		CheckAvailableResources();
		return m_hasAvailableResources;
	}

	internal virtual TimeSpan PerformCleanup()
	{
		long maxSize = MaxSize;
		long currentSize = CurrentSize;
		long currentUnusedSize = m_unusedItemManager.CurrentUnusedSize;
		ULS.SendTraceTag(78664u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ResourceManager.PerformCleanup: {0}: CurrentSize={1}.", m_nameForTrace, currentSize);
		if (!CachingEnabled)
		{
			EvictUnusedItems(UnusedItemManager.EvictionMode.EvictAll, 0L);
		}
		else if (m_notifiedUnusedItemManagerInBadState)
		{
			EvictUnusedItems(UnusedItemManager.EvictionMode.EvictAll, 0L);
			m_notifiedUnusedItemManagerInBadState = false;
		}
		else if (m_notifiedOutOfResources)
		{
			ULS.SendTraceTag(78665u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ResourceManager.PerformCleanup: {0}: Notified about a failed allocation. Forcing unused items eviction.", m_nameForTrace);
			if (currentUnusedSize > 0)
			{
				try
				{
					EvictUnusedItems(UnusedItemManager.EvictionMode.EvictSome, currentSize);
					NotifyEvictionHasOccurred(outOfResources: true);
				}
				finally
				{
					m_notifiedOutOfResources = false;
				}
			}
			else
			{
				ULS.SendTraceTag(78666u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ResourceManager.PerformCleanup: {0}: No unused items exist to evict forcefully.", m_nameForTrace);
				m_notifiedOutOfResources = false;
			}
		}
		else
		{
			if (maxSize != -1)
			{
				m_wantedSize = (long)(MaxUnusedRatio * (double)maxSize);
				if (currentSize > m_wantedSize && currentUnusedSize > 0)
				{
					EvictUnusedItems(UnusedItemManager.EvictionMode.AskResourceManagerHowMuchToEvict, currentSize);
					NotifyEvictionHasOccurred(outOfResources: false);
				}
				CheckAvailableResources();
			}
			if (m_lastEvictionTime.HasExpired((int)m_stalePeriodicCleanupInterval.TotalSeconds))
			{
				EvictUnusedItems(UnusedItemManager.EvictionMode.EvictStale, currentSize);
			}
		}
		UpdatePerformanceCounter();
		return m_periodicCleanupInterval;
	}

	[PreJit]
	internal void NotifyOutOfResources()
	{
		ULS.SendTraceTag(78667u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ResourceManager.NotifyOutOfResources: {0} was notified of a failed allocation.", m_nameForTrace);
		m_notifiedOutOfResources = true;
	}

	internal void NotifyUnusedItemManagerInBadState()
	{
		m_notifiedUnusedItemManagerInBadState = true;
		HelperMethods.SendWatsonOnInvalidAssertionTag(0u, UlsInformation.CalculationServer, assertion: false, "UnusedItemManager got into a bad state. Going to reset it in the next cleanup check.");
	}

	internal bool HaveEvictedEnoughResources()
	{
		return CurrentSize < m_wantedSize;
	}

	protected abstract void UpdatePerformanceCounter();

	protected virtual void NotifyEvictionHasOccurred(bool outOfResources)
	{
	}

	protected virtual void NotifyAvailableResourcesStateChanged(bool hasAvailableResources)
	{
	}

	private void CheckAvailableResources()
	{
		if (CurrentSize < MaxSize)
		{
			if (!m_hasAvailableResources)
			{
				m_hasAvailableResources = true;
				ULS.SendTraceTag(78668u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ResourceManager.CheckAvailableResources: {0}: Resources are available again. (Current = {1} Mb, Max = {2} Mb)", m_nameForTrace, CurrentSize / 1048576, MaxSize / 1048576);
			}
		}
		else if (m_hasAvailableResources)
		{
			m_hasAvailableResources = false;
			NotifyAvailableResourcesStateChanged(hasAvailableResources: false);
			ULS.SendTraceTag(78669u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ResourceManager.CheckAvailableResources: {0}: No available resources. (Current = {1} Mb, Max = {2} Mb)", m_nameForTrace, CurrentSize / 1048576, MaxSize / 1048576);
		}
	}

	private void EvictUnusedItems(UnusedItemManager.EvictionMode evictionMode, long currentSize)
	{
		bool cachingEnabled = CachingEnabled;
		if (cachingEnabled)
		{
			ULS.SendTraceTag(78670u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ResourceManager.EvictUnusedItems: {0}: Going to evict unused items. CurrentSize: {1}.", m_nameForTrace, currentSize);
		}
		m_unusedItemManager.Evict(evictionMode);
		if (cachingEnabled)
		{
			long currentSize2 = CurrentSize;
			ULS.SendTraceTag(78671u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ResourceManager.EvictUnusedItems: {0}: After unused items eviction. CurrentSize: {1}  Diff:{2}.", m_nameForTrace, currentSize2, currentSize2 - currentSize);
		}
		m_lastEvictionTime.Stamp();
	}

	private TimeSpan LogResourceUsage()
	{
		double num = (double)(m_currProcess.UserProcessorTime.Ticks - m_lastUserProcessorTime.Ticks) / (double)TimeSpan.FromMinutes(1.0).Ticks * 100.0;
		m_lastUserProcessorTime = m_currProcess.UserProcessorTime;
		ULS.PerfmonSet(PCID.AsAdsMaxMemUsage, CurrentSize);
		ULS.PerfmonSet(PCID.AsAdsMaxCPUUsage, (long)num);
		return TimeSpan.FromMinutes(1.0);
	}
}
