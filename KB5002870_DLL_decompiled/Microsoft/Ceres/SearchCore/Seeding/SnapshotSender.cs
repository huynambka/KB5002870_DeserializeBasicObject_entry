using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Seeding.Io;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Seeding;

internal sealed class SnapshotSender : ISnapshotSender
{
	private readonly LogContext log;

	private readonly IRetryStrategy retry;

	private readonly string indexSystemName;

	private readonly int ulsHandle;

	private readonly Dictionary<ISnapshot, SeedStatus> statuses = new Dictionary<ISnapshot, SeedStatus>();

	public SnapshotSender(string indexSystemName, int ulsHandle)
		: this(indexSystemName, new LimitedRetryWithDelay(1, TimeSpan.FromMinutes(1.0)))
	{
		this.indexSystemName = indexSystemName;
		this.ulsHandle = ulsHandle;
	}

	internal SnapshotSender(string indexSystemName, IRetryStrategy retry)
	{
		log = LoggingUtils.GetLogger(GetType(), indexSystemName, (string)null);
		this.retry = retry;
	}

	public ISnapshot FirstPhaseTransfer(ISeedSource source, ISeedTarget target, Action<int> updateProgress, Func<bool> shouldAbort)
	{
		if (shouldAbort())
		{
			ULS.SendTraceTag(2401565u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Job aborted", new object[0]));
			return null;
		}
		ULS.SendTraceTag(2401566u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Retrieving snapshot", new object[0]));
		ISnapshot snapshot = retry.WhileNull((Func<ISnapshot>)source.PrepareFirstPhaseBackupSnapshot, log, "Could not prepare first phase backup snapshot");
		if (snapshot == null)
		{
			throw new SnapshotTransferException("Could not prepare first phase backup snapshot");
		}
		ULS.SendTraceTag(2401567u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("First phase snapshot is retrieved.", new object[0]));
		SeedStatus status = AddStatus(snapshot, updateProgress);
		try
		{
			if (!retry.WhileFalse(() => target.InitiateSeeding((ISeedHeader)(object)new SeedHeader("SPECIAL:BackupJob", snapshot.ApproximateSize, source.IndexVersion())), log, "Could not initiate transport to backup location"))
			{
				ULS.SendTraceTag(2401568u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Releasing snapshot.", new object[0]));
				snapshot.Release();
				throw new SnapshotTransferException("Could not initiate transport to backup location");
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (SnapshotTransferException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			throw new SnapshotTransferException("Initiate seeding failed with exception: " + ex4);
		}
		try
		{
			if (!SendChunks(snapshot, source, target, status, shouldAbort))
			{
				target.AbortSeeding();
				ULS.SendTraceTag(2401569u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Releasing snapshot.", new object[0]));
				snapshot.Release();
				return null;
			}
		}
		catch
		{
			target.AbortSeeding();
			ULS.SendTraceTag(2401570u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Releasing snapshot.", new object[0]));
			snapshot.Release();
			throw;
		}
		return snapshot;
	}

	public bool SecondPhaseTransfer(ISnapshot firstPhaseSnapshot, ISeedSource source, ISeedTarget backupTarget, Action<int> updateProgress, Func<bool> shouldAbort)
	{
		if (shouldAbort())
		{
			ULS.SendTraceTag(2401571u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Job aborted", new object[0]));
			firstPhaseSnapshot.Release();
			return false;
		}
		ISnapshot secondPhaseSnapshot = null;
		try
		{
			secondPhaseSnapshot = retry.WhileNull(() => source.PrepareSecondPhaseBackupSnapshot(firstPhaseSnapshot), log, "Could not prepare second phase backup snapshot");
			if (secondPhaseSnapshot == null)
			{
				throw new SnapshotTransferException("Could not prepare second phase backup snapshot");
			}
			ULS.SendTraceTag(2401600u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Second phase snapshot is retrieved.", new object[0]));
			SeedStatus status = AddStatus(secondPhaseSnapshot, updateProgress);
			try
			{
				if (!SendChunks(secondPhaseSnapshot, source, backupTarget, status, shouldAbort))
				{
					backupTarget.AbortSeeding();
					return false;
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
				ULS.SendTraceTag(2401601u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE("Got exception while sending chunks", ex3));
				backupTarget.AbortSeeding();
				throw Extensions.PreserveStackTrace(ex3);
			}
			if (!retry.WhileFalse(() => backupTarget.SeedingComplete(secondPhaseSnapshot.Generation), log, "Could not complete backup"))
			{
				throw new SnapshotTransferException("Could not complete backup");
			}
		}
		finally
		{
			if (secondPhaseSnapshot != null)
			{
				ULS.SendTraceTag(2401602u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Releasing second phase snapshot.", new object[0]));
				secondPhaseSnapshot.Release();
				statuses.Remove(secondPhaseSnapshot);
			}
			if (firstPhaseSnapshot != null)
			{
				ULS.SendTraceTag(2401603u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Releasing first phase snapshot.", new object[0]));
				firstPhaseSnapshot.Release();
				statuses.Remove(firstPhaseSnapshot);
			}
		}
		return true;
	}

	public bool SinglePhaseTransfer(string sourceId, ISeedSource source, ISeedTarget target, Action<int> updateProgress, Func<bool> shouldAbort, FailureCode reason)
	{
		return SinglePhaseTransfer(sourceId, source, target, updateProgress, shouldAbort, isRepartitioning: false, -1, -1, reason);
	}

	public bool SinglePhaseTransfer(string sourceId, ISeedSource source, ISeedTarget target, Action<int> updateProgress, Func<bool> shouldAbort, bool isRepartitioning, int sourceFragIndex, int targetFragIndex, FailureCode reason)
	{
		if (shouldAbort())
		{
			ULS.SendTraceTag(2401604u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Job aborted", new object[0]));
			return false;
		}
		ISnapshot snapshot;
		if (isRepartitioning)
		{
			snapshot = source.PrepareRepartitionedSnapshot(sourceFragIndex, targetFragIndex);
		}
		else
		{
			snapshot = source.PrepareSnapshot();
		}
		if (snapshot == null)
		{
			ULS.SendTraceTag(2401605u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Could not prepare snapshot. Giving up.", new object[0]));
			throw new SnapshotTransferException("Could not prepare snapshot");
		}
		ULS.SendTraceTag(2401606u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Snapshot is retrieved.", new object[0]));
		if (reason != null)
		{
			sourceId = $"{sourceId} ({reason.Reason})";
		}
		try
		{
			SeedStatus status = AddStatus(snapshot, updateProgress);
			if (!retry.WhileFalse(() => target.InitiateSeeding((ISeedHeader)(object)new SeedHeader(sourceId, snapshot.ApproximateSize, source.IndexVersion())
			{
				Repartitioning = isRepartitioning
			}), log, "Could not initiate transfer to " + target))
			{
				if (isRepartitioning)
				{
					return false;
				}
				SnapshotTransferException ex = new SnapshotTransferException("Could not initiate transfer to " + target);
				LogEvent(target, ex.ToString());
				throw ex;
			}
			try
			{
				if (!SendChunks(snapshot, source, target, status, shouldAbort, targetFragIndex))
				{
					LogEvent(target, "Could not send chunk");
					target.AbortSeeding();
					return false;
				}
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (CopyStreamException ex4)
			{
				LogEvent(target, ex4.ToString());
				target.AbortSeeding();
				if (ex4.ThrownBySource() && ex4.DiskCorruption)
				{
					snapshot.CouldNotReadAllChunks((Exception)ex4);
				}
				return false;
			}
			catch (Exception ex5)
			{
				LogEvent(target, ex5.ToString());
				ULS.SendTraceTag(2401607u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.FormatE("Got error when sending chunks", ex5));
				target.AbortSeeding();
				throw Extensions.PreserveStackTrace(ex5);
			}
			if (!retry.WhileFalse(() => target.SeedingComplete(snapshot.Generation), log, "Could not send completion message to target " + target))
			{
				SnapshotTransferException ex6 = new SnapshotTransferException("Could not send completion message to target " + target);
				LogEvent(target, ex6.ToString());
				throw ex6;
			}
		}
		finally
		{
			ULS.SendTraceTag(2401608u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Releasing snapshot.", new object[0]));
			snapshot.Release();
			statuses.Remove(snapshot);
		}
		ULS.SendTraceTag(2401609u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Seeding is complete, all generations through {0} is sent to {1}", new object[2] { snapshot.Generation, target }));
		return true;
	}

	private void LogEvent(ISeedTarget target, string errorMessage)
	{
		ULS.SendMappedEventTag(2115720u, (ULSEventBase)(object)ULSEvent.eventSearch_SeedingFailed, new object[4]
		{
			ULS.LogSourceName,
			indexSystemName,
			((object)target).ToString(),
			errorMessage
		});
	}

	private SeedStatus AddStatus(ISnapshot snapshot, Action<int> updateProgress)
	{
		if (statuses.ContainsKey(snapshot))
		{
			ULS.SendTraceTag(2401610u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Duplicate snapshots: {0}. Giving up.", new object[1] { snapshot }));
			throw new SnapshotTransferException("Duplicate snapshots: " + snapshot);
		}
		SeedStatus seedStatus = new SeedStatus(snapshot, updateProgress, ulsHandle);
		statuses.Add(snapshot, seedStatus);
		return seedStatus;
	}

	private bool SendChunks(ISnapshot secondPhaseSnapshot, ISeedSource source, ISeedTarget target, SeedStatus status, Func<bool> checkAborted)
	{
		return SendChunks(secondPhaseSnapshot, source, target, status, checkAborted, -1);
	}

	private bool SendChunks(ISnapshot snapshot, ISeedSource source, ISeedTarget target, SeedStatus status, Func<bool> checkAborted, int targetFragIndex)
	{
		foreach (SeedChunkInfo chunk in snapshot.Chunks)
		{
			if (checkAborted())
			{
				ULS.SendTraceTag(2401611u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Job aborted", new object[0]));
				return false;
			}
			SeedChunkInfo currentChunk = chunk;
			status.ChunkStarted(currentChunk);
			if (!retry.WhileFalse(() => WriteChunk(source, snapshot, currentChunk, targetFragIndex, target, status.ChunkProgress), log, string.Concat("Could not send chunk ", currentChunk, " to target ", target)))
			{
				throw new SnapshotTransferException(string.Concat("Could not send chunk ", currentChunk, " to target ", target));
			}
			status.ChunkCompleted();
			ULS.SendTraceTag(2401612u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Chunk {0} successfully sent to target {1}. Progress: {2}%", new object[3] { chunk, target, status.CurrentProgress }));
		}
		ULS.SendTraceTag(2401613u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("All chunks successfully sent.", new object[0]));
		return true;
	}

	private bool WriteChunk(ISeedSource source, ISnapshot snapshot, SeedChunkInfo chunk, int targetFragIndex, ISeedTarget target, Action<long> progress)
	{
		IInputStream val = ReadChunk(source, snapshot, chunk, targetFragIndex);
		try
		{
			return target.WriteChunk(chunk, val, progress);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private IInputStream ReadChunk(ISeedSource source, ISnapshot snapshot, SeedChunkInfo chunk, int targetFragIndex)
	{
		if (chunk.LocalFilePath != null)
		{
			return null;
		}
		IInputStream val = ((targetFragIndex < 0) ? retry.WhileNull(() => source.ReadChunk(snapshot, chunk), log, string.Concat("Could not read ", chunk, " from source")) : retry.WhileNull(() => source.ReadChunk(snapshot, chunk, targetFragIndex), log, string.Concat("Could not read ", chunk, " from source")));
		if (val == null)
		{
			throw new SnapshotTransferException(string.Concat("Could not read chunk ", chunk, " from source"));
		}
		return val;
	}
}
