using System;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Live;

internal sealed class LiveSeedTarget : ISeedTarget
{
	private class Mutex
	{
	}

	private enum State
	{
		Clean,
		BackingUp,
		SeedingCompleted,
		Restoring,
		Aborted
	}

	private readonly ILogFront log;

	private readonly LiveSeedEnvironment env;

	private readonly Mutex mutex = new Mutex();

	private readonly ISeedingService seedingService;

	private ISeedTarget backupTarget;

	private LiveSeedRestoreJob restoreJob;

	private State state;

	private DateTime seedInitiatedTime;

	private DateTime backupCompletedTime;

	internal LiveSeedTarget(LiveSeedEnvironment env, ISeedingService seedingService)
	{
		log = env.Log;
		this.env = env;
		this.seedingService = seedingService;
		Clean(skipIfAlreadyClean: false);
		((ILevelMessageLogger)log.TraceTag(8198113u, ".ctor", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 49)).Medium("Created live seed target forwarding to backup target.", new object[0]);
	}

	public bool InitiateSeeding(ISeedHeader header)
	{
		if (state != State.Clean)
		{
			((ILevelMessageLogger)log.TraceTag(8198115u, "InitiateSeeding", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 58)).Medium("InitiateSeeding called during an existing seed in state {0}.", new object[1] { state });
			return false;
		}
		((ILevelMessageLogger)log.TraceTag(8198145u, "InitiateSeeding", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 63)).Medium("Initiating new seed {0}.", new object[1] { header });
		backupTarget = env.CreateBackupTarget();
		state = State.BackingUp;
		seedInitiatedTime = env.Clock.UtcNow;
		return backupTarget.InitiateSeeding(header);
	}

	public bool WriteChunk(SeedChunkInfo chunk, IInputStream contents, Action<long> progress)
	{
		if (state != State.BackingUp)
		{
			((ILevelMessageLogger)log.TraceTag(8198147u, "WriteChunk", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 75)).Medium("Attempted to write chunks to live seed target with no seed set up.", new object[0]);
			return false;
		}
		return backupTarget.WriteChunk(chunk, contents, progress);
	}

	public bool SeedingComplete(UniqueGeneration generation)
	{
		lock (mutex)
		{
			switch (state)
			{
			case State.Aborted:
				return false;
			default:
				throw new InvalidOperationException("SeedingComplete called while not seeding. Should not happen.");
			case State.BackingUp:
				state = State.SeedingCompleted;
				((ILevelMessageLogger)log.TraceTag(8198149u, "SeedingComplete", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 103)).Medium("Remote seed completed. Notifying backup target.", new object[0]);
				break;
			}
		}
		try
		{
			if (!backupTarget.SeedingComplete(generation))
			{
				((ILevelMessageLogger)log.TraceTag(8198151u, "SeedingComplete", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 111)).Medium("Backup target refused to accept that seed was completed. Aborting.", new object[0]);
				return false;
			}
			lock (mutex)
			{
				if (state == State.Aborted)
				{
					((ILevelMessageLogger)log.TraceTag(8198153u, "SeedingComplete", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 120)).Medium("Live seed aborted prior to restore job. Live index not affected.", new object[0]);
					return false;
				}
				backupCompletedTime = env.Clock.UtcNow;
				((ILevelMessageLogger)log.TraceTag(8198155u, "SeedingComplete", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 126)).Medium("Initiating restore of index seeded live after having used {0} to receive seed.", new object[1] { backupCompletedTime - seedInitiatedTime });
				state = State.Restoring;
				restoreJob = new LiveSeedRestoreJob(env, seedingService);
				restoreJob.ScheduleRestore();
				bool result = restoreJob.WaitForCompletion();
				DateTime utcNow = env.Clock.UtcNow;
				((ILevelMessageLogger)log.TraceTag(8198157u, "SeedingComplete", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 134)).Medium("Seed completed after {0}. Time used for restore {1}.", new object[2]
				{
					utcNow - seedInitiatedTime,
					utcNow - backupCompletedTime
				});
				return result;
			}
		}
		finally
		{
			Clean();
		}
	}

	public void AbortSeeding()
	{
		bool flag = false;
		try
		{
			lock (mutex)
			{
				switch (state)
				{
				case State.BackingUp:
					((ILevelMessageLogger)log.TraceTag(8198159u, "AbortSeeding", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 158)).Medium("Aborting live seed in backup phase prior to journal reset. Existing index unharmed.", new object[0]);
					backupTarget.AbortSeeding();
					break;
				case State.Restoring:
					((ILevelMessageLogger)log.TraceTag(8198161u, "AbortSeeding", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 164)).Medium("Aborting live seed while in restore phase.", new object[0]);
					restoreJob.Abort();
					flag = true;
					break;
				case State.Clean:
					((ILevelMessageLogger)log.TraceTag(8198163u, "AbortSeeding", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 170)).Medium("Already completed seed. Ignoring abort call.", new object[0]);
					return;
				case State.Aborted:
					((ILevelMessageLogger)log.TraceTag(8198165u, "AbortSeeding", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 174)).Medium("Abort called, but already aborted. Ignoring abort call.", new object[0]);
					return;
				case State.SeedingCompleted:
					((ILevelMessageLogger)log.TraceTag(8198167u, "AbortSeeding", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 178)).Medium("Abort called while backup target is processing seed completion.", new object[0]);
					flag = true;
					backupTarget.AbortSeeding();
					break;
				}
				state = State.Aborted;
			}
		}
		finally
		{
			if (!flag)
			{
				Clean();
			}
		}
	}

	public bool IsSeeding()
	{
		lock (mutex)
		{
			return state != State.Clean;
		}
	}

	public bool IsRepartitioning()
	{
		return false;
	}

	public void Dispose()
	{
	}

	private void Clean(bool skipIfAlreadyClean = true)
	{
		lock (mutex)
		{
			if (!skipIfAlreadyClean || state != State.Clean)
			{
				((ILevelMessageLogger)log.TraceTag(8198169u, "Clean", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 227)).Medium("Disposing of backup target.", new object[0]);
				if (backupTarget != null)
				{
					backupTarget.Dispose();
					backupTarget = null;
				}
				((ILevelMessageLogger)log.TraceTag(8198171u, "Clean", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 235)).Medium("Cleaning up contents in live seed directory.", new object[0]);
				env.Directory.DeleteDirectoryOrRenameIfCorrupted();
				state = State.Clean;
				((ILevelMessageLogger)log.TraceTag(8198173u, "Clean", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Live\\LiveSeedTarget.cs", 239)).Medium("Clean completed. Ready for new seed.", new object[0]);
			}
		}
	}
}
