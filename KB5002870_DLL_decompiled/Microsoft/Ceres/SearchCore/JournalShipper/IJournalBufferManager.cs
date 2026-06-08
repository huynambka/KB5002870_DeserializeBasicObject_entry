using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Journal;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal interface IJournalBufferManager
{
	void StartGeneration(GenerationId generationId);

	void JournalRecovered(GenerationId newestCompletedGenerationInJournal, GenerationId newestCompletedGenerationInCell);

	void AddJournalEntry(ushort id, IJournalEntry journalEntry);

	void RollbackGeneration(GenerationId generationId);

	void EndGeneration(GenerationId generationId);

	void RequestGeneration(int receiverId, GenerationId receiversLastGeneration, ReadBufferWrapper bufferWrapper);

	void CleanUp();
}
