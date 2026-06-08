using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Services.Journal;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Seeding;

internal sealed class SeedingService : ISeedingService
{
	private readonly LogContext log;

	private readonly BackupWorker backupWorker;

	private readonly IJournalWriter journalWriter;

	private readonly ISeedSource seedSource;

	private readonly SeedSender seedSender;

	private readonly ISeedTarget seedTarget;

	private readonly ConcurrentDictionary<int, ISeedingWork> jobHandles = new ConcurrentDictionary<int, ISeedingWork>();

	private int prevHandleId;

	public SeedingService(SeedSender sender, IJournalWriter journalWriter, ISeedSource seedSource, ISeedTarget seedTarget, BackupWorker backupWorker, string indexSystemName)
	{
		log = LoggingUtils.GetLogger(GetType(), indexSystemName, (string)null);
		seedSender = sender;
		this.backupWorker = backupWorker;
		this.journalWriter = journalWriter;
		this.seedSource = seedSource;
		this.seedTarget = seedTarget;
	}

	public int Seed(string source, ISeedTarget target, int sourceFragIndex, int targetFragIndex, FailureCode reason)
	{
		return AddJob(seedSender.BeginSeed(source, target, sourceFragIndex, targetFragIndex, reason));
	}

	public int Seed(string source, ISeedTarget target, FailureCode reason)
	{
		return AddJob(seedSender.BeginSeed(source, target, -1, -1, reason));
	}

	public int Backup(ISeedTarget target)
	{
		return AddJob(backupWorker.BeginFirstPhaseBackup(target));
	}

	public int BackupSecondPhase(int handle)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Invalid comparison between Unknown and I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (!jobHandles.TryGetValue(handle, out var value))
		{
			ULS.SendTraceTag(2401493u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Could not find job handle {0}. Could not start second phase.", new object[1] { handle }));
			return -1;
		}
		if (!(value is BackupWorker.BackupWork backupWork))
		{
			ULS.SendTraceTag(2401494u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("The specified job with handle {0} was not a backup job.", new object[1] { handle }));
			return -1;
		}
		if ((int)backupWork.Status.State != 3)
		{
			ULS.SendTraceTag(2401495u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("The specified job was not finished with first phase. Its state is {0}.", new object[1] { backupWork.Status.State }));
			return -1;
		}
		backupWorker.BeginSecondPhaseBackup(backupWork);
		return handle;
	}

	public void AbortAllBackupJobs(FailureCode reason)
	{
		foreach (KeyValuePair<int, ISeedingWork> jobHandle in jobHandles)
		{
			try
			{
				if (jobHandle.Value.IsBackupRestore())
				{
					jobHandle.Value.Abort(reason);
				}
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(2401496u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Failed to abort job {0}: {1}", new object[2]
				{
					RuntimeHelpers.GetHashCode(jobHandle.Key),
					ex3
				}));
			}
		}
	}

	public int Restore(ISeedSource source)
	{
		return AddJob(backupWorker.BeginRestore(source));
	}

	public JobStatus Status(int handle)
	{
		if (!jobHandles.TryGetValue(handle, out var value))
		{
			ULS.SendTraceTag(2401497u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Job handle {0} does not exist. Status is unknown.", new object[1] { handle }));
			return null;
		}
		return value.Status;
	}

	public void Wait(int handle, TimeSpan timeout)
	{
		if (!jobHandles.TryGetValue(handle, out var value))
		{
			ULS.SendTraceTag(2401498u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Job handle {0} does not exist. Could not wait for completion.", new object[1] { handle }));
		}
		else if (timeout == TimeSpan.MaxValue)
		{
			value.Wait();
		}
		else
		{
			value.Wait(timeout);
		}
	}

	public void Abort(int handle, FailureCode reason)
	{
		if (!jobHandles.TryGetValue(handle, out var value))
		{
			ULS.SendTraceTag(2401499u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Job handle {0} does not exist. Could not abort job.", new object[1] { handle }));
		}
		else
		{
			value.Abort(reason);
		}
	}

	public bool IsBackupRestoreJob(int handle)
	{
		if (!jobHandles.TryGetValue(handle, out var value))
		{
			ULS.SendTraceTag(2401500u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Job handle {0} does not exist. Cannot retrieve whether it is a backup/restore job.", new object[1] { handle }));
			return false;
		}
		return value.IsBackupRestore();
	}

	public Version IndexVersion()
	{
		return seedSource.IndexVersion();
	}

	public string[] DiskLocations()
	{
		return seedSource.DiskLocations();
	}

	public long DiskSize()
	{
		return seedSource.GetSizeEstimate();
	}

	public void AbortSeeding()
	{
		if (seedTarget.IsSeeding())
		{
			seedTarget.AbortSeeding();
		}
	}

	private int AddJob(ISeedingWork job)
	{
		RemoveOldSessions();
		int num = Interlocked.Increment(ref prevHandleId);
		jobHandles[num] = job;
		return num;
	}

	private void RemoveOldSessions()
	{
		DateTime utcNow = DateTime.UtcNow;
		TimeSpan value = TimeSpan.FromHours(2.0);
		foreach (KeyValuePair<int, ISeedingWork> jobHandle in jobHandles)
		{
			if (jobHandle.Value.Status.EndTime.HasValue && jobHandle.Value.Status.EndTime + value < utcNow)
			{
				jobHandles.TryRemove(jobHandle.Key, out var _);
			}
		}
	}
}
