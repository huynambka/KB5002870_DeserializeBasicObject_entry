using System;
using System.IO;
using System.Net.Sockets;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.JournalReceiver;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.FileTransfer;
using Microsoft.Ceres.SearchCore.Services.IndexSystem;
using Microsoft.Ceres.SearchCore.Utils;
using Microsoft.Ceres.SearchCore.Utils.Thread;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal class JournalShipperWorker : AbstractWorker, IJournalShipperWorker, IWorkerManaged, IWorker
{
	private readonly LogContext log;

	private readonly ClusterMemberInfo targetInfo;

	private readonly IFileTransferSender fileTransferSender;

	private readonly IProgressTracking progressTracking;

	private readonly IJournalBufferManager journalBufferManager;

	private readonly RetryGate<GenerationId, GenerationId> requestGate;

	private readonly int receiverId;

	private readonly int ulsHandle;

	private ITcpChannel currentChannel;

	public ReadBufferWrapper ReadBufferWrapper { get; private set; }

	public string TargetName => targetInfo.Name;

	public JournalShipperWorker(IIndexSystemComponent component, ClusterMemberInfo targetInfo, IFileTransferSender fileTransferSender, IJournalBufferManager journalBufferManager, IProgressTracking progressTracking, string name, int receiverId)
		: base(name, true)
	{
		log = LoggingUtils.GetLogger(((object)this).GetType(), component.IndexSystem, component.IndexCell);
		this.targetInfo = targetInfo;
		this.fileTransferSender = fileTransferSender;
		this.progressTracking = progressTracking;
		this.journalBufferManager = journalBufferManager;
		this.receiverId = receiverId;
		ulsHandle = ULS.PerfmonInstanceCreate((POIDBase)(object)POID.SearchCounterSet_JournalShipper, targetInfo.Name);
		ReadBufferWrapper = new ReadBufferWrapper(component);
		((AbstractWorker)this).EnableDangerousInterrupts();
		requestGate = new RetryGate<GenerationId, GenerationId>((Func<GenerationId, GenerationId>)ProcessRequest, (Func<GenerationId, GenerationId, bool>)((GenerationId g1, GenerationId g2) => ((GenerationId)(ref g1)).Equals(g2)), (Action<GenerationId>)null);
	}

	public void RequestGeneration(GenerationId generation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		requestGate.Invoke(generation);
	}

	private GenerationId ProcessRequest(GenerationId generationId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		journalBufferManager.RequestGeneration(receiverId, generationId, ReadBufferWrapper);
		return generationId;
	}

	protected override void DoWorkIteration()
	{
		if (!PrepareChannel())
		{
			((AbstractWorker)this).Sleep(10000);
			return;
		}
		try
		{
			SendNextJournalEntries();
		}
		catch (IOException e)
		{
			HandleCommunicationException(e);
		}
		catch (SocketException e2)
		{
			HandleCommunicationException(e2);
		}
		catch (TimeoutException e3)
		{
			HandleCommunicationException(e3);
		}
		catch (CommunicationException e4)
		{
			HandleCommunicationException(e4);
		}
	}

	protected override void DoFinally()
	{
		CloseConnection("thread stops");
		requestGate.Close();
	}

	protected override void DoStop()
	{
		ULS.SendTraceTag(4063583u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Stopping JournalShipper worker {0}, with buffer wrapper: {1} and target: {2}", new object[3]
		{
			((AbstractWorker)this).Name,
			ReadBufferWrapper,
			TargetName
		}));
		try
		{
			currentChannel.Abort();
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
			ULS.SendTraceTag(2401156u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.FormatE("Failed to abort channel when stopping thread", ex3));
		}
	}

	private void HandleCommunicationException(Exception e)
	{
		if (!((AbstractWorker)this).IsStopping)
		{
			if (log.IsVerboseExEnabled())
			{
				ULS.SendTraceTag(2401157u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.FormatE("Communication with active journal failed. Will await new connection.", e));
			}
			CloseConnection("communication failed: " + e.Message);
		}
	}

	private void CloseConnection(string reason)
	{
		if (currentChannel == null)
		{
			return;
		}
		ULS.SendTraceTag(2401158u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Closing channel because " + reason, new object[0]));
		try
		{
			currentChannel.Close();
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
			ULS.SendTraceTag(2401159u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE("Failed to close channel", ex3));
		}
		finally
		{
			currentChannel = null;
		}
	}

	private bool PrepareChannel()
	{
		if (currentChannel != null)
		{
			return true;
		}
		bool result = false;
		ULS.SendTraceTag(2401160u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Attempting to acquire channel from {0}", new object[1] { targetInfo }));
		try
		{
			currentChannel = fileTransferSender.InitiateConnection((FileTransferPurpose)1, targetInfo.HostIp, targetInfo.FileTransferPort, JournalShippingUtils.GetEndpointName(targetInfo));
			result = true;
		}
		catch (IOException e)
		{
			HandleConnectionException(e);
		}
		catch (SocketException e2)
		{
			HandleCommunicationException(e2);
		}
		return result;
	}

	private void HandleConnectionException(Exception e)
	{
		if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(2401161u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.FormatE("Failed to acquire channel from " + targetInfo, e));
		}
	}

	private void SendNextJournalEntries()
	{
		ReadBufferWrapper.WaitForProgress(out var currentSendMark, out var currentBufferMark, out var _, out var _);
		if (ReadBufferWrapper.Error)
		{
			SendErrorAndClose(ReadBufferWrapper.ErrorMessage, ReadBufferWrapper.Transient);
			return;
		}
		ChannelSerializer.WriteBoolean(currentChannel, false);
		ChannelSerializer.WriteInt32(currentChannel, currentBufferMark - currentSendMark);
		currentChannel.Write(ReadBufferWrapper.Buffer.InternalBuffer, currentSendMark, currentBufferMark - currentSendMark);
		currentChannel.Flush();
		ReadBufferWrapper.UpdateSendMark(currentBufferMark);
	}

	private void SendErrorAndClose(string msg, bool transient)
	{
		SendError(msg, transient);
		currentChannel.Close();
		currentChannel = null;
	}

	private void SendError(string msg, bool transient)
	{
		ChannelSerializer.WriteBoolean(currentChannel, true);
		ChannelSerializer.WriteBoolean(currentChannel, transient);
		ChannelSerializer.WriteString(currentChannel, msg);
		currentChannel.Flush();
	}

	public void UpdateProgress(UniqueGeneration generation)
	{
		progressTracking.RecordProgress(targetInfo.Name, generation);
	}

	public void PerfonInstanceSet(long lag)
	{
		ULS.PerfmonInstanceSet(ulsHandle, (PCIDBase)(object)PCID.JournalReplicationLag, lag);
	}
}
