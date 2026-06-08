using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal sealed class IndexSystemChangeLockSet : IIndexSystemChangeLockSet
{
	private sealed class Mutex
	{
	}

	private readonly Mutex mutex = new Mutex();

	private readonly ILogFront log;

	private readonly ISet<string> locked = new HashSet<string>();

	private readonly IDictionary<string, string> paused = new Dictionary<string, string>();

	internal IndexSystemChangeLockSet(ILogFront log)
	{
		this.log = Verify.NotNull<ILogFront>(log);
	}

	internal bool IsPaused(string indexSystemName)
	{
		lock (mutex)
		{
			return paused.ContainsKey(indexSystemName);
		}
	}

	internal void Pause(string indexSystemName, string reason)
	{
		((ILevelMessageLogger)log.TraceTag(8443926u, "Pause", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexSystemChangeLockSet.cs", 38)).High("Pausing clustering of index system {0} because: {1}", new object[2] { indexSystemName, reason });
		lock (mutex)
		{
			if (paused.ContainsKey(indexSystemName))
			{
				string text = "Index system " + indexSystemName + " is already paused by " + paused[indexSystemName];
				((ILevelMessageLogger)log.TraceTag(8443928u, "Pause", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexSystemChangeLockSet.cs", 46)).Unexpected(text, new object[0]);
				throw new InvalidOperationException(text);
			}
			while (locked.Contains(indexSystemName))
			{
				((ILevelMessageLogger)log.TraceTag(8443930u, "Pause", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexSystemChangeLockSet.cs", 52)).Medium("Index system {0} is locked for modification. Waiting for modification to complete.", new object[1] { indexSystemName });
				WorkerMonitor.Wait((object)mutex);
			}
			paused.Add(indexSystemName, string.Format(CultureInfo.InvariantCulture, "thread {0:X} at {1} due to reason: {2}", new object[3]
			{
				Thread.CurrentThread.ManagedThreadId,
				DateTime.Now,
				reason
			}));
			((ILevelMessageLogger)log.TraceTag(8443932u, "Pause", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexSystemChangeLockSet.cs", 63)).High("Index system {0} clustering paused.", new object[1] { indexSystemName });
		}
	}

	internal void Resume(string indexSystemName)
	{
		((ILevelMessageLogger)log.TraceTag(8443934u, "Resume", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexSystemChangeLockSet.cs", 69)).High("Resuming index system {0}.", new object[1] { indexSystemName });
		lock (mutex)
		{
			if (!paused.ContainsKey(indexSystemName))
			{
				string text = "Cannot resume unpaused index system '" + indexSystemName + "'. Requesting it is a bug as we rely on matching pause and resume pairs.";
				((ILevelMessageLogger)log.TraceTag(8443936u, "Resume", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexSystemChangeLockSet.cs", 76)).Unexpected(text, new object[0]);
				throw new InvalidOperationException(text);
			}
			paused.Remove(indexSystemName);
			((ILevelMessageLogger)log.TraceTag(8443938u, "Resume", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexSystemChangeLockSet.cs", 81)).High("Index system {0} resumed.", new object[1] { indexSystemName });
		}
	}

	public void AquireLockAndRun(string indexSystemName, Action onSuccessfulLock, Action onFailedLock)
	{
		if (AttemptLockGrab(indexSystemName))
		{
			try
			{
				onSuccessfulLock();
				return;
			}
			finally
			{
				lock (mutex)
				{
					locked.Remove(indexSystemName);
					((ILevelMessageLogger)log.TraceTag(8443968u, "AquireLockAndRun", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexSystemChangeLockSet.cs", 98)).Verbose("Index system {0} unlocked.", new object[0]);
					WorkerMonitor.PulseAll((object)mutex);
				}
			}
		}
		onFailedLock?.Invoke();
	}

	private bool AttemptLockGrab(string indexSystemName)
	{
		lock (mutex)
		{
			if (paused.ContainsKey(indexSystemName))
			{
				((ILevelMessageLogger)log.TraceTag(8443970u, "AttemptLockGrab", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexSystemChangeLockSet.cs", 115)).Medium("Index system {0} is currently paused. Not giving modification lock", new object[1] { indexSystemName });
				return false;
			}
			if (locked.Contains(indexSystemName))
			{
				((ILevelMessageLogger)log.TraceTag(8443972u, "AttemptLockGrab", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexSystemChangeLockSet.cs", 122)).Unexpected("Index system {0} is already locked. Not giving modification lock", new object[1] { indexSystemName });
				return false;
			}
			((ILevelMessageLogger)log.TraceTag(8443974u, "AttemptLockGrab", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexSystemChangeLockSet.cs", 127)).Verbose("Index system {0} locked for modification", new object[0]);
			locked.Add(indexSystemName);
			return true;
		}
	}
}
