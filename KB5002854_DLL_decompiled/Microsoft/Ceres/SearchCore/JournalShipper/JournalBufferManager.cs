using System;
using System.Globalization;
using Microsoft.Ceres.Common.IOBuffer.Buffer;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.IndexSystem;
using Microsoft.Ceres.SearchCore.Services.Journal;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal sealed class JournalBufferManager : IJournalBufferManager
{
	private sealed class JournalBufferMutex
	{
	}

	private readonly LogContext log;

	private readonly IJournal journal;

	private readonly JournalBufferMutex journalBufferMutex = new JournalBufferMutex();

	private readonly IGenerationReader generationReader;

	private readonly JournalBuffers unsafeJournalBuffers;

	private readonly IndexingState unsafeIndexingState;

	private readonly IndexingCallbacks unsafeIndexingCallbacks;

	private TimeSpan noGenerationAvailableTimeout = TimeSpan.FromSeconds(60.0);

	internal TimeSpan NoGenerationAvailableTimeout
	{
		get
		{
			return noGenerationAvailableTimeout;
		}
		set
		{
			noGenerationAvailableTimeout = value;
		}
	}

	internal JournalBufferManager(IJournal journal, IJournalReader journalReader, IIndexSystemComponent component, IndexingState indexingState, IGenerationReader generationReader)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		log = LoggingUtils.GetLogger(GetType(), component.IndexSystem, component.IndexCell);
		unsafeIndexingState = indexingState;
		this.journal = journal;
		this.generationReader = generationReader;
		unsafeIndexingState.LastGenerationInJournal = journal.LastGenerationInJournal;
		unsafeJournalBuffers = new JournalBuffers(component, journalReader.GenerationBufferSize);
		unsafeIndexingCallbacks = new IndexingCallbacks(component, unsafeJournalBuffers, unsafeIndexingState, journalReader);
	}

	public void JournalRecovered(GenerationId newestCompletedGenerationInJournal, GenerationId newestCompletedGenerationInCell)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		lock (journalBufferMutex)
		{
			unsafeIndexingState.JournalRecovered(newestCompletedGenerationInJournal, newestCompletedGenerationInCell);
			WorkerMonitor.PulseAll((object)journalBufferMutex);
		}
	}

	public void StartGeneration(GenerationId generationId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(2401051u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Starting generation {0} at journalShipper", new object[1] { generationId }));
		lock (journalBufferMutex)
		{
			unsafeIndexingCallbacks.StartGeneration(generationId);
			WorkerMonitor.PulseAll((object)journalBufferMutex);
		}
	}

	public void AddJournalEntry(ushort id, IJournalEntry journalEntry)
	{
		lock (journalBufferMutex)
		{
			unsafeIndexingCallbacks.AddEntry(id, journalEntry);
		}
	}

	public void RollbackGeneration(GenerationId generationId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(2401054u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Rolling back generation {0}", new object[1] { generationId }));
		lock (journalBufferMutex)
		{
			unsafeIndexingCallbacks.RollbackGeneration(generationId);
		}
	}

	public void EndGeneration(GenerationId generationId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		lock (journalBufferMutex)
		{
			unsafeIndexingCallbacks.EndGeneration(generationId);
		}
	}

	public void RequestGeneration(int receiverId, GenerationId receiversLastGeneration, ReadBufferWrapper bufferWrapper)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(2401055u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Request with last gen: {0}", new object[1] { receiversLastGeneration }));
		GenerationId val;
		BufferBookkeeper bufferBookkeeper;
		bool readFromJournal;
		lock (journalBufferMutex)
		{
			val = UnsafeGetNextGenerationId(receiversLastGeneration);
			bufferBookkeeper = unsafeJournalBuffers.RequestNextGeneration(receiverId, receiversLastGeneration, val, bufferWrapper, out readFromJournal);
		}
		bool flag = false;
		bufferBookkeeper.Subscribe(receiverId, bufferWrapper);
		if (readFromJournal)
		{
			flag = ReadGenerationFromJournal(receiverId, receiversLastGeneration, bufferWrapper, val, bufferBookkeeper);
		}
		if (!flag)
		{
			ULS.SendTraceTag(2401089u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Finished processing request, nextgen: {0}", new object[1] { val }));
		}
		if (bufferWrapper.Error)
		{
			ULS.SendTraceTag(2401090u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Pulsing buffer wrapper due to error.", new object[0]));
			bufferWrapper.PulseError();
		}
	}

	private bool ReadGenerationFromJournal(int receiverId, GenerationId receiversLastGeneration, ReadBufferWrapper bufferWrapper, GenerationId nextGeneration, BufferBookkeeper newBuffer)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		int low = bufferWrapper.Buffer.Low;
		DataBuffer overrideBuffer;
		UniqueGeneration val = generationReader.ReadGenerationFromJournal(nextGeneration, bufferWrapper, out overrideBuffer);
		if (val == (UniqueGeneration)null || val.Generation > nextGeneration)
		{
			GenerationId val2 = DecideOnGenerationToRetry(bufferWrapper, nextGeneration, val);
			if (!bufferWrapper.Error || bufferWrapper.Transient)
			{
				ULS.SendTraceTag(2401058u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Detected gap in generation sequence, between {0} and {1} recursing with: {2}. (Last checkpoint: {3}, Fist generation: {4})", new object[5] { receiversLastGeneration, val, val2, journal.LastCheckpoint, journal.FirstGeneration }));
				bufferWrapper.Buffer.Low = low;
				ULS.SendTraceTag(2401059u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Removing stale buffer for non existing generation {0}", new object[1] { nextGeneration }));
				lock (journalBufferMutex)
				{
					unsafeJournalBuffers.FreeBuffer(nextGeneration);
				}
				RequestGeneration(receiverId, val2, bufferWrapper);
				result = true;
			}
			else
			{
				ULS.SendTraceTag(2401088u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Got premament error when requesting generation: {0}", new object[1] { receiversLastGeneration }));
			}
		}
		else
		{
			lock (journalBufferMutex)
			{
				newBuffer.OverrideBuffer(overrideBuffer);
				ULS.SendTraceTag(4063579u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Making new buffer available for generation: {0}, data buffer: {1}.", new object[2] { nextGeneration, newBuffer.CurrentDataBuffer }));
				unsafeJournalBuffers.PublishBuffer(nextGeneration, newBuffer);
				newBuffer.UpdateBookkeeper();
			}
		}
		return result;
	}

	private GenerationId DecideOnGenerationToRetry(ReadBufferWrapper bufferWrapper, GenerationId nextGeneration, UniqueGeneration actualGeneration)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		GenerationId val = nextGeneration;
		if (actualGeneration != (UniqueGeneration)null)
		{
			GenerationId generation = actualGeneration.Generation;
			val = GenerationId.op_Implicit(((GenerationId)(ref generation)).AsInt64() - 1);
		}
		if (actualGeneration == (UniqueGeneration)null && nextGeneration > journal.LastCheckpoint.LastGeneration && nextGeneration < journal.FirstGeneration)
		{
			bufferWrapper.ClearErrorStatus();
			val = journal.FirstGeneration;
			if (val > GenerationId.First)
			{
				val = GenerationId.op_Implicit(((GenerationId)(ref val)).AsInt64() - 1);
			}
		}
		return val;
	}

	private GenerationId UnsafeGetNextGenerationId(GenerationId receiversLastGeneration)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		UnsafeWaitForGenerationStarted(receiversLastGeneration, ((GenerationId)(ref receiversLastGeneration)).Next());
		return unsafeJournalBuffers.GetNextGenerationInBuffers(((GenerationId)(ref receiversLastGeneration)).Next());
	}

	private void UnsafeWaitForGenerationStarted(GenerationId receiversLastGeneration, GenerationId nextGeneration)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		while (!unsafeIndexingState.IsGenerationStarted(nextGeneration))
		{
			if (!WorkerMonitor.Wait((object)journalBufferMutex, NoGenerationAvailableTimeout))
			{
				throw new TimeoutException(string.Format(CultureInfo.InvariantCulture, "No new generation was produced in 60 seconds. Waited for next generation after: {0} - {1}, current generation is: {2}", new object[3] { receiversLastGeneration, nextGeneration, unsafeIndexingState.CurrentGeneration }));
			}
		}
	}

	public void RemoveReceiver(int receiverId)
	{
		lock (journalBufferMutex)
		{
			unsafeJournalBuffers.RemoveReceiver(receiverId);
		}
	}

	public void CleanUp()
	{
		lock (journalBufferMutex)
		{
			unsafeJournalBuffers.CleanUp();
		}
	}

	internal GenerationId GetNextGenerationId(GenerationId receiversLastGeneration)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		lock (journalBufferMutex)
		{
			return UnsafeGetNextGenerationId(receiversLastGeneration);
		}
	}
}
