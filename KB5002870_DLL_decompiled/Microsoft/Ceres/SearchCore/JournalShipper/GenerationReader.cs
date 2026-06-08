using System;
using Microsoft.Ceres.Common.IOBuffer.Buffer;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.IndexSystem;
using Microsoft.Ceres.SearchCore.Services.Journal;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal sealed class GenerationReader : IGenerationReader
{
	private readonly LogContext log;

	private readonly IJournalReader journalReader;

	private readonly IJournal journal;

	private readonly IndexingState indexingState;

	public GenerationReader(IIndexSystemComponent component, IJournalReader journalReader, IJournal journal, IndexingState indexingState)
	{
		log = LoggingUtils.GetLogger(GetType(), component.IndexSystem, component.IndexCell);
		this.journal = journal;
		this.journalReader = journalReader;
		this.indexingState = indexingState;
	}

	public UniqueGeneration ReadGenerationFromJournal(GenerationId requestGeneration, ReadBufferWrapper bufferWrapper, out DataBuffer overrideBuffer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		ForceJournalIfReadingFromLastGeneration(requestGeneration);
		overrideBuffer = null;
		try
		{
			PrepareWrapperForRead(requestGeneration, bufferWrapper);
			overrideBuffer = ReadIntoBuffer(requestGeneration, bufferWrapper);
			return bufferWrapper.ShippingHandle.LastGeneration;
		}
		catch (TruncatedJournalEntryException ex)
		{
			TruncatedJournalEntryException ex2 = ex;
			string errorMessage = string.Concat("JournalShipping fault: (", ((Exception)(object)ex2).GetType(), ") Error processing request: ", requestGeneration, ", Message: ", ((Exception)(object)ex2).Message);
			HandleError(bufferWrapper, transient: true, errorMessage);
		}
		catch (JournalException ex3)
		{
			JournalException ex4 = ex3;
			string errorMessage2 = string.Concat("JournalShipping fault: (", ((Exception)(object)ex4).GetType(), ") Error processing request: ", requestGeneration, ", Message: ", ((Exception)(object)ex4).Message);
			HandleError(bufferWrapper, transient: true, errorMessage2);
		}
		catch (StaleServiceReferenceException)
		{
			HandleError(bufferWrapper, transient: true, "Journal is stale");
		}
		return null;
	}

	private DataBuffer ReadIntoBuffer(GenerationId requestGeneration, ReadBufferWrapper bufferWrapper)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		DataBuffer result = null;
		bool flag = false;
		bool flag2 = false;
		DataBuffer val = bufferWrapper.Buffer;
		while (!flag && !flag2)
		{
			int num = bufferWrapper.ShippingHandle.ReadGenerationForShipping(requestGeneration, val, 0);
			if (num != -1)
			{
				int num2 = Math.Max(journalReader.MaximalGenerationSize, bufferWrapper.Buffer.Size);
				if (val.Size == num2)
				{
					string errorMessage = string.Concat("Generation ", requestGeneration, " is too large for shipping. Max size is: ", bufferWrapper.Buffer.Size);
					HandleError(bufferWrapper, transient: false, errorMessage);
					flag2 = true;
				}
				val = DataBuffer.Allocate(Math.Min(num2, val.Size * 2));
				result = val;
			}
			else
			{
				flag = true;
			}
		}
		return result;
	}

	private void PrepareWrapperForRead(GenerationId requestGeneration, ReadBufferWrapper bufferWrapper)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		bufferWrapper.DisposeHandleIfRollbackIsRequired(requestGeneration);
		if (bufferWrapper.ShippingHandle == null)
		{
			ULS.SendTraceTag(5866132u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Creating new shipping handle. Starting at generation: " + requestGeneration, new object[0]));
			bufferWrapper.ShippingHandle = journalReader.PrepareReadForShipping(requestGeneration);
		}
	}

	private void ForceJournalIfReadingFromLastGeneration(GenerationId requestGeneration)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (indexingState.LastGenerationInJournal == requestGeneration)
		{
			ULS.SendTraceTag(5866133u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Forcing journal so that the generation entry of generation {0} will be on disk before reading the generation.", new object[1] { requestGeneration }));
			journal.Force();
		}
	}

	private void HandleError(ReadBufferWrapper bufferWrapper, bool transient, string errorMessage)
	{
		if (!transient)
		{
			ULS.SendTraceTag(5866134u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format(errorMessage, new object[0]));
		}
		bufferWrapper.UpdateBuffer(null, error: true, transient, errorMessage, unblockOnError: false);
		bufferWrapper.DisposeHandle();
	}
}
