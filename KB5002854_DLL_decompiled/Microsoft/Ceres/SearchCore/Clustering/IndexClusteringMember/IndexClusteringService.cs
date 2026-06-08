using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Clustering;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusteringMember.ProgressTracking;
using Microsoft.Ceres.SearchCore.Seeding;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.FileTransfer;
using Microsoft.Ceres.SearchCore.Services.Indexes;
using Microsoft.Ceres.SearchCore.Services.Journal;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;
using Microsoft.Ceres.SearchCore.Utils;
using Microsoft.Ceres.SearchCore.Utils.Storage;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusteringMember;

internal sealed class IndexClusteringService : IIndexClusteringService, IClusterStateView, IClusterIndexStateListener, IMemberIssueReporter, IClusterMember, IJournalListener
{
	private sealed class IndexClusteringMemberMutex
	{
	}

	private readonly ILogFront searchLog;

	private readonly IIndexClusteringMemberFlighting flighting;

	private readonly IndexClusteringMemberMutex mutex = new IndexClusteringMemberMutex();

	private readonly Action clusterStateUpdated;

	private readonly int indexSequence;

	private readonly ISet<IClusterStateViewListener> listeners = new HashSet<IClusterStateViewListener>();

	private readonly ISeedIo seedIo;

	private readonly IFileLookup fileLookup;

	private Version indexVersion;

	private ISeedingService seedingService;

	private readonly ClusterMemberInfo myInfo;

	private readonly IJournal journal;

	private readonly ProgressTracker progressTracker;

	private ClusterView currentView;

	private DateTime lastUpdate;

	private FailureCode invalidReason;

	private FailureCode worstIssueSeen = new FailureCode((Severity)255);

	private int memberCount;

	private readonly ISet<string> seedingIndexes = new HashSet<string>();

	private readonly SeedingState seedingState = new SeedingState();

	private MemberSynchronizationData synchronizationData = new MemberSynchronizationData();

	private bool forceReadIndexingStateFromJournal;

	private long lastGenerationCompleted;

	private long lastGenerationPrepared;

	private long lastGenerationCheckpointed;

	private long lastGenerationAbandoned;

	private long firstGenerationInJournal;

	public ISeedingService SeedingService
	{
		get
		{
			return seedingService;
		}
		set
		{
			seedingService = value;
			indexVersion = ((seedingService == null) ? null : seedingService.IndexVersion());
		}
	}

	public IFileTransferSender FileTransferSender { get; set; }

	private bool Invalid => invalidReason != null;

	private Severity MinimumSeverityToSelfInvalidate
	{
		get
		{
			if (flighting.InvalidateSuspiciousIndexClusterMember)
			{
				return (Severity)40;
			}
			return (Severity)255;
		}
	}

	public int PhysicalIndexPartitionOrdinal { get; private set; }

	public IndexSystemType IndexSystemType { get; private set; }

	public int IndexSystemOrdinal { get; private set; }

	public string Name { get; private set; }

	public string Cluster { get; private set; }

	public string IndexSystemName { get; set; }

	public IList<string> InSyncCells { get; private set; }

	public ClusterView View
	{
		get
		{
			lock (mutex)
			{
				return currentView;
			}
		}
	}

