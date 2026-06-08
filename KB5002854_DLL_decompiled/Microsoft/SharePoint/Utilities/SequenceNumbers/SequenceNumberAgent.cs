using System;
using System.Threading;
using System.Timers;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers;

internal abstract class SequenceNumberAgent
{
	private static readonly TimeSpan DefaultSequencePersistenceInterval = new TimeSpan(0, 0, 1);

	private static readonly TimeSpan MinimumInitializationAttemptInterval = new TimeSpan(0, 0, 5);

	private static readonly TimeSpan MaximumStopTimeOut = new TimeSpan(0, 0, 5);

	private SequenceNumberCore core;

	private ManualResetEventSlim successfulInitializationEvent;

	private bool componentsInitialized;

	private bool isSynchronousAgent;

	private DateTime lastInitializationAttempt;

	private DateTime lastUpdate;

	private System.Threading.Timer sequencePersistenceTimer;

	private object sequencePersistenceTimerInstantiationLock = new object();

	private object sequencePersistenceTimerExecutionLock = new object();

	private bool shouldStop;

	private ManualResetEventSlim stopEvent;

	protected virtual TimeSpan SequencePersistenceInterval => DefaultSequencePersistenceInterval;

	internal bool IsRunning { get; private set; }

	protected SequenceNumberAgent(ISequenceDataReaderWriter sequenceDataReaderWriter, bool persistSynchronously)
	{
		core = new SequenceNumberCore(sequenceDataReaderWriter);
		isSynchronousAgent = persistSynchronously;
	}

	internal void AutoRetryStart(TimeSpan retryInterval)
	{
		System.Timers.Timer timer = new System.Timers.Timer(retryInterval.TotalMilliseconds);
		timer.AutoReset = false;
		System.Timers.Timer timer2 = timer;
		timer2.Elapsed += AutoRetryStartEventHandler;
		timer2.Start();
	}

	internal virtual int GetNextSequenceNumber(DateTime timestamp)
	{
		if (IsRunning || isSynchronousAgent)
		{
			return core.GetNextSequenceNumber(timestamp, isSynchronousAgent);
		}
		return -1;
	}

	internal int GetSequenceCount(DateTime timestamp)
	{
		if (!IsRunning)
		{
			return -1;
		}
		return core.GetSequenceCount(timestamp, isSynchronousAgent);
	}

	protected bool StartAndWaitForInitialization(TimeSpan timeout)
	{
		if (isSynchronousAgent)
		{
			IsRunning = true;
			return true;
		}
		if (timeout == Timeout.InfiniteTimeSpan)
		{
			ULS.SendTraceTag(21608098u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "A sequence number agent was not started due to infinite timeout value.");
			return false;
		}
		using (successfulInitializationEvent = new ManualResetEventSlim(initialState: false))
		{
			Start();
			return successfulInitializationEvent.Wait(timeout);
		}
	}

	protected bool StopAndWait(TimeSpan timeout)
	{
		if (isSynchronousAgent || !IsRunning)
		{
			return true;
		}
		if (TimeSpan.Compare(timeout, MaximumStopTimeOut) == 1 || timeout == Timeout.InfiniteTimeSpan)
		{
			ULS.SendTraceTag(21608099u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "An attempt at stopping the sequence number agent with a timeout above a {0} second threshold has been limited to a {0} second timeout from {1} seconds.", MaximumStopTimeOut, timeout);
			timeout = MaximumStopTimeOut;
		}
		lock (sequencePersistenceTimerInstantiationLock)
		{
			if (IsRunning)
			{
				shouldStop = true;
				Thread.MemoryBarrier();
				if (stopEvent.Wait(timeout))
				{
					IsRunning = false;
					sequencePersistenceTimer.Dispose();
					stopEvent.Dispose();
					shouldStop = false;
					ULS.SendTraceTag(21608128u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "The sequence number agent was stopped.");
					return true;
				}
				return false;
			}
			return true;
		}
	}

	private void AutoRetryStartEventHandler(object sender, ElapsedEventArgs args)
	{
		System.Timers.Timer timer = (System.Timers.Timer)sender;
		if (IsRunning || StartAndWaitForInitialization(TimeSpan.Zero))
		{
			try
			{
				timer.Stop();
				timer.Dispose();
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23961728u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to dispose of the SequenceNumberAgent auto retry initialization timer with exception: {0}", ex.ToString());
				return;
			}
		}
		ULS.SendTraceTag(23961729u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Failed to start sequence number agent! Trying again in {0} milliseconds...", timer.Interval);
		timer.Start();
	}

	private void Start()
	{
		if (SequencePersistenceInterval.CompareTo(TimeSpan.Zero) <= 0)
		{
			ULS.SendTraceTag(21608097u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "The sequence number agent was not started because the sequence persistence interval is zero or negative. The interval was: {0}", SequencePersistenceInterval);
			return;
		}
		lock (sequencePersistenceTimerInstantiationLock)
		{
			if (IsRunning)
			{
				return;
			}
			if (stopEvent != null)
			{
				stopEvent.Dispose();
			}
			stopEvent = new ManualResetEventSlim(initialState: false);
			InitializeAgentComponents();
			sequencePersistenceTimer = new System.Threading.Timer(delegate
			{
				Thread.MemoryBarrier();
				if (shouldStop)
				{
					stopEvent.Set();
					return;
				}
				UpdatePersistedSequenceCount();
				try
				{
					sequencePersistenceTimer.Change(SequencePersistenceInterval, Timeout.InfiniteTimeSpan);
				}
				catch (ObjectDisposedException)
				{
				}
			}, null, TimeSpan.Zero, Timeout.InfiniteTimeSpan);
			IsRunning = true;
		}
	}

	private void InitializeAgentComponents()
	{
		if (!componentsInitialized && DateTime.UtcNow.Subtract(lastInitializationAttempt) > MinimumInitializationAttemptInterval && !TryInitializeSequenceNumberAgent())
		{
			ULS.SendTraceTag(21608133u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "Unable to initialize sequence number agent.");
		}
	}

	private bool TryInitializeSequenceNumberAgent()
	{
		if (!core.IsInitialized && !core.Reinitialize())
		{
			return false;
		}
		lastInitializationAttempt = DateTime.UtcNow;
		componentsInitialized = true;
		if (successfulInitializationEvent != null)
		{
			try
			{
				successfulInitializationEvent.Set();
			}
			catch (ObjectDisposedException)
			{
				ULS.SendTraceTag(21608132u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SequenceNumberAgent initialization did not complete before its success-signalling object was disposed.");
			}
		}
		return true;
	}

	private void UpdatePersistedSequenceCount()
	{
		InitializeAgentComponents();
		core.PersistCurrentValue();
		lastUpdate = DateTime.UtcNow;
	}
}
