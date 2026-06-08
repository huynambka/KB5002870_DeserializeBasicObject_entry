using System;
using Microsoft.Ceres.SearchCore.Services;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal sealed class IndexingState
{
	private readonly AtomicGenerationId lastGeneration = new AtomicGenerationId(GenerationId.Genesis);

	private readonly AtomicGenerationId currentGeneration = new AtomicGenerationId(GenerationId.Genesis);

	private readonly AtomicGenerationId lastGenerationCompletedInJournal = new AtomicGenerationId(GenerationId.Genesis);

	public GenerationId CurrentGeneration => currentGeneration.Generation;

	public GenerationId LastGenerationInJournal
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return lastGenerationCompletedInJournal.Generation;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			lastGenerationCompletedInJournal.Generation = value;
		}
	}

	public bool IsGenerationStarted(GenerationId nextGeneration)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return nextGeneration <= currentGeneration.Generation;
	}

	public void JournalRecovered(GenerationId newestCompletedGenerationInJournal, GenerationId newestCompletedGenerationInCell)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		lastGeneration.Generation = newestCompletedGenerationInCell;
		lastGenerationCompletedInJournal.Generation = newestCompletedGenerationInJournal;
		currentGeneration.Generation = GenerationId.op_Implicit(Math.Max(((GenerationId)(ref newestCompletedGenerationInJournal)).AsInt64(), ((GenerationId)(ref newestCompletedGenerationInCell)).AsInt64()));
	}

	public void StartGeneration(GenerationId generationId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		currentGeneration.Generation = generationId;
	}

	public void RollbackGeneration()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		currentGeneration.Generation = lastGeneration.Generation;
	}

	public void EndGeneration(GenerationId generationId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		currentGeneration.Generation = generationId;
		lastGeneration.Generation = generationId;
		lastGenerationCompletedInJournal.Generation = generationId;
	}
}
