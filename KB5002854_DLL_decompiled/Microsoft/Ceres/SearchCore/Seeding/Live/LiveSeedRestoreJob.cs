using System;
using System.Globalization;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Utils.Thread;

namespace Microsoft.Ceres.SearchCore.Seeding.Live;

internal sealed class LiveSeedRestoreJob
{
	private readonly LiveSeedEnvironment env;

	private readonly Synchronizer synchronizer;

	private readonly ISeedingService seedingService;

	private int restoreJobId;

	private JobState result;

	internal LiveSeedRestoreJob(LiveSeedEnvironment env, ISeedingService service)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		this.env = env;
		synchronizer = new Synchronizer(env.Clock, env.WorkerMonitor);
		seedingService = service;
		result = (JobState)1;
	}

	internal void ScheduleRestore()
	{
		BackupDirectorySource backupDirectorySource = new BackupDirectorySource(env.Directory, allowMove: true, validateTransfer: false, env.IndexSystemName, env.SeedIo);
		restoreJobId = seedingService.Restore((ISeedSource)(object)backupDirectorySource);
	}

	internal bool WaitForCompletion()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		lock (synchronizer)
		{
			if (synchronizer.PollWaitFor((Func<bool>)JobCompleted, env.PollCompletePeriod, env.WaitForCompletionTimeout).TimedOut())
			{
				throw new TimeoutException(string.Format(CultureInfo.InvariantCulture, "Restore did not complete within timeout of {0}.", new object[1] { env.WaitForCompletionTimeout }));
			}
		}
		return (int)result == 2;
	}

	internal void Abort()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		FailureCode val = new FailureCode(0, "Live reseeding was aborted after having started the restore process.", (Severity)20);
		seedingService.Abort(restoreJobId, val);
		lock (synchronizer)
		{
			if (synchronizer.PollWaitFor((Func<bool>)JobCompleted, env.PollCompletePeriod, env.WaitForAbortTimeout).TimedOut())
			{
				throw new TimeoutException(string.Format(CultureInfo.InvariantCulture, "Failed to abort restore within timeout of {0}.", new object[1] { env.WaitForAbortTimeout }));
			}
		}
	}

	private bool JobCompleted()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected I4, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if ((int)result != 1)
		{
			return true;
		}
		JobState state = seedingService.Status(restoreJobId).State;
		JobState val = state;
		switch (val - 2)
		{
		case 0:
		case 2:
		case 3:
			result = state;
			return true;
		default:
			return false;
		}
	}
}
