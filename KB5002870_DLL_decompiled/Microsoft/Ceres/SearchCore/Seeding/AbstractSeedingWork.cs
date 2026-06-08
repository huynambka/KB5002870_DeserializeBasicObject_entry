using System;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Services.Seeding;

namespace Microsoft.Ceres.SearchCore.Seeding;

internal abstract class AbstractSeedingWork : ISeedingWork
{
	[Serializable]
	protected sealed class JobStatusLock
	{
	}

	private readonly LogContext log = new LogContext(typeof(AbstractSeedingWork));

	private readonly JobStatusLock statusLock = new JobStatusLock();

	private bool shouldAbort;

	private JobStatus status = JobStatus.Queued();

	private FailureCode abortReason;

	protected LogContext Log => log;

	protected JobStatusLock StatusLock => statusLock;

	public bool ShouldAbort
	{
		get
		{
			lock (StatusLock)
			{
				return shouldAbort;
			}
		}
	}

	public JobStatus Status
	{
		get
		{
			lock (StatusLock)
			{
				return status;
			}
		}
	}

	public void Abort(FailureCode reason)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		lock (StatusLock)
		{
			abortReason = reason;
			if ((int)status.State == 0 || (int)status.State == 1)
			{
				shouldAbort = true;
			}
			else if ((int)status.State == 3)
			{
				UnsafeOnAborted();
			}
		}
	}

	public void Wait()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		lock (StatusLock)
		{
			while ((int)status.State == 0 || (int)status.State == 1)
			{
				WorkerMonitor.Wait((object)StatusLock);
			}
		}
	}

	public void Wait(TimeSpan timeout)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		DateTime dateTime = DateTime.UtcNow + timeout;
		lock (StatusLock)
		{
			while ((int)status.State == 0 || (int)status.State == 1)
			{
				TimeSpan timeSpan = dateTime - DateTime.UtcNow;
				if (timeSpan > TimeSpan.Zero)
				{
					WorkerMonitor.Wait((object)StatusLock, timeSpan);
					continue;
				}
				throw new TimeoutException();
			}
		}
	}

	public abstract bool IsBackupRestore();

	protected virtual bool IsFirstPhaseProcessed()
	{
		return false;
	}

	internal void OnStarted()
	{
		lock (StatusLock)
		{
			UnsafeOnStarted();
		}
	}

	protected void UnsafeOnStarted()
	{
		status = JobStatus.Running(0);
	}

	internal void OnUpdateProgress(int progress)
	{
		lock (StatusLock)
		{
			status = JobStatus.Running(progress);
		}
	}

	internal void OnFailure(Exception failure)
	{
		lock (StatusLock)
		{
			status = JobStatus.Failed(failure);
			UnsafeNotifyAll();
		}
	}

	internal void OnAborted()
	{
		lock (StatusLock)
		{
			UnsafeOnAborted();
		}
	}

	protected void UnsafeOnAborted()
	{
		UnsafeRelease();
		status = JobStatus.Aborted(abortReason);
		UnsafeNotifyAll();
	}

	protected virtual void UnsafeRelease()
	{
	}

	public void OnSuccess()
	{
		lock (StatusLock)
		{
			if (IsFirstPhaseProcessed())
			{
				if (shouldAbort)
				{
					UnsafeOnAborted();
				}
				else
				{
					status = JobStatus.FirstPhaseCompleted();
				}
			}
			else
			{
				status = JobStatus.Completed();
			}
			UnsafeNotifyAll();
		}
	}

	private void UnsafeNotifyAll()
	{
		WorkerMonitor.PulseAll((object)StatusLock);
	}
}
