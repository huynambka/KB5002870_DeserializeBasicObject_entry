using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.IndexSystem;
using Microsoft.Ceres.SearchCore.Services.Journal;
using Microsoft.Ceres.SearchCore.Services.JournalShipper;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal sealed class JournalShipper : IJournalStreamer, IJournalListener, IJournalStreamControl, IClusterStateViewListener
{
	private sealed class JournalStreamMutex
	{
	}

	private const long FragmentationSyncDelta = 2000L;

	private const int BehindSeedLagUpperLimit = 3000;

	private const int BehindSeedLowerLimit = 300;

	private const double BehindSeedLagFraction = 0.05;

	private readonly JournalStreamMutex journalStreamMutex = new JournalStreamMutex();

	private bool startedGeneration;

	private GenerationId highestGenerationInJournal = GenerationId.Genesis;

	private GenerationId highestGenerationInCell = GenerationId.Genesis;

	private GenerationId firstGenerationInJournal = GenerationId.Genesis;

	private readonly LogContext log;

	private readonly IJournalBufferManager journalBufferManager;

	private readonly ICallbackManager callbackManager;

	private readonly IIndexSystemComponent component;

	private readonly IJournalShipperWorkerManager shipperWorkerManager;

	private readonly IClusterStateView clusterStateView;

	private readonly IJournal journal;

	private readonly IJournalReader journalReader;

	public JournalShipper(IJournalShipperWorkerManager shipperWorkerManager, IJournalBufferManager journalBufferManager, IIndexSystemComponent component, IClusterStateView clusterStateView, IJournal journal, IJournalReader journalReader, ICallbackManager callbackManager)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		this.shipperWorkerManager = shipperWorkerManager;
		this.journalBufferManager = journalBufferManager;
		this.component = component;
		this.clusterStateView = clusterStateView;
		this.journal = journal;
		this.journalReader = journalReader;
		log = LoggingUtils.GetLogger(GetType(), component.IndexSystem, component.IndexCell);
		this.callbackManager = callbackManager;
	}

	public void AddJournalEntry(IJournalEntry journalEntry, ushort registraionId)
	{
		lock (journalStreamMutex)
		{
			if (!startedGeneration)
			{
				ULS.SendTraceTag(2401097u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Will not stream partial generations, ignoring stream entry. {0}", new object[1] { journalEntry }));
				return;
			}
		}
		journalBufferManager.AddJournalEntry(registraionId, journalEntry);
	}

	public TimeSpan WaitForGenerationReplication()
	{
		try
		{
			return callbackManager.AwaitPrepareGeneration();
		}
		catch (ThreadAbortException)
		{
			return TimeSpan.Zero;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(2401098u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.FormatE("Uncaught exception while waiting for replication", ex3));
			throw Extensions.PreserveStackTrace(ex3);
		}
	}

	public void GenerationStarted(GenerationId generationId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		startedGeneration = true;
		journalBufferManager.StartGeneration(generationId);
		callbackManager.StartGeneration(generationId);
	}

	public void GenerationRolledBack(GenerationId generationId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		journalBufferManager.RollbackGeneration(generationId);
		callbackManager.RollbackGeneration(generationId);
	}

	public void GenerationCompleted(GenerationId generationId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		journalBufferManager.EndGeneration(generationId);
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
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		lock (journalStreamMutex)
		{
			highestGenerationInJournal = completedGeneration;
			highestGenerationInCell = completedGeneration;
			WorkerMonitor.PulseAll((object)journalStreamMutex);
		}
	}

	public void CheckpointComplete(CheckpointId completedCheckpoint)
	{
	}

	public void GenerationsAbandoned(GenerationId oldestGeneration)
	{
	}

	public void JournalRecovered(GenerationId newestCompletedGenerationInJournal, GenerationId newestCompletedGenerationInCell, GenerationId newestPreparedGenerationInJournal)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		lock (journalStreamMutex)
		{
			highestGenerationInJournal = newestCompletedGenerationInJournal;
			highestGenerationInCell = newestCompletedGenerationInCell;
			journalBufferManager.JournalRecovered(newestCompletedGenerationInJournal, newestCompletedGenerationInCell);
			callbackManager.RecoveryFinished(newestCompletedGenerationInCell);
			WorkerMonitor.PulseAll((object)journalStreamMutex);
		}
		ULS.SendTraceTag(2401099u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Journal recovered callback: {0}", new object[1] { newestCompletedGenerationInJournal }));
	}

	public void JournalFilesDeleted(GenerationId firstGenerationInJournal)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		lock (journalStreamMutex)
		{
			this.firstGenerationInJournal = firstGenerationInJournal;
			WorkerMonitor.PulseAll((object)journalStreamMutex);
		}
	}

	public JournalStreamingRecoveryAction GetRecoveryAction(UniqueGeneration generationId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		GenerationId lastPreparedGeneration = journal.LastPreparedGeneration;
		GenerationId lastGeneration = journal.LastGeneration;
		if (lastPreparedGeneration == generationId.Generation && lastGeneration != lastPreparedGeneration)
		{
			string generationPrimary = journal.GetGenerationPrimary(lastPreparedGeneration);
			if (generationPrimary != generationId.Origin)
			{
				ULS.SendTraceTag(2401104u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Origin missmatch between mine: {0} and request: {1}, decided to rollback.", new object[2]
				{
					(object)new UniqueGeneration(lastPreparedGeneration, generationPrimary),
					generationId
				}));
				return (JournalStreamingRecoveryAction)2;
			}
			ULS.SendTraceTag(2401105u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("I still have generation {0} as prepared, cannot decide about recovery.", new object[1] { lastPreparedGeneration }));
			return (JournalStreamingRecoveryAction)1;
		}
		if (lastGeneration >= generationId.Generation && journal.GetGenerationPrimary(generationId.Generation) == generationId.Origin)
		{
			ULS.SendTraceTag(2401106u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Decided to commit generation: {0}", new object[1] { generationId }));
			return (JournalStreamingRecoveryAction)3;
		}
		ULS.SendTraceTag(2401107u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Decided to roll back generation: {0}", new object[1] { generationId }));
		return (JournalStreamingRecoveryAction)2;
	}

	public int RegisterJournalStreamReciever(string cellName, UniqueGeneration lastCompletedGeneration)
	{
		int result = -2;
		ReadBufferWrapper readBufferWrapper = new ReadBufferWrapper(component);
		if (ValidateStreamer(lastCompletedGeneration, readBufferWrapper))
		{
			result = shipperWorkerManager.AddJournalShipperWorker(cellName);
		}
		return result;
	}

	public void UnRegisterJournalStreamReceiver(int receiverId)
	{
		if (shipperWorkerManager.TryGetShipper(receiverId, out var shipperWorker))
		{
			ULS.SendTraceTag(2401108u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Unregistering journal receiver {0}", new object[1] { receiverId }));
			callbackManager.UnRegisteredReceiver(shipperWorker.TargetName, receiverId);
			shipperWorkerManager.RemoveJournalShipperWorker(shipperWorker);
		}
		else
		{
			ULS.SendTraceTag(2401109u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Could not unregister journal reciver {0} because it does not exist.", new object[1] { receiverId }));
		}
	}

	public GenerationResponseWrapper RequestGeneration(int receiverId, UniqueGeneration completedGeneration)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			GenerationId val = CalculateSyncronizationThreshold();
			if (!UpdateReceiverProgress(receiverId, completedGeneration, out var message, out var intermittent))
			{
				return new GenerationResponseWrapper(true, intermittent, message, val, (IDictionary<string, ushort>)null);
			}
			if (shipperWorkerManager.TryGetShipper(receiverId, out var shipperWorker))
			{
				shipperWorker.RequestGeneration(completedGeneration.Generation);
				IDictionary<string, ushort> logicalRegistrationMapping = journalReader.LogicalRegistrationMapping;
				return new GenerationResponseWrapper(false, false, (string)null, val, logicalRegistrationMapping);
			}
			string text = $"Got request for generation {completedGeneration} from receiver {receiverId}, but it does not exist";
			ULS.SendTraceTag(2401111u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format(text, new object[0]));
			return new GenerationResponseWrapper(true, true, text, val, (IDictionary<string, ushort>)null);
		}
		catch (TimeoutException ex)
		{
			throw Extensions.PreserveStackTrace((Exception)ex);
		}
		catch (ThreadAbortException)
		{
			return default(GenerationResponseWrapper);
		}
		catch (ThreadInterruptedException ex3)
		{
			ULS.SendTraceTag(35398794u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.FormatE("Got Thread Interrupt exception while requesting generation.", (Exception)ex3));
			return default(GenerationResponseWrapper);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(2401110u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.FormatE("Got exception while requesting generation.", ex5));
			throw Extensions.PreserveStackTrace(ex5);
		}
	}

	private GenerationId CalculateSyncronizationThreshold()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		long num = ((GenerationId)(ref highestGenerationInJournal)).AsInt64();
		GenerationId genesis = GenerationId.Genesis;
		if (num == ((GenerationId)(ref genesis)).AsInt64())
		{
			return GenerationId.Genesis;
		}
		long num2 = ((GenerationId)(ref highestGenerationInJournal)).AsInt64() - 2000;
		GenerationId first = GenerationId.First;
		if (num2 < ((GenerationId)(ref first)).AsInt64())
		{
			return GenerationId.Genesis;
		}
		return new GenerationId(num2);
	}

	public void GenerationPrepared(int streamerId, GenerationId currentPreparedGeneration)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(2401113u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Generation prepared callback {0} from {1}.", new object[2] { currentPreparedGeneration, streamerId }));
		callbackManager.GenerationPrepared(currentPreparedGeneration, streamerId);
	}

	private bool UpdateReceiverProgress(int streamerId, UniqueGeneration requestGeneration, out string message, out bool intermittent)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		message = null;
		intermittent = true;
		if (!shipperWorkerManager.TryGetShipper(streamerId, out var shipperWorker))
		{
			message = string.Format(CultureInfo.InvariantCulture, "Got request for generation {0} from receiver {1}, but it does not exist", new object[2] { requestGeneration, streamerId });
			ULS.SendTraceTag(2401115u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format(message, new object[0]));
			return false;
		}
		callbackManager.GenerationEnded(requestGeneration.Generation, streamerId);
		GenerationId generation = requestGeneration.Generation;
		if (!((GenerationId)(ref generation)).Equals(GenerationId.Genesis))
		{
			long lag;
			lock (journalStreamMutex)
			{
				long num = ((GenerationId)(ref highestGenerationInCell)).AsInt64();
				GenerationId generation2 = requestGeneration.Generation;
				lag = num - ((GenerationId)(ref generation2)).AsInt64();
			}
			shipperWorker.UpdateProgress(requestGeneration);
			shipperWorker.PerfonInstanceSet(lag);
			if (ShouldInitiateSeed(requestGeneration.Generation))
			{
				message = string.Format(CultureInfo.InvariantCulture, "Receiver {0} is too far behind ({1}, {2}). Initiating seed.", new object[3] { streamerId, requestGeneration, highestGenerationInJournal });
				ULS.SendTraceTag(2401114u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format(message, new object[0]));
				intermittent = false;
				return false;
			}
		}
		return true;
	}

	internal bool ShouldInitiateSeedOld(GenerationId generationId)
	{
		double num = ((GenerationId)(ref highestGenerationInCell)).AsInt64() - ((GenerationId)(ref generationId)).AsInt64();
		double num2 = num / (double)((GenerationId)(ref highestGenerationInCell)).AsInt64();
		if (num > 300.0)
		{
			if (!(num2 > 0.05))
			{
				return num > 3000.0;
			}
			return true;
		}
		return false;
	}

	private bool ShouldInitiateSeed(GenerationId generationId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (Flighting.IsFeatureEnabled("TWSJournalBackupLimit"))
		{
			return TooFarBehindPoint() >= generationId;
		}
		return ShouldInitiateSeedOld(generationId);
	}

	public GenerationId TooFarBehindPoint()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (((GenerationId)(ref highestGenerationInCell)).Equals(GenerationId.Genesis))
		{
			return GenerationId.Genesis;
		}
		long num = ((GenerationId)(ref highestGenerationInCell)).AsInt64() - 300;
		double val = (double)((GenerationId)(ref highestGenerationInCell)).AsInt64() - 0.05 * (double)((GenerationId)(ref highestGenerationInCell)).AsInt64();
		long num2 = ((GenerationId)(ref highestGenerationInCell)).AsInt64() - 3000;
		long num3 = Convert.ToInt64(Math.Min(num, Math.Max(val, num2))) - 1;
		if (num3 < 0)
		{
			return GenerationId.Genesis;
		}
		return GenerationId.op_Implicit(num3);
	}

	private bool ValidateStreamer(UniqueGeneration requestGeneration, ReadBufferWrapper readBufferWrapper)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(2401117u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Validation streamer with generation: {0}", new object[1] { requestGeneration }));
		if (highestGenerationInJournal == GenerationId.Genesis && requestGeneration.Generation < highestGenerationInCell)
		{
			ULS.SendTraceTag(2401118u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Journal is empty and request {0} is for generation older than index cell progress {1}", new object[2] { requestGeneration, highestGenerationInCell }));
			return false;
		}
		if (requestGeneration.Generation < firstGenerationInJournal)
		{
			UniqueGeneration lastGenerationAtRegistrations = journal.LastGenerationAtRegistrations;
			if (requestGeneration == lastGenerationAtRegistrations)
			{
				ULS.SendTraceTag(2401119u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Requested generation {0} is older than the first generation in journal, but equal to the last generation in the index {1} this is a valid starting point.", new object[2] { requestGeneration, lastGenerationAtRegistrations }));
				return true;
			}
			ULS.SendTraceTag(8935498u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Requested generation {0} is older than the first generation in journal, and different from the last generation in the index {1} this is not a valid starting point.", new object[2] { requestGeneration, lastGenerationAtRegistrations }));
			return false;
		}
		if (!requestGeneration.Equals(UniqueGeneration.Genesis))
		{
			readBufferWrapper.DisposeHandleIfRollbackIsRequired(requestGeneration.Generation);
			readBufferWrapper.MakeNewShippingHandleIfRequired(requestGeneration.Generation, journalReader);
			UniqueGeneration val;
			try
			{
				val = readBufferWrapper.GetPrimary(requestGeneration.Generation);
			}
			catch (JournalException ex)
			{
				JournalException ex2 = ex;
				ULS.SendTraceTag(2401120u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.FormatE(string.Format(CultureInfo.InvariantCulture, "Journal has been truncated, the requested generation {0} is not in journal, the first generation in journal is: {1}", new object[2] { requestGeneration, firstGenerationInJournal }), (Exception)(object)ex2));
				val = null;
			}
			if (val == (UniqueGeneration)null)
			{
				ULS.SendTraceTag(2401121u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Requested generation {0} could not be found in journal, too old?", new object[1] { requestGeneration }));
				readBufferWrapper.DisposeHandle();
				return false;
			}
			string origin = val.Origin;
			if (requestGeneration.Origin != origin)
			{
				ULS.SendTraceTag(2401122u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Origin missmatch receiver generation is: {0}, local primary is: {1}", new object[2] { requestGeneration, val }));
				return false;
			}
		}
		else if (journal.GetGenerationPrimary(GenerationId.First) == null && highestGenerationInCell != GenerationId.Genesis)
		{
			ULS.SendTraceTag(2409310u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("We don't have the generation 0 in the journal, and it was not the last discarded checkpoint", new object[0]));
			return false;
		}
		return true;
	}

	public void ClusterStateViewChanged()
	{
		ULS.SendTraceTag(2401123u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Cluster changed, updating journal shipper workers.", new object[0]));
		callbackManager.RefreshReplicationStatus();
		shipperWorkerManager.RemoveStaleShippers();
	}

	public void Close()
	{
		shipperWorkerManager.StopAndClose();
		callbackManager.Close();
		if (clusterStateView != null)
		{
			clusterStateView.UnregisterClusterViewListener((IClusterStateViewListener)(object)this);
		}
		if (journal != null)
		{
			try
			{
				journal.RemoveListener((IJournalListener)(object)this);
				journal.RemoveJournalStreamer((IJournalStreamer)(object)this);
			}
			catch (StaleServiceReferenceException)
			{
				ULS.SendTraceTag(2401152u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Did not unregister at journal. Journal is closed.", new object[0]));
			}
		}
		journalBufferManager.CleanUp();
	}
}
