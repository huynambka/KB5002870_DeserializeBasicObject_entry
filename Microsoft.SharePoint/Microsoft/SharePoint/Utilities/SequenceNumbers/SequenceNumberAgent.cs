using System;
using System.Threading;
using System.Timers;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers
{
	// Token: 0x02002008 RID: 8200
	internal abstract class SequenceNumberAgent
	{
		// Token: 0x06014391 RID: 82833 RVA: 0x007D2302 File Offset: 0x007D0502
		protected SequenceNumberAgent(ISequenceDataReaderWriter sequenceDataReaderWriter, bool persistSynchronously)
		{
			this.core = new SequenceNumberCore(sequenceDataReaderWriter);
			this.isSynchronousAgent = persistSynchronously;
		}

		// Token: 0x17006144 RID: 24900
		// (get) Token: 0x06014392 RID: 82834 RVA: 0x007D2333 File Offset: 0x007D0533
		protected virtual TimeSpan SequencePersistenceInterval
		{
			get
			{
				return SequenceNumberAgent.DefaultSequencePersistenceInterval;
			}
		}

		// Token: 0x17006145 RID: 24901
		// (get) Token: 0x06014393 RID: 82835 RVA: 0x007D233A File Offset: 0x007D053A
		// (set) Token: 0x06014394 RID: 82836 RVA: 0x007D2342 File Offset: 0x007D0542
		internal bool IsRunning { get; private set; }

		// Token: 0x06014395 RID: 82837 RVA: 0x007D234C File Offset: 0x007D054C
		internal void AutoRetryStart(TimeSpan retryInterval)
		{
			global::System.Timers.Timer timer = new global::System.Timers.Timer(retryInterval.TotalMilliseconds)
			{
				AutoReset = false
			};
			timer.Elapsed += this.AutoRetryStartEventHandler;
			timer.Start();
		}

		// Token: 0x06014396 RID: 82838 RVA: 0x007D2387 File Offset: 0x007D0587
		internal virtual int GetNextSequenceNumber(DateTime timestamp)
		{
			if (this.IsRunning || this.isSynchronousAgent)
			{
				return this.core.GetNextSequenceNumber(timestamp, this.isSynchronousAgent);
			}
			return -1;
		}

		// Token: 0x06014397 RID: 82839 RVA: 0x007D23AD File Offset: 0x007D05AD
		internal int GetSequenceCount(DateTime timestamp)
		{
			if (!this.IsRunning)
			{
				return -1;
			}
			return this.core.GetSequenceCount(timestamp, this.isSynchronousAgent);
		}

		// Token: 0x06014398 RID: 82840 RVA: 0x007D23CC File Offset: 0x007D05CC
		protected bool StartAndWaitForInitialization(TimeSpan timeout)
		{
			if (this.isSynchronousAgent)
			{
				this.IsRunning = true;
				return true;
			}
			if (timeout == Timeout.InfiniteTimeSpan)
			{
				ULS.SendTraceTag(21608098U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "A sequence number agent was not started due to infinite timeout value.");
				return false;
			}
			bool flag;
			using (this.successfulInitializationEvent = new ManualResetEventSlim(false))
			{
				this.Start();
				flag = this.successfulInitializationEvent.Wait(timeout);
			}
			return flag;
		}

		// Token: 0x06014399 RID: 82841 RVA: 0x007D2450 File Offset: 0x007D0650
		protected bool StopAndWait(TimeSpan timeout)
		{
			if (this.isSynchronousAgent || !this.IsRunning)
			{
				return true;
			}
			if (TimeSpan.Compare(timeout, SequenceNumberAgent.MaximumStopTimeOut) == 1 || timeout == Timeout.InfiniteTimeSpan)
			{
				ULS.SendTraceTag(21608099U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "An attempt at stopping the sequence number agent with a timeout above a {0} second threshold has been limited to a {0} second timeout from {1} seconds.", new object[]
				{
					SequenceNumberAgent.MaximumStopTimeOut,
					timeout
				});
				timeout = SequenceNumberAgent.MaximumStopTimeOut;
			}
			bool flag2;
			lock (this.sequencePersistenceTimerInstantiationLock)
			{
				if (this.IsRunning)
				{
					this.shouldStop = true;
					Thread.MemoryBarrier();
					if (this.stopEvent.Wait(timeout))
					{
						this.IsRunning = false;
						this.sequencePersistenceTimer.Dispose();
						this.stopEvent.Dispose();
						this.shouldStop = false;
						ULS.SendTraceTag(21608128U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "The sequence number agent was stopped.");
						flag2 = true;
					}
					else
					{
						flag2 = false;
					}
				}
				else
				{
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x0601439A RID: 82842 RVA: 0x007D255C File Offset: 0x007D075C
		private void AutoRetryStartEventHandler(object sender, ElapsedEventArgs args)
		{
			global::System.Timers.Timer timer = (global::System.Timers.Timer)sender;
			if (!this.IsRunning)
			{
				if (!this.StartAndWaitForInitialization(TimeSpan.Zero))
				{
					goto IL_0054;
				}
			}
			try
			{
				timer.Stop();
				timer.Dispose();
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23961728U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to dispose of the SequenceNumberAgent auto retry initialization timer with exception: {0}", new object[] { ex.ToString() });
				return;
			}
			IL_0054:
			ULS.SendTraceTag(23961729U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Failed to start sequence number agent! Trying again in {0} milliseconds...", new object[] { timer.Interval });
			timer.Start();
		}

		// Token: 0x0601439B RID: 82843 RVA: 0x007D2658 File Offset: 0x007D0858
		private void Start()
		{
			if (this.SequencePersistenceInterval.CompareTo(TimeSpan.Zero) <= 0)
			{
				ULS.SendTraceTag(21608097U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "The sequence number agent was not started because the sequence persistence interval is zero or negative. The interval was: {0}", new object[] { this.SequencePersistenceInterval });
				return;
			}
			lock (this.sequencePersistenceTimerInstantiationLock)
			{
				if (!this.IsRunning)
				{
					if (this.stopEvent != null)
					{
						this.stopEvent.Dispose();
					}
					this.stopEvent = new ManualResetEventSlim(false);
					this.InitializeAgentComponents();
					this.sequencePersistenceTimer = new global::System.Threading.Timer(delegate(object state)
					{
						Thread.MemoryBarrier();
						if (this.shouldStop)
						{
							this.stopEvent.Set();
							return;
						}
						this.UpdatePersistedSequenceCount();
						try
						{
							this.sequencePersistenceTimer.Change(this.SequencePersistenceInterval, Timeout.InfiniteTimeSpan);
						}
						catch (ObjectDisposedException)
						{
						}
					}, null, TimeSpan.Zero, Timeout.InfiniteTimeSpan);
					this.IsRunning = true;
				}
			}
		}

		// Token: 0x0601439C RID: 82844 RVA: 0x007D2734 File Offset: 0x007D0934
		private void InitializeAgentComponents()
		{
			if (!this.componentsInitialized && DateTime.UtcNow.Subtract(this.lastInitializationAttempt) > SequenceNumberAgent.MinimumInitializationAttemptInterval && !this.TryInitializeSequenceNumberAgent())
			{
				ULS.SendTraceTag(21608133U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "Unable to initialize sequence number agent.");
			}
		}

		// Token: 0x0601439D RID: 82845 RVA: 0x007D2788 File Offset: 0x007D0988
		private bool TryInitializeSequenceNumberAgent()
		{
			if (!this.core.IsInitialized && !this.core.Reinitialize())
			{
				return false;
			}
			this.lastInitializationAttempt = DateTime.UtcNow;
			this.componentsInitialized = true;
			if (this.successfulInitializationEvent != null)
			{
				try
				{
					this.successfulInitializationEvent.Set();
				}
				catch (ObjectDisposedException)
				{
					ULS.SendTraceTag(21608132U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SequenceNumberAgent initialization did not complete before its success-signalling object was disposed.");
				}
			}
			return true;
		}

		// Token: 0x0601439E RID: 82846 RVA: 0x007D2804 File Offset: 0x007D0A04
		private void UpdatePersistedSequenceCount()
		{
			this.InitializeAgentComponents();
			this.core.PersistCurrentValue();
			this.lastUpdate = DateTime.UtcNow;
		}

		// Token: 0x0400D3DB RID: 54235
		private static readonly TimeSpan DefaultSequencePersistenceInterval = new TimeSpan(0, 0, 1);

		// Token: 0x0400D3DC RID: 54236
		private static readonly TimeSpan MinimumInitializationAttemptInterval = new TimeSpan(0, 0, 5);

		// Token: 0x0400D3DD RID: 54237
		private static readonly TimeSpan MaximumStopTimeOut = new TimeSpan(0, 0, 5);

		// Token: 0x0400D3DE RID: 54238
		private SequenceNumberCore core;

		// Token: 0x0400D3DF RID: 54239
		private ManualResetEventSlim successfulInitializationEvent;

		// Token: 0x0400D3E0 RID: 54240
		private bool componentsInitialized;

		// Token: 0x0400D3E1 RID: 54241
		private bool isSynchronousAgent;

		// Token: 0x0400D3E2 RID: 54242
		private DateTime lastInitializationAttempt;

		// Token: 0x0400D3E3 RID: 54243
		private DateTime lastUpdate;

		// Token: 0x0400D3E4 RID: 54244
		private global::System.Threading.Timer sequencePersistenceTimer;

		// Token: 0x0400D3E5 RID: 54245
		private object sequencePersistenceTimerInstantiationLock = new object();

		// Token: 0x0400D3E6 RID: 54246
		private object sequencePersistenceTimerExecutionLock = new object();

		// Token: 0x0400D3E7 RID: 54247
		private bool shouldStop;

		// Token: 0x0400D3E8 RID: 54248
		private ManualResetEventSlim stopEvent;
	}
}
