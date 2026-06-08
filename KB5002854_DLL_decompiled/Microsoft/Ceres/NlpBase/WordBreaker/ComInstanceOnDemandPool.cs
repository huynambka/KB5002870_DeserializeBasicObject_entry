using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

internal class ComInstanceOnDemandPool<TInterface> where TInterface : class
{
	private const int NumberofInstancesToReload = 5;

	private const int MaxInitErrors = 2;

	private const int MilliSecondsToWaitBeforeRetryOfFailedLoading = 1000;

	internal static readonly string ComponentName = typeof(ComInstanceOnDemandPool<>).FullName;

	private Stopwatch timeOutGuard;

	private readonly Queue<TInterface> readyQueue = new Queue<TInterface>();

	internal string Location { get; set; }

	internal string InterfaceName => Configuration.InterfaceName;

	internal IComResource<TInterface> Configuration { get; private set; }

	internal bool InitializationFailed { get; private set; }

	internal int TotalInits { get; private set; }

	internal int TotalFailedInits { get; private set; }

	internal int NumberOfAvailableInstances => readyQueue.Count;

	internal int NumberOfExistingInstances => TotalInits - TotalFailedInits;

	internal ComInstanceOnDemandPool(IComResource<TInterface> config)
	{
		Configuration = config;
	}

	internal TInterface Get()
	{
		if (InitializationFailed)
		{
			long elapsedMilliseconds = timeOutGuard.ElapsedMilliseconds;
			if (elapsedMilliseconds < 1000)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15))
				{
					ULS.SendTraceTag(4072786u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15, "{0}: Request for {1} denied since the last, failed initialization of this interface was only {2} ms ago (timeout is {3} ms).", new object[4] { ComponentName, InterfaceName, elapsedMilliseconds, 1000 });
				}
				return null;
			}
			InitializationFailed = false;
			timeOutGuard.Stop();
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15))
			{
				ULS.SendTraceTag(4072787u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15, "{0}: Request for {1}, which failed to load/init {2} ms ago will be retried now.", new object[3] { ComponentName, InterfaceName, elapsedMilliseconds });
			}
		}
		lock (readyQueue)
		{
			if (readyQueue.Count == 0)
			{
				LoadAndInitializeInstances(5);
			}
			if (readyQueue.Count == 0)
			{
				InitializationFailed = true;
				timeOutGuard = Stopwatch.StartNew();
				ULS.SendTraceTag(2220113u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)10, "{0}: Could not load {1}. Re-try at next request but not before {2} ms from now.", new object[3] { ComponentName, InterfaceName, 1000 });
				return null;
			}
			return readyQueue.Dequeue();
		}
	}

	internal void Return(TInterface instance)
	{
		lock (readyQueue)
		{
			readyQueue.Enqueue(instance);
		}
	}

	protected virtual void LoadAndInitializeInstances(int howMany)
	{
		int num = 0;
		while (readyQueue.Count < howMany && num < 2)
		{
			try
			{
				TotalInits++;
				TInterface val = Configuration.Load(Location);
				Configuration.Init(val);
				readyQueue.Enqueue(val);
				num = 0;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2220114u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15, ComponentName + ": Failed to load {0}. Will try {1} more time(s).\nException: {2},\nBase Exception: {3}", new object[4]
				{
					InterfaceName,
					2 - num,
					ex.Message,
					ex.GetBaseException()
				});
				num++;
				TotalFailedInits++;
			}
		}
		if (readyQueue.Count == 0)
		{
			LoadAndInitializeFailed();
		}
		else
		{
			LoadAndInitializeSucceeded(num);
		}
	}

	protected virtual void LoadAndInitializeFailed()
	{
	}

	protected virtual void LoadAndInitializeSucceeded(int numberOrFailures)
	{
	}
}