	public IndexingState IndexingState
	{
		get
		{
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Expected O, but got Unknown
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Expected O, but got Unknown
			try
			{
				lock (mutex)
				{
					if (forceReadIndexingStateFromJournal && !Invalid && seedingIndexes.Count == 0 && !ReadIndexingStateFromJournal())
					{
						return null;
					}
					if (seedingState.SeedingHandle.HasValue && (SeedingService == null || SeedingService.Status(seedingState.SeedingHandle.Value).EndTime.HasValue))
					{
						((ILevelMessageLogger)searchLog.TraceTag(2397904u, "IndexingState", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 620)).High("Seeding to {0} has ended", new object[1] { seedingState.SeedingTarget });
						seedingState.SeedingTarget = null;
						seedingState.SeedingHandle = null;
					}
					searchLog.TraceTag(7209291u, "IndexingState", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 627).Edge().Medium("Min severity to self-invalidate: {0}", new object[1] { MinimumSeverityToSelfInvalidate });
					IndexingState val = new IndexingState();
					val.Primary = currentView.Primary;
					val.LastUpdateTime = lastUpdate;
					val.LastGenerationCompleted = Interlocked.Read(ref lastGenerationCompleted);
					val.LastGenerationCheckpointed = Interlocked.Read(ref lastGenerationCheckpointed);
					val.LastGenerationAbandoned = Interlocked.Read(ref lastGenerationAbandoned);
					val.FirstGenerationInJournal = Interlocked.Read(ref firstGenerationInJournal);
					val.IndexVersion = indexVersion;
					val.SeedingState = new SeedingState(seedingState);
					val.IndexSequence = indexSequence;
					val.MemberCount = memberCount;
					val.MemberSynchronizationData = synchronizationData;
					val.NewInSyncCells = (ISet<string>)synchronizationData.LeftBehindMembersCaughtUp;
					val.SlowIndexCells = synchronizationData.GetLegacySlowSet();
					val.IsInvalid = Invalid;
					val.Reason = worstIssueSeen;
					return val;
				}
			}
			catch (ThreadAbortException)
			{
				return null;
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				((ILevelMessageLogger)searchLog.TraceTag(2397905u, "IndexingState", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 663)).Monitorable("Error getting indexing state: {0}", new object[1] { ex3 });
				throw Extensions.PreserveStackTrace(ex3);
			}
		}
	}

	public ClusterMemberInfo MemberInfo => myInfo;

