using System;
using System.Threading;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class MemoryManager : ResourceManager
{
	private const int UseDefaultMaxSize = -1;

	private const int TotalOperationCount = 100;

	private const int CatastrophicErrorCount = 50;

	private long m_defaultMaxSize;

	private FailureQualityAssurance m_failureAssurance;

	private SpinLock m_memorySizeLock = default(SpinLock);

	private long m_memorySize;

	private long m_memorySizeUpdateTimeStamp;

	private IntPtr m_processHandle = IntPtr.Zero;

	internal override bool CachingEnabled => AccessServerSettings.MemoryCacheThreshold > 0;

	internal override long MaxSize
	{
		get
		{
			long num = ApplicationHost.SessionHost.Settings.MaxPrivateBytes;
			if (num == -1)
			{
				return m_defaultMaxSize;
			}
			return num * 1048576;
		}
	}

	internal override double MaxUnusedRatio => (double)AccessServerSettings.MemoryCacheThreshold * 0.01;

	internal override long CurrentSize
	{
		get
		{
			bool lockTaken = false;
			if (m_memorySizeUpdateTimeStamp > DateTime.Now.Ticks - 10000000)
			{
				return m_memorySize;
			}
			m_memorySizeLock.TryEnter(ref lockTaken);
			if (lockTaken)
			{
				try
				{
					m_memorySizeUpdateTimeStamp = DateTime.Now.Ticks;
					m_memorySize = SafeNativeMethods.GetCurrentProcessPrivateMemorySize(m_processHandle);
					m_memorySizeUpdateTimeStamp = DateTime.Now.Ticks;
				}
				catch (OutOfMemoryException)
				{
					m_memorySize = long.MaxValue;
				}
				finally
				{
					m_memorySizeLock.Exit();
				}
			}
			return m_memorySize;
		}
	}

	internal override TimeSpan MaxUnusedObjectAge
	{
		get
		{
			int maxUnusedObjectAge = AccessServerSettings.EcsSettings.MaxUnusedObjectAge;
			if (maxUnusedObjectAge == -1)
			{
				return TimeSpan.MaxValue;
			}
			return TimeSpan.FromMinutes(maxUnusedObjectAge);
		}
	}

	internal MemoryManager()
	{
		SafeNativeMethods.MEMORYSTATUSEX buffer = new SafeNativeMethods.MEMORYSTATUSEX(0, 0L, 0L, 0L, 0L, 0L, 0L, 0L);
		SafeNativeMethods.GlobalMemoryStatusEx(ref buffer);
		m_defaultMaxSize = buffer.m_totalPhysical / 2;
		m_failureAssurance = new FailureQualityAssurance(50, 100, "MemoryManager failed cleanup too many times.", "MemoryManager");
		m_processHandle = SafeNativeMethods.GetCurrentProcess();
	}

	internal override TimeSpan PerformCleanup()
	{
		try
		{
			TimeSpan result = base.PerformCleanup();
			m_failureAssurance.Success();
			return result;
		}
		catch (Exception e)
		{
			if (ExceptionHelper.IsUnrecoverable(e))
			{
				throw;
			}
			m_failureAssurance.Fail(e);
			throw;
		}
	}

	protected override void UpdatePerformanceCounter()
	{
		long currentUnusedSize = base.UnusedItemManager.CurrentUnusedSize;
		ULS.SendTraceTag(78615u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MemoryManager.UpdatePerformanceCounter: CurrentUnusedSize:{0}", currentUnusedSize);
		PerfCounter.Set(PerfCounter.PerfCounterId.EsEcsCurrentSizeOfMemoryCache, currentUnusedSize);
	}

	protected override void NotifyEvictionHasOccurred(bool outOfResources)
	{
		if (outOfResources)
		{
			SQM.DpIncrementOne(SQMDP.DATAID_EXCELSERVER_UIM_EVICTIONS_MEMFAIL);
		}
		else
		{
			SQM.DpIncrementOne(SQMDP.DATAID_EXCELSERVER_UIM_ALMOST_ALL_EVICTED);
		}
	}

	protected override void NotifyAvailableResourcesStateChanged(bool hasAvailableResources)
	{
		if (!hasAvailableResources)
		{
			SQM.DpIncrementOne(SQMDP.DATAID_EXCELSERVER_PRIVATE_BYTES_EXCEEDED);
		}
	}
}
