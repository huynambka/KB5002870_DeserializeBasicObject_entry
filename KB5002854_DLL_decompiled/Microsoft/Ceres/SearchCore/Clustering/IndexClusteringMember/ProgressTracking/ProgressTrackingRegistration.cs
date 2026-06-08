using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Indexes;
using Microsoft.Ceres.SearchCore.Services.Journal;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusteringMember.ProgressTracking;

internal sealed class ProgressTrackingRegistration : IJournalBuilderRegistration, IJournalRegistration
{
	private sealed class VoidIssueReporter : IMemberIssueReporter
	{
		public bool ReportMemberIssue(FailureCode issue)
		{
			return false;
		}
	}

	private readonly LogContext log;

	private static readonly ProgressTrackingEntryFactory factory = new ProgressTrackingEntryFactory();

	private readonly ProgressTracker progressTracker;

	private byte checkpointed;

	public string Name => "ClusterProgressTracking";

	public string LogicalName => Name;

	public IJournalBuilderId BuilderId { get; set; }

	public RecoveryPhase RecoveryPhase => RecoveryPhase.Logical;

	public UniqueGeneration CheckpointedGeneration => UniqueGeneration.Armageddon;

	public IFactory<IJournalEntry> JournalEntryFactory => factory;

	public IMemberIssueReporter IssueReporter => (IMemberIssueReporter)(object)new VoidIssueReporter();

	public ProgressTrackingRegistration(ProgressTracker progressTracker, string indexSystemName)
	{
		log = LoggingUtils.GetLogger(GetType(), indexSystemName, (string)null);
		this.progressTracker = progressTracker;
	}

	public void OpenGeneration(GenerationId generation)
	{
	}

	public void RollbackGeneration()
	{
	}

	public void PrepareCloseGeneration(string primary)
	{
		if (Thread.VolatileRead(ref checkpointed) == 1)
		{
			ProgressTrackingEntry progressTrackingEntry = new ProgressTrackingEntry();
			progressTracker.PrepareEntry(progressTrackingEntry);
			progressTracker.JournalWriter.Add((IJournalEntry)(object)progressTrackingEntry, BuilderId);
			Thread.VolatileWrite(ref checkpointed, 0);
			ULS.SendTraceTag(2397919u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Setting checkpointed to 0, will not log progress untill next checkpoint.", new object[0]));
		}
	}

	public void CloseGeneration()
	{
	}

	public void GenerationAbandoned(GenerationId newestGeneration)
	{
	}

	public void CheckpointComplete(CheckpointId completedCheckpoint)
	{
	}

	public void StartRecovery(CheckpointId lastCheckpoint)
	{
	}

	public void RedoJournalEntry(IJournalEntry journalEntry)
	{
		progressTracker.Redo((ProgressTrackingEntry)(object)journalEntry);
	}

	public void EndRecovery()
	{
	}

	public void StartCheckpoint(CheckpointId checkpointId, string lastGenerationPrimary)
	{
		Thread.VolatileWrite(ref checkpointed, 1);
		ULS.SendTraceTag(2397920u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Setting checkpointed to 1, will log progress on next generation.", new object[0]));
		progressTracker.JournalWriter.CheckpointCompleted(BuilderId, checkpointId);
	}

	public void ResumeCheckpoint(CheckpointId checkpoint, string lastGenerationPrimary)
	{
		StartCheckpoint(checkpoint, lastGenerationPrimary);
	}
}
