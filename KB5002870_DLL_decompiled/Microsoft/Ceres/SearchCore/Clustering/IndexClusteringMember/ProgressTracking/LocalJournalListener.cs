using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Journal;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusteringMember.ProgressTracking;

internal sealed class LocalJournalListener : IJournalListener
{
	private readonly ProgressTracker progressTracker;

	private readonly string name;

	private readonly string cellName;

	public LocalJournalListener(ProgressTracker progressTracker, string name, string cellName)
	{
		this.progressTracker = progressTracker;
		this.name = name;
		this.cellName = cellName;
	}

	public void BeginGeneration(GenerationId generationId)
	{
	}

	public void GenerationPrepared(GenerationId preparedGeneration)
	{
	}

	public void GenerationRolledBack()
	{
	}

	public void GenerationComplete(GenerationId completedGeneration, double fillFraction)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		progressTracker.RecordProgress(name, new UniqueGeneration(completedGeneration, cellName));
	}

	public void CheckpointComplete(CheckpointId completedCheckpoint)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		progressTracker.RecordProgress(name, new UniqueGeneration(completedCheckpoint.LastGeneration, cellName));
	}

	public void GenerationsAbandoned(GenerationId oldestGeneration)
	{
	}

	public void JournalRecovered(GenerationId newestCompletedGenerationInJournal, GenerationId newestCompletedGenerationInCell, GenerationId newestPreparedGenerationInJournal)
	{
	}

	public void JournalFilesDeleted(GenerationId firstGenerationInJournal)
	{
	}
}
