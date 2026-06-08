using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.IndexSystem;
using Microsoft.Ceres.SearchCore.Services.Journal;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal sealed class IndexingCallbacks
{
	private readonly LogContext log;

	private readonly IndexingState indexingState;

	private readonly IJournalReader journalReader;

	private readonly JournalBuffers journalBuffers;

	public IndexingCallbacks(IIndexSystemComponent component, JournalBuffers journalBuffers, IndexingState indexingState, IJournalReader journalReader)
	{
		log = LoggingUtils.GetLogger(GetType(), component.IndexSystem, component.IndexCell);
		this.indexingState = indexingState;
		this.journalReader = journalReader;
		this.journalBuffers = journalBuffers;
	}

	public void StartGeneration(GenerationId generationId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		BufferBookkeeper bufferForNewGeneration = journalBuffers.GetBufferForNewGeneration(generationId);
		indexingState.StartGeneration(generationId);
		ULS.SendTraceTag(5866135u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Publishing new buffer for generation {0}: {1}.", new object[2] { generationId, bufferForNewGeneration.CurrentDataBuffer }));
	}

	public void AddEntry(ushort id, IJournalEntry journalEntry)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (!journalBuffers.TryGetBuffer(indexingState.CurrentGeneration, out var bufferBookkeeper))
		{
			ULS.SendTraceTag(5866136u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Ignoring {0} with generationId {1} because this generation has not been opened on the shipper.", new object[2]
			{
				((object)journalEntry).GetType().FullName,
				journalEntry.Generation
			}));
		}
		else
		{
			bufferBookkeeper.AddJournalEntry(id, journalEntry, journalReader.GetJournalRefSerializer());
		}
	}

	public void RollbackGeneration(GenerationId generationId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (journalBuffers.TryGetBuffer(generationId, out var bufferBookkeeper))
		{
			bufferBookkeeper.RollbackGeneration();
		}
		if (generationId == indexingState.CurrentGeneration)
		{
			indexingState.RollbackGeneration();
		}
	}

	public void EndGeneration(GenerationId generationId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (journalBuffers.TryGetBuffer(generationId, out var bufferBookkeeper))
		{
			bufferBookkeeper.EndGeneration();
		}
		indexingState.EndGeneration(generationId);
	}
}
