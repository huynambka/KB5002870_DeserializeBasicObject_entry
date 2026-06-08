using System;
using System.Threading;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils.Concurrent.Reactor;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Seeding;

internal sealed class BackupWorker
{
	private interface IBackupRestoreWork
	{
		void DoWork();
	}

	internal sealed class BackupWork : AbstractSeedingWork, IBackupRestoreWork
	{
		private readonly LogContext log;

		private readonly string indexSystemName;

		private readonly BackupWorker worker;

		private readonly ISeedTarget backupTarget;

		private ISnapshot firstPhaseSnapshot;

		private bool firstPhase;

		private bool isProcessingFirst;

		public BackupWork(BackupWorker worker, ISeedTarget backupTarget, string indexSystemName)
		{
			log = LoggingUtils.GetLogger(GetType(), indexSystemName, (string)null);
			this.worker = worker;
			this.backupTarget = backupTarget;
			firstPhase = true;
			this.indexSystemName = indexSystemName;
			isProcessingFirst = false;
		}

		protected override bool IsFirstPhaseProcessed()
		{
			return isProcessingFirst;
		}

		public void DoWork()
		{
			lock (base.StatusLock)
			{
				isProcessingFirst = firstPhase;
				firstPhase = false;
			}
			if (isProcessingFirst)
			{
				DoFirstPhaseWork();
			}
			else
			{
				DoSecondPhaseWork();
			}
		}

		private void DoFirstPhaseWork()
		{
			if (base.ShouldAbort)
			{
				ULS.SendTraceTag(2401433u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Should abort backup job.", new object[0]));
				OnAborted();
				return;
			}
			ULS.SendTraceTag(2401434u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Starting up first phase in BackupWorker", new object[0]));
			OnStarted();
			try
			{
				firstPhaseSnapshot = worker.snapshotSender.FirstPhaseTransfer(worker.source, backupTarget, base.OnUpdateProgress, () => base.ShouldAbort);
				if (firstPhaseSnapshot == null)
				{
					OnAborted();
				}
				else
				{
					OnSuccess();
				}
			}
			catch (SnapshotTransferException failure)
			{
				lock (base.StatusLock)
				{
					UnsafeRelease();
				}
				OnFailure(failure);
			}
		}

		private void DoSecondPhaseWork()
		{
			try
			{
				if (base.ShouldAbort)
				{
					OnAborted();
					return;
				}
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception failure)
			{
				lock (base.StatusLock)
				{
					UnsafeRelease();
				}
				OnFailure(failure);
				return;
			}
			try
			{
				if (!worker.snapshotSender.SecondPhaseTransfer(firstPhaseSnapshot, worker.source, backupTarget, base.OnUpdateProgress, () => base.ShouldAbort))
				{
					ULS.SendTraceTag(2401435u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, base.Log.Format("Aborted second phase in backup job.", new object[0]));
					OnAborted();
					return;
				}
			}
			catch (SnapshotTransferException failure2)
			{
				OnFailure(failure2);
				return;
			}
			OnSuccess();
		}

		public override bool IsBackupRestore()
		{
			return true;
		}

		public bool TryStart()
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Invalid comparison between Unknown and I4
			lock (base.StatusLock)
			{
				if ((int)base.Status.State == 4)
				{
					return false;
				}
				UnsafeOnStarted();
				return true;
			}
		}

		protected override void UnsafeRelease()
		{
			if (firstPhaseSnapshot != null)
			{
				firstPhaseSnapshot.Release();
				firstPhaseSnapshot = null;
			}
		}
	}

	private sealed class RestoreWork : AbstractSeedingWork, IBackupRestoreWork
	{
		private LogContext log;

		private readonly BackupWorker worker;

		private readonly ISeedSource backupSource;

		public RestoreWork(BackupWorker worker, ISeedSource backupSource, string indexSystemName)
		{
			log = LoggingUtils.GetLogger(GetType(), indexSystemName, (string)null);
			this.worker = worker;
			this.backupSource = backupSource;
		}

		public void DoWork()
		{
			if (base.ShouldAbort)
			{
				return;
			}
			OnStarted();
			try
			{
				if (!worker.snapshotSender.SinglePhaseTransfer("SPECIAL:RestoreJob", backupSource, worker.target, base.OnUpdateProgress, () => base.ShouldAbort, null))
				{
					OnAborted();
					return;
				}
			}
			catch (SnapshotTransferException failure)
			{
				OnFailure(failure);
				return;
			}
			OnSuccess();
		}

		public override bool IsBackupRestore()
		{
			return true;
		}
	}

	private readonly LogContext log;

	private readonly ISnapshotSender snapshotSender;

	private readonly IComponentManagerSelf manager;

	private readonly ISeedSource source;

	private readonly ISeedTarget target;

	private readonly IReactor<IBackupRestoreWork> reactor;

	private readonly string indexSystemName;

	public BackupWorker(IComponentManagerSelf manager, ISeedSource source, ISeedTarget target, ISnapshotSender snapshotSender, string indexSystemName)
	{
		this.indexSystemName = indexSystemName;
		log = LoggingUtils.GetLogger(GetType(), indexSystemName, (string)null);
		this.manager = manager;
		this.source = source;
		this.target = target;
		this.snapshotSender = snapshotSender;
		reactor = (IReactor<IBackupRestoreWork>)(object)new Reactor<IBackupRestoreWork>((Action<IBackupRestoreWork>)DoWork, (Action<IBackupRestoreWork, Exception>)ErrorHandler, (IReactorQueue<IBackupRestoreWork>)(object)new FifoReactorQueue<IBackupRestoreWork>(), (IReactorPolicy<IBackupRestoreWork>)(object)new SingleWorkerReactorPolicy<IBackupRestoreWork>());
	}

	public ISeedingWork BeginFirstPhaseBackup(ISeedTarget backupTarget)
	{
		BackupWork backupWork = new BackupWork(this, backupTarget, indexSystemName);
		reactor.RunAsync((IBackupRestoreWork)backupWork);
		return (ISeedingWork)(object)backupWork;
	}

	internal void BeginSecondPhaseBackup(BackupWork work)
	{
		if (work.TryStart())
		{
			reactor.RunAsync((IBackupRestoreWork)work);
		}
	}

	public ISeedingWork BeginRestore(ISeedSource backupSource)
	{
		RestoreWork restoreWork = new RestoreWork(this, backupSource, indexSystemName);
		reactor.RunAsync((IBackupRestoreWork)restoreWork);
		return (ISeedingWork)(object)restoreWork;
	}

	private static void DoWork(IBackupRestoreWork work)
	{
		work.DoWork();
	}

	private void ErrorHandler(IBackupRestoreWork work, Exception e)
	{
		ULS.SendTraceTag(2401432u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.FormatE("Got error while doing backup job (failing component)", e));
		((IComponentManagerCommon)manager).Fail("Got error while doing backup job", e);
	}

	internal bool Abort(TimeSpan timeout)
	{
		return reactor.CloseAbortAndWait(timeout);
	}

	internal bool Wait(TimeSpan timeout)
	{
		return reactor.CloseAndWait(timeout);
	}
}