	public IndexClusteringService(Action clusterStateUpdated, string name, string clusterName, int physicalIndexPartitionOrdinal, string indexSystemName, IndexSystemType indexSystemType, int indexSystemOrdinal, int indexSequence, int memberCount, ClusterMemberInfo info, IJournal journal, ProgressTracker progressTracker, ISeedingService seedingService, IFileTransferSender fileTransferSender, ISeedIo seedIo, IFileLookup fileLookup, IIndexClusteringMemberFlighting flighting)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		GenerationId genesis = GenerationId.Genesis;
		lastGenerationCompleted = ((GenerationId)(ref genesis)).AsInt64();
		GenerationId genesis2 = GenerationId.Genesis;
		lastGenerationPrepared = ((GenerationId)(ref genesis2)).AsInt64();
		GenerationId genesis3 = GenerationId.Genesis;
		lastGenerationCheckpointed = ((GenerationId)(ref genesis3)).AsInt64();
		GenerationId genesis4 = GenerationId.Genesis;
		lastGenerationAbandoned = ((GenerationId)(ref genesis4)).AsInt64();
		GenerationId genesis5 = GenerationId.Genesis;
		firstGenerationInJournal = ((GenerationId)(ref genesis5)).AsInt64();
		base._002Ector();
		searchLog = LoggingUtils.GetLoggerFront((LogCategory)0, indexSystemName, (string)null);
		Name = name;
		Cluster = clusterName;
		IndexSystemName = indexSystemName;
		IndexSystemType = indexSystemType;
		IndexSystemOrdinal = indexSystemOrdinal;
		PhysicalIndexPartitionOrdinal = physicalIndexPartitionOrdinal;
		this.clusterStateUpdated = clusterStateUpdated;
		this.indexSequence = indexSequence;
		this.memberCount = memberCount;
		myInfo = info;
		currentView = new ClusterView(0, (ClusterState)0, (IList<ClusterMemberInfo>)(object)new ClusterMemberInfo[0], (string)null, (ClusterReplicationStatus)null);
		this.journal = journal;
		this.progressTracker = progressTracker;
		SeedingService = seedingService;
		FileTransferSender = fileTransferSender;
		forceReadIndexingStateFromJournal = true;
		this.seedIo = seedIo;
		this.fileLookup = fileLookup;
		this.flighting = flighting;
	}

	public void UpdateMemberCount(int newMemberCount)
	{
		lock (mutex)
		{
			memberCount = newMemberCount;
		}
	}

	public bool ReadIndexingStateFromJournal()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!journal.IsRecovered)
			{
				return false;
			}
			ref long location = ref lastGenerationCompleted;
			GenerationId lastGeneration = journal.LastGeneration;
			Interlocked.Exchange(ref location, ((GenerationId)(ref lastGeneration)).AsInt64());
			ref long location2 = ref lastGenerationPrepared;
			GenerationId lastPreparedGeneration = journal.LastPreparedGeneration;
			Interlocked.Exchange(ref location2, ((GenerationId)(ref lastPreparedGeneration)).AsInt64());
			ref long location3 = ref lastGenerationCheckpointed;
			GenerationId lastGeneration2 = journal.LastCheckpoint.LastGeneration;
			Interlocked.Exchange(ref location3, ((GenerationId)(ref lastGeneration2)).AsInt64());
			ref long location4 = ref firstGenerationInJournal;
			GenerationId firstGeneration = journal.FirstGeneration;
			Interlocked.Exchange(ref location4, ((GenerationId)(ref firstGeneration)).AsInt64());
			Interlocked.Exchange(ref lastGenerationAbandoned, long.MinValue);
			((ILevelMessageLogger)searchLog.TraceTag(2397856u, "ReadIndexingStateFromJournal", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 170)).High("Initialized cluster member {0} with generation={1}, prepared={2}, checkpoint={3}", new object[4] { Name, lastGenerationCompleted, lastGenerationPrepared, lastGenerationCheckpointed });
		}
		catch (JournalException)
		{
			return false;
		}
		forceReadIndexingStateFromJournal = false;
		return true;
	}

	public void RegisterMemberSynchronizationDelta(MemberSynchronizationData syncData)
	{
		lock (mutex)
		{
			synchronizationData = syncData;
		}
	}

	public void RegisterClusterViewListener(IClusterStateViewListener listener)
	{
		lock (mutex)
		{
			listeners.Add(listener);
		}
	}

	public void UnregisterClusterViewListener(IClusterStateViewListener listener)
	{
		lock (mutex)
		{
			listeners.Remove(listener);
		}
	}

	public bool ReportMemberIssue(FailureCode reason)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		Verify.NotNull<FailureCode>(reason);
		ILogMessageBuilder val = ((ILevelMessageLogger)searchLog.TraceTag(7209290u, "ReportMemberIssue", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 241)).BuildHigh();
		try
		{
			val.Format("ReportMemberIssue", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 243).Add("Failure reported: {0}. Worst issue seen previously: {1}.", new object[2] { reason, worstIssueSeen });
			if (reason.MoreCriticalThan(worstIssueSeen))
			{
				worstIssueSeen = reason;
				val.Format("ReportMemberIssue", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 247).Add("Minimum self-invalidation severity is {0}.", new object[1] { MinimumSeverityToSelfInvalidate });
				if (CriticalEnoughToSelfInvalidate(reason))
				{
					val.Add("Self-invalidating member.", "ReportMemberIssue", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 250);
					MemberInvalidatedWithReason(reason);
				}
				else
				{
					val.Add("Leaving issue to be handled by clustering manager.", "ReportMemberIssue", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 255);
				}
			}
			else
			{
				val.Add("Ignored as it is not more severe than already seen issue.", "ReportMemberIssue", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 260);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return Invalid;
	}

	public void ClusterStateUpdated(IEnumerable<ClusterMemberInfo> members, string primary, ClusterReplicationStatus replicationStatus)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		try
		{
			lock (mutex)
			{
				((ILevelMessageLogger)searchLog.TraceTag(2397857u, "ClusterStateUpdated", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 278)).High("ClusterStateUpdated with primary: {0} and replication status: {1}", new object[2]
				{
					primary ?? "(null)",
					replicationStatus
				});
				SetNewView(new ClusterView(currentView.SequenceId + 1, ComputeNewState(primary), (IList<ClusterMemberInfo>)new List<ClusterMemberInfo>(members), primary, replicationStatus));
			}
			NotifyStateChanged();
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
			((ILevelMessageLogger)searchLog.TraceTag(2397858u, "ClusterStateUpdated", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 301)).High("Uncaught exception when updating cluster state: {0}", new object[1] { ex3 });
			throw Extensions.PreserveStackTrace(ex3);
		}
	}

	public int StartSeeding(ClusterMemberInfo targetMember)
	{
		return StartSeedingWithReason(targetMember, null);
	}

	public int StartSeedingWithReason(ClusterMemberInfo targetMember, FailureCode reason)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		((ILevelMessageLogger)searchLog.TraceTag(2397859u, "StartSeedingWithReason", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 315)).High("Initializing seeding to member: " + targetMember, new object[0]);
		progressTracker.ForceProgress(targetMember.Name, GenerationId.op_Implicit(Interlocked.Read(ref lastGenerationCheckpointed)));
		if (SeedingService == null)
		{
			((ILevelMessageLogger)searchLog.TraceTag(2397888u, "StartSeedingWithReason", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 322)).Monitorable("No SeedingService connected to this member.", new object[0]);
			return -1;
		}
		if (FileTransferSender == null)
		{
			((ILevelMessageLogger)searchLog.TraceTag(2397889u, "StartSeedingWithReason", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 329)).Monitorable("No FileTransferSender connected to this member.", new object[0]);
			return -1;
		}
		lock (mutex)
		{
			if (seedingState.SeedingTarget != null)
			{
				((ILevelMessageLogger)searchLog.TraceTag(2397890u, "StartSeedingWithReason", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 338)).Monitorable("Cannot start seeding: Already seeding to " + seedingState.SeedingTarget, new object[0]);
				return -1;
			}
			seedingState.SeedingTarget = targetMember.FileTransferClusterId;
			seedingState.SeedingHandle = SeedingService.Seed(myInfo.FileTransferClusterId, (ISeedTarget)(object)new FileTransferTarget(FileTransferSender, targetMember, seedIo), reason);
			return seedingState.SeedingHandle.Value;
		}
	}

	public int StartBackup(List<string> targets)
	{
		string text = targets[0];
		if (targets.Count() > 1)
		{
			if (targets.Count() <= PhysicalIndexPartitionOrdinal)
			{
				((ILevelMessageLogger)searchLog.TraceTag(4323165u, "StartBackup", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 356)).Unexpected("Too few backup target directories, partition = {0}, targets = \"{1}\"", new object[2]
				{
					PhysicalIndexPartitionOrdinal,
					string.Join(", ", targets)
				});
				return -1;
			}
			text = targets[PhysicalIndexPartitionOrdinal];
		}
		((ILevelMessageLogger)searchLog.TraceTag(3981472u, "StartBackup", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 364)).High("Initializing backup to directory : " + text + " for IndexSystem : " + IndexSystemName + " partition " + PhysicalIndexPartitionOrdinal, new object[0]);
		if (SeedingService == null)
		{
			((ILevelMessageLogger)searchLog.TraceTag(2397892u, "StartBackup", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 369)).Monitorable("No SeedingService connected to this member.", new object[0]);
			return -1;
		}
		string path = "I.Part." + PhysicalIndexPartitionOrdinal;
		string path2 = string.Concat(GetIndexSystemType(), ".Ix.", IndexSystemOrdinal);
		BackupDirectoryTarget backupDirectoryTarget = new BackupDirectoryTarget(seedIo.CreateWindowsPath(Path.Combine(text, path, path2, MemberInfo.Name)), IndexSystemName, validateTransfers: false, seedIo);
		return SeedingService.Backup((ISeedTarget)(object)backupDirectoryTarget);
	}

	public int StartSecondPhaseBackup(int handle)
	{
		if (SeedingService == null)
		{
			((ILevelMessageLogger)searchLog.TraceTag(2397893u, "StartSecondPhaseBackup", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 390)).Monitorable("No SeedingService connected to this member.", new object[0]);
			return -1;
		}
		return SeedingService.BackupSecondPhase(handle);
	}

	private IndexSystemType GetIndexSystemType()
	{
		IndexSystemType result = IndexSystemType;
		if (IndexSystemType == IndexSystemType.Unknown)
		{
			result = (IndexSystemName.StartsWith("SP", StringComparison.InvariantCulture) ? IndexSystemType.FastServer : IndexSystemType.GraphServer);
		}
		return result;
	}

	private IEnumerable<string> CandidateDirectories(string source, string restorePath)
	{
		string text = Path.Combine(source, IndexSystemName);
		string text2 = Path.Combine(source, "I.Part." + PhysicalIndexPartitionOrdinal);
		if (fileLookup.DirectoryExists(text2))
		{
			string text3 = Path.Combine(text2, string.Concat(GetIndexSystemType(), ".Ix.", IndexSystemOrdinal));
			if (fileLookup.DirectoryExists(text3))
			{
				return fileLookup.EnumerateDirectories(text3, restorePath);
			}
			((ILevelMessageLogger)searchLog.TraceTag(4259981u, "CandidateDirectories", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 424)).High("Did not find backup location {0}. Will search in {1}.", new object[2] { text3, text });
		}
		else
		{
			((ILevelMessageLogger)searchLog.TraceTag(4259982u, "CandidateDirectories", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 429)).High("Did not find backup location {0}. Will search in {1}.", new object[2] { text2, text });
		}
		if (fileLookup.DirectoryExists(text))
		{
			return fileLookup.EnumerateDirectories(text, restorePath);
		}
		((ILevelMessageLogger)searchLog.TraceTag(4030981u, "CandidateDirectories", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 441)).High("Did not find backup at expected location {0}. Trying parent folder. WARNING: This might contain backup of the wrong index system", new object[1] { text });
		return fileLookup.EnumerateDirectories(source, restorePath);
	}

	public int StartRestore(string source, bool allowMove)
	{
		((ILevelMessageLogger)searchLog.TraceTag(2397894u, "StartRestore", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 449)).High("Restoring from directory {0}", new object[1] { source });
		if (SeedingService == null)
		{
			((ILevelMessageLogger)searchLog.TraceTag(2397895u, "StartRestore", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 454)).Monitorable("No SeedingService connected to this member.", new object[0]);
			return -1;
		}
		string[] array = MemberInfo.Name.Split('.');
		string text = string.Format(CultureInfo.InvariantCulture, "{0}.*.{1}", new object[2]
		{
			array[0],
			array[2]
		});
		((ILevelMessageLogger)searchLog.TraceTag(2397896u, "StartRestore", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 466)).High("Restore path for member {0} is {1}", new object[2] { MemberInfo.Name, text });
		List<string> list = CandidateDirectories(source, text).ToList();
		if (list.Count == 0)
		{
			((ILevelMessageLogger)searchLog.TraceTag(2397897u, "StartRestore", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 472)).Unexpected("Could not find restore path {0}. Restore on member {1} failed.", new object[2] { text, MemberInfo.Name });
			return -1;
		}
		foreach (string item in list)
		{
			try
			{
				return SeedingService.Restore((ISeedSource)(object)new BackupDirectorySource(seedIo.CreateWindowsPath(item), allowMove, validateTransfer: false, IndexSystemName, seedIo));
			}
			catch (FileNotFoundException)
			{
				((ILevelMessageLogger)searchLog.TraceTag(2426531u, "StartRestore", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 486)).Medium("Problems finding backup files in directory {0}. The directory is probably a result of an unsuccesful backup that hasn't been deleted. Retrying other directories in the backup.", new object[1] { item });
			}
		}
		((ILevelMessageLogger)searchLog.TraceTag(2426560u, "StartRestore", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 491)).Unexpected("No valid restore path exists for member {0}. The backup may be corrupt.", new object[1] { MemberInfo.Name });
		return -1;
	}

	public JobStatus GetJobStatus(int handle)
	{
		ISeedingService val = SeedingService;
		if (val == null)
		{
			((ILevelMessageLogger)searchLog.TraceTag(2397898u, "GetJobStatus", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 501)).Monitorable("No SeedingService connected to this member.", new object[0]);
			return JobStatus.Failed("No seeding service available on source.");
		}
		return val.Status(handle);
	}

	public void WaitForJob(int handle, TimeSpan timeout)
	{
		ISeedingService val = SeedingService;
		if (val == null)
		{
			((ILevelMessageLogger)searchLog.TraceTag(2397899u, "WaitForJob", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 514)).Monitorable("No SeedingService connected to this member.", new object[0]);
		}
		else
		{
			val.Wait(handle, timeout);
		}
	}

	public void AbortJob(int handle)
	{
		AbortJobWithReason(handle, null);
	}

	public void AbortJobWithReason(int handle, FailureCode reason)
	{
		ISeedingService val = SeedingService;
		if (val == null)
		{
			((ILevelMessageLogger)searchLog.TraceTag(2397900u, "AbortJobWithReason", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 532)).Monitorable("No SeedingService connected to this member. Could not abort job.", new object[0]);
		}
		else
		{
			val.Abort(handle, reason);
		}
	}

	public bool IsBackupRestoreJob(int handle)
	{
		ISeedingService val = SeedingService;
		if (val == null)
		{
			((ILevelMessageLogger)searchLog.TraceTag(2397901u, "IsBackupRestoreJob", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 545)).Monitorable("No SeedingService connected to this member. Can't determine whether this is a B/R job.", new object[0]);
			return false;
		}
		return SeedingService.IsBackupRestoreJob(handle);
	}

	public void AbortRunningBackupRestoreJobs()
	{
		AbortRunningBackupRestoreJobsWithReason(null);
	}

	public void AbortRunningBackupRestoreJobsWithReason(FailureCode reason)
	{
		((ILevelMessageLogger)searchLog.TraceTag(2397902u, "AbortRunningBackupRestoreJobsWithReason", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 560)).High("Aborting jobs for cluster member {0}.", new object[1] { myInfo.Name });
		if (SeedingService == null)
		{
			((ILevelMessageLogger)searchLog.TraceTag(2397903u, "AbortRunningBackupRestoreJobsWithReason", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 564)).Monitorable("No SeedingService connected to this member. Could not abort job.", new object[0]);
		}
		else
		{
			SeedingService.AbortAllBackupJobs(reason);
		}
	}

	public string[] DiskLocations()
	{
		if (SeedingService == null)
		{
			((ILevelMessageLogger)searchLog.TraceTag(3021010u, "DiskLocations", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 576)).Monitorable("No SeedingService connected to this member. Could not get disk locations.", new object[0]);
			return null;
		}
		return SeedingService.DiskLocations();
	}

	public long DiskSize()
	{
		if (SeedingService == null)
		{
			((ILevelMessageLogger)searchLog.TraceTag(3021011u, "DiskSize", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 589)).Monitorable("No SeedingService connected to this member. Could not get disk size.", new object[0]);
			return -1L;
		}
		return SeedingService.DiskSize();
	}

	public void MemberInvalidatedWithReason(FailureCode reason)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		reason = (FailureCode)(((object)reason) ?? ((object)new FailureCode((Severity)0)));
		((ILevelMessageLogger)searchLog.TraceTag(2397906u, "MemberInvalidatedWithReason", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 681)).Medium("Invalidating cluster member {0} due to issue: {1}", new object[2] { Name, reason });
		ULS.SendMappedEventTag(2101654u, (ULSEventBase)(object)ULSEvent.eventSearch_IndexCellInvalidated, new object[3]
		{
			ULS.LogSourceName,
			IndexSystemName,
			Name
		});
		bool flag;
		lock (mutex)
		{
			invalidReason = reason;
			flag = MaybeUpdateView();
		}
		if (flag)
		{
			NotifyStateChanged();
		}
	}

	private bool CriticalEnoughToSelfInvalidate(FailureCode issueReported)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return issueReported.AsCriticalAs(MinimumSeverityToSelfInvalidate);
	}

	private void ClearInvalidState()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		invalidReason = null;
		worstIssueSeen = new FailureCode((Severity)255);
	}

	public void IndexActivated(string indexName)
	{
		((ILevelMessageLogger)searchLog.TraceTag(2397907u, "IndexActivated", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 718)).Verbose("Index {0} activated", new object[1] { indexName });
		bool flag = false;
		lock (mutex)
		{
			if (seedingIndexes.Contains(indexName))
			{
				flag = RemoveSeeding(indexName);
			}
		}
		if (flag)
		{
			NotifyStateChanged();
		}
	}

	public void SeedingStarted(string indexName, string source)
	{
		((ILevelMessageLogger)searchLog.TraceTag(2397908u, "SeedingStarted", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 739)).Medium("Seeding started from {0} for index {1}", new object[2] { source, indexName });
		bool flag;
		lock (mutex)
		{
			ClearInvalidState();
			flag = AddSeeding(source, indexName);
		}
		if (flag)
		{
			NotifyStateChanged();
		}
	}

	public void SeedingEnded(string indexName)
	{
		((ILevelMessageLogger)searchLog.TraceTag(2397909u, "SeedingEnded", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 757)).High("Seeding ended for index {0}", new object[1] { indexName });
		bool flag;
		lock (mutex)
		{
			flag = (forceReadIndexingStateFromJournal = RemoveSeeding(indexName));
		}
		if (flag)
		{
			NotifyStateChanged();
		}
	}

	private bool AddSeeding(string source, string indexName)
	{
		if (seedingIndexes.Count > 0 && seedingState.SeedingSource != source)
		{
			((ILevelMessageLogger)searchLog.TraceTag(2397910u, "AddSeeding", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 776)).Unexpected("Seeding from two different sources ({0} and {1}) is not supported. Seed recovery may fail", new object[2] { seedingState.SeedingSource, source });
		}
		else
		{
			seedingState.SeedingSource = source;
		}
		seedingIndexes.Add(indexName);
		return MaybeUpdateView();
	}

	private bool RemoveSeeding(string indexName)
	{
		seedingIndexes.Remove(indexName);
		if (seedingIndexes.Count == 0)
		{
			seedingState.SeedingSource = null;
		}
		return MaybeUpdateView();
	}

	private void SetNewView(ClusterView newView)
	{
		currentView = newView;
		lastUpdate = DateTime.UtcNow;
		((ILevelMessageLogger)searchLog.TraceTag(2397911u, "SetNewView", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 808)).High("Cluster state updated: " + currentView, new object[0]);
	}

	private ClusterState ComputeNewState(string primary)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (Invalid)
		{
			return (ClusterState)4;
		}
		if (seedingIndexes.Count > 0)
		{
			return (ClusterState)3;
		}
		if (Name.Equals(primary))
		{
			return (ClusterState)1;
		}
		return (ClusterState)2;
	}

	private bool MaybeUpdateView()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		ClusterState val = ComputeNewState(currentView.Primary);
		if (val == currentView.State)
		{
			return false;
		}
		((ILevelMessageLogger)searchLog.TraceTag(7209292u, "MaybeUpdateView", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 855)).High("Internal state changed: {0} -> {1}", new object[2] { currentView.State, val });
		if ((int)val == 1)
		{
			progressTracker.IndexActivated(myInfo.Name, Interlocked.Read(ref lastGenerationCheckpointed));
		}
		SetNewView(currentView.WithNewState(val));
		return true;
	}

	private void NotifyStateChanged()
	{
		IEnumerable<IClusterStateViewListener> enumerable;
		lock (mutex)
		{
			enumerable = new List<IClusterStateViewListener>(listeners);
		}
		foreach (IClusterStateViewListener item in enumerable)
		{
			item.ClusterStateViewChanged();
		}
		clusterStateUpdated();
	}

	public void BeginGeneration(GenerationId generationId)
	{
	}

	public void GenerationPrepared(GenerationId preparedGeneration)
	{
		Interlocked.Exchange(ref lastGenerationPrepared, ((GenerationId)(ref preparedGeneration)).AsInt64());
	}

	public void GenerationRolledBack()
	{
		Interlocked.Exchange(ref lastGenerationPrepared, Interlocked.Read(ref lastGenerationCompleted));
	}

	public void GenerationComplete(GenerationId completedGeneration, double fillFraction)
	{
		Interlocked.Exchange(ref lastGenerationCompleted, ((GenerationId)(ref completedGeneration)).AsInt64());
	}

	public void CheckpointComplete(CheckpointId completedCheckpoint)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ref long location = ref lastGenerationCheckpointed;
		GenerationId lastGeneration = completedCheckpoint.LastGeneration;
		Interlocked.Exchange(ref location, ((GenerationId)(ref lastGeneration)).AsInt64());
		MaybeDeleteBackupFiles();
	}

	private void MaybeDeleteBackupFiles()
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (seedingState.SeedingHandle.HasValue)
		{
			((ILevelMessageLogger)searchLog.TraceTag(2397913u, "MaybeDeleteBackupFiles", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 926)).High("Not deleting backup files since we are sending seed.", new object[0]);
		}
		else if (progressTracker.KnowsAllMembers(currentView))
		{
			GenerationId lowWaterMark = progressTracker.LowWaterMark;
			GenerationId val = journal.ReleaseResources(lowWaterMark);
			((ILevelMessageLogger)searchLog.TraceTag(2397914u, "MaybeDeleteBackupFiles", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 933)).High(string.Concat("Released resources up to: ", val, (lowWaterMark != val) ? (" Adjusted from " + lowWaterMark) : string.Empty), new object[0]);
			progressTracker.Prune(val);
		}
		else
		{
			GenerationId val2 = journal.ReleaseResources(GenerationId.Genesis);
			((ILevelMessageLogger)searchLog.TraceTag(2397915u, "MaybeDeleteBackupFiles", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusteringMember\\IndexClusteringService.cs", 940)).High(string.Concat("Released resources up to seed generation only. Not all members known. Seed gen is ", val2, " Current low watermark is ", progressTracker.LowWaterMark), new object[0]);
		}
	}

	public void GenerationsAbandoned(GenerationId oldestGeneration)
	{
		Interlocked.Exchange(ref lastGenerationAbandoned, ((GenerationId)(ref oldestGeneration)).AsInt64() - 1);
	}

	public void JournalRecovered(GenerationId newestCompletedGenerationInJournal, GenerationId newestCompletedGenerationInCell, GenerationId newestPreparedGenerationInJournal)
	{
		Interlocked.Exchange(ref lastGenerationCompleted, ((GenerationId)(ref newestCompletedGenerationInCell)).AsInt64());
		Interlocked.Exchange(ref lastGenerationPrepared, ((GenerationId)(ref newestPreparedGenerationInJournal)).AsInt64());
	}

	public void JournalFilesDeleted(GenerationId firstGeneration)
	{
		Interlocked.Exchange(ref firstGenerationInJournal, ((GenerationId)(ref firstGeneration)).AsInt64());
	}
}
