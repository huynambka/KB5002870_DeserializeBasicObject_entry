using System;
using System.IO;
using System.Threading;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.Common.Utils.Concurrent.Reactor;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services.FileTransfer;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Seeding;

internal sealed class SeedReceiver : IFileTransferReceiver, IDisposable
{
	private class SeedReceiverMutex
	{
	}

	private class ConnectionInfo
	{
		public ITcpChannel channel;

		public SeedMessage initialMessage;

		public SeedHeader initialHeader;

		public ConnectionInfo(ITcpChannel tcpChannel, SeedMessage message, SeedHeader header)
		{
			channel = tcpChannel;
			initialMessage = message;
			initialHeader = header;
		}
	}

	private readonly LogContext log;

	private readonly SeedReceiverMutex currentChannelMutex = new SeedReceiverMutex();

	private static readonly byte[] accept = new byte[1] { 101 };

	private static readonly byte[] reject = new byte[1] { 102 };

	private readonly IComponentManagerSelf manager;

	private readonly ISeedTarget target;

	private readonly ISeedIo seedIo;

	private ConnectionInfo currentConnection;

	private readonly IReactor<ConnectionInfo> reactor;

	private TimeSpan abortSeedTimeout = TimeSpan.FromMinutes(30.0);

	private TimeSpan abortConnectionTimeout = TimeSpan.FromMinutes(5.0);

	private DelayedInvoker<int> delayedInvoker;

	private SeedHeader header;

	private bool disposed;

	public string RecipientId { get; private set; }

	public SeedReceiver(string id, IComponentManagerSelf manager, ISeedTarget target, ISeedIo seedIo, string indexSystemName)
	{
		log = LoggingUtils.GetLogger(GetType(), indexSystemName, (string)null);
		RecipientId = id;
		this.manager = manager;
		this.target = target;
		this.seedIo = seedIo;
		reactor = (IReactor<ConnectionInfo>)(object)new Reactor<ConnectionInfo>((Action<ConnectionInfo>)ProcessConnection, (Action<ConnectionInfo, Exception>)ConnectionErrorHandler, (IReactorQueue<ConnectionInfo>)(object)new FifoReactorQueue<ConnectionInfo>(), (IReactorPolicy<ConnectionInfo>)(object)new SingleWorkerReactorPolicy<ConnectionInfo>());
		delayedInvoker = new DelayedInvoker<int>((Action<int>)AbortSeeding, (Action<int, Exception>)AbortErrorHandler);
	}

	public string GetCurrentSeedSource()
	{
		lock (currentChannelMutex)
		{
			return (currentConnection != null) ? currentConnection.initialHeader.Source : null;
		}
	}

	public void ConnectionInitiated(ITcpChannel channel)
	{
		lock (currentChannelMutex)
		{
			SeedMessage message = ReadMessage(channel);
			SeedHeader seedHeader = ReadInitialHeader(channel, message);
			ConnectionInfo connectionInfo = new ConnectionInfo(channel, message, seedHeader);
			if (HandleDuplicatedConnection(connectionInfo))
			{
				return;
			}
			try
			{
				currentConnection = connectionInfo;
				reactor.RunAsync(connectionInfo);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(6358296u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.FormatE("Rejecting connection because we are shutting down", (Exception)ex));
				RejectConnection(channel);
			}
		}
	}

	private bool HandleDuplicatedConnection(ConnectionInfo connection)
	{
		if (currentConnection != null)
		{
			if (connection.initialHeader != null && connection.initialHeader.Repartitioning)
			{
				ULS.SendTraceTag(2401501u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Cannot handle more than one connection. Rejecting the new connection because we are repartitioning.", new object[0]));
				RejectConnection(connection.channel);
				return true;
			}
			ULS.SendTraceTag(2401503u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Cannot handle more than one connection. Aborting the old connection.", new object[0]));
			if (!TryReplaceCurrentChannel(connection.channel))
			{
				return true;
			}
		}
		return false;
	}

	private bool TryReplaceCurrentChannel(ITcpChannel newChannel)
	{
		DateTime dateTime = DateTime.UtcNow + abortConnectionTimeout;
		currentConnection.channel.Abort();
		do
		{
			TimeSpan timeSpan = dateTime - DateTime.UtcNow;
			if (timeSpan > TimeSpan.Zero)
			{
				WorkerMonitor.Wait((object)currentChannelMutex, timeSpan);
			}
		}
		while (currentConnection != null && DateTime.UtcNow < dateTime);
		if (currentConnection != null)
		{
			ULS.SendTraceTag(2401504u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Old connection was not freed after {0} minutes. Failing component to force restart", new object[1] { abortConnectionTimeout.TotalMinutes }));
			if (newChannel != null)
			{
				RejectConnection(newChannel);
			}
			((IComponentManagerCommon)manager).Fail("Old seed connection was never freed.");
			return false;
		}
		return true;
	}

	private void RejectConnection(ITcpChannel channel)
	{
		try
		{
			Reject(channel);
			channel.Close();
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(2401502u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE("Got error while rejecting and closing channel. Ignoring", (Exception)ex));
		}
	}

	private static SeedHeader ReadInitialHeader(ITcpChannel channel, SeedMessage message)
	{
		switch (message)
		{
		case SeedMessage.Initiate:
		case SeedMessage.Continue:
		case SeedMessage.InitiateRepartitionSeeding:
		case SeedMessage.InitiateVersioned:
		case SeedMessage.ContinueVersioned:
			return SeedHeader.ReadFrom(message, channel);
		default:
			return null;
		}
	}

	private void ConnectionErrorHandler(ConnectionInfo channelInfo, Exception exception)
	{
		try
		{
			ULS.SendTraceTag(2401506u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.FormatE("Got error while processing seed connection (failing component)", exception));
			RejectAndClose(currentConnection.channel);
		}
		catch (ThreadInterruptedException ex)
		{
			throw Extensions.PreserveStackTrace((Exception)ex);
		}
		finally
		{
			((IComponentManagerCommon)manager).Fail("Got error while processing seed connection", exception);
		}
	}

	private void AbortErrorHandler(int dummy, Exception exception)
	{
		ULS.SendTraceTag(2401507u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.FormatE("Got error in abort timeout thread", exception));
	}

	internal bool Abort(TimeSpan timeout)
	{
		if (reactor.CloseAbortAndWait(timeout))
		{
			return delayedInvoker.CloseAbortAndWait(timeout);
		}
		return false;
	}

	internal bool Wait(TimeSpan timeout)
	{
		if (reactor.CloseAndWait(timeout))
		{
			return delayedInvoker.CloseAndWait(timeout);
		}
		return false;
	}

	internal void SetAbortConnectionTimeout(TimeSpan newAbortConnectionTimeout)
	{
		abortConnectionTimeout = newAbortConnectionTimeout;
	}

	private void AbortSeeding(int dummy)
	{
		ULS.SendTraceTag(2401536u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Timed out while waiting for continue message. Seeding will be aborted.", new object[0]));
		target.AbortSeeding();
	}

	private void ProcessConnection(ConnectionInfo connectionInfo)
	{
		try
		{
			if (ReceiveInitiateOrContinue(connectionInfo))
			{
				while (ReceiveChunkOrComplete(connectionInfo.channel))
				{
				}
			}
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(2401537u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.FormatE("Error while receiving index files", (Exception)ex));
			Close(connectionInfo.channel);
		}
		finally
		{
			lock (currentChannelMutex)
			{
				currentConnection = null;
				WorkerMonitor.PulseAll((object)currentChannelMutex);
			}
		}
	}

	private bool ReceiveInitiateOrContinue(ConnectionInfo connectionInfo)
	{
		SeedMessage initialMessage = connectionInfo.initialMessage;
		switch (initialMessage)
		{
		case SeedMessage.Continue:
		case SeedMessage.ContinueVersioned:
			return HandleContinue(connectionInfo.initialHeader, connectionInfo.channel);
		case SeedMessage.Initiate:
		case SeedMessage.InitiateRepartitionSeeding:
		case SeedMessage.InitiateVersioned:
			return HandleInitiate(connectionInfo.initialHeader, connectionInfo.channel);
		default:
			ULS.SendTraceTag(2401538u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format(string.Concat("Expected initiate or continue message, got ", initialMessage, ". Aborting connection"), new object[0]));
			RejectAndClose(connectionInfo.channel);
			return false;
		}
	}

	private bool ReceiveChunkOrComplete(ITcpChannel channel)
	{
		SeedMessage seedMessage = ReadMessage(channel);
		switch (seedMessage)
		{
		case SeedMessage.Complete:
			return HandleComplete(channel);
		case SeedMessage.Chunk:
			return HandleChunk(channel);
		default:
			ULS.SendTraceTag(2401539u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format(string.Concat("Expected chunk or complete message, got ", seedMessage, ". Aborting connection"), new object[0]));
			RejectAndClose(channel);
			return false;
		}
	}

	private bool HandleInitiate(SeedHeader newHeader, ITcpChannel channel)
	{
		delayedInvoker.AbortInvoke();
		header = newHeader;
		if (!PrepareSeedingCleanup(channel))
		{
			return false;
		}
		if (!target.InitiateSeeding((ISeedHeader)(object)header))
		{
			ULS.SendTraceTag(2401541u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("InitiateSeeding was not accepted by the index plugin. Repartitioning: " + header.Repartitioning, new object[0]));
			RejectAndClose(channel);
			return false;
		}
		ULS.SendTraceTag(2401542u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("InitiateSeeding was accepted by the index plugin. Repartitioning: " + header.Repartitioning, new object[0]));
		Accept(channel);
		return true;
	}

	private bool PrepareSeedingCleanup(ITcpChannel channel)
	{
		if (target.IsSeeding())
		{
			if (header.Repartitioning)
			{
				ULS.SendTraceTag(2401544u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Got repartition initiate message while already seeding. Aborting received job", new object[0]));
				RejectAndClose(channel);
				return false;
			}
			ULS.SendTraceTag(2401540u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Got initiate message while already seeding. Aborting current job", new object[0]));
			target.AbortSeeding();
		}
		return true;
	}

	private bool HandleContinue(SeedHeader newHeader, ITcpChannel channel)
	{
		if (header != null && header.HeaderVersion == 0 && header.Repartitioning)
		{
			newHeader.Repartitioning = header.Repartitioning;
		}
		if (header == null || !header.Equals(newHeader))
		{
			ULS.SendTraceTag(2401547u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Got continue message with differing headers ({0}) vs ({1}). Aborting connection", new object[2] { newHeader, header }));
			RejectAndClose(channel);
			return false;
		}
		ULS.SendTraceTag(2401548u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Received continue message", new object[0]));
		delayedInvoker.AbortInvoke();
		Accept(channel);
		return true;
	}

	private bool HandleChunk(ITcpChannel channel)
	{
		if (!target.IsSeeding())
		{
			ULS.SendTraceTag(2401549u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Got Chunk message while not seeding. Aborting the seed operation.", new object[0]));
			RejectAndClose(channel);
			return false;
		}
		int num = (int)ChannelSerializer.ReadInt64(channel);
		byte[] array = new byte[num];
		channel.ReadChunk(array, 0, num);
		SeedChunkInfo val = SerializerHelper.Deserialize(array);
		long size = val.Size;
		ULS.SendTraceTag(2401550u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Sending chunk {0} to the index plugin", new object[1] { val }));
		IInputStream val2 = seedIo.OpenTcpInputStream(channel, size);
		try
		{
			if (!target.WriteChunk(val, val2, (Action<long>)null))
			{
				ULS.SendTraceTag(2401551u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("WriteChunk was not accepted by the index plugin. Aborting the seed operation.", new object[0]));
				RejectAndClose(channel);
				return false;
			}
			if (log.IsVerboseExEnabled())
			{
				ULS.SendTraceTag(2401552u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("WriteChunk was accepted by the index plugin.", new object[0]));
			}
			if (!val2.WaitForCompletion())
			{
				ULS.SendTraceTag(2401553u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Chunk was not fully read by the target. Closing the connection and waiting for continue", new object[0]));
				Close(channel);
				return false;
			}
			if (log.IsVerboseExEnabled())
			{
				ULS.SendTraceTag(2401554u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Index plugin has finished reading the chunk.", new object[0]));
			}
			Accept(channel);
			return true;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private bool HandleComplete(ITcpChannel channel)
	{
		try
		{
			if (!target.IsSeeding())
			{
				ULS.SendTraceTag(2401555u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Got complete message while not seeding. Ignoring (probably duplicate).", new object[0]));
				Accept(channel);
			}
			else if (!target.SeedingComplete(ChannelSerializer.ReadGeneration(channel)))
			{
				ULS.SendTraceTag(2401556u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("SeedingComplete was not accepted by the index plugin", new object[0]));
				RejectAndClose(channel);
			}
			else
			{
				ULS.SendTraceTag(2401557u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("SeedingComplete was accepted by the index plugin", new object[0]));
				Accept(channel);
			}
		}
		finally
		{
			if (channel != null)
			{
				channel.Close();
			}
		}
		return false;
	}

	private SeedMessage ReadMessage(ITcpChannel channel)
	{
		byte[] array = new byte[1];
		channel.ReadChunk(array, 0, 1);
		SeedMessage seedMessage = (SeedMessage)array[0];
		ULS.SendTraceTag(2401558u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Received message " + seedMessage, new object[0]));
		return seedMessage;
	}

	private void Accept(ITcpChannel channel)
	{
		ULS.SendTraceTag(2401559u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Accepting message", new object[0]));
		channel.WriteAndFlush(accept, 0, 1);
	}

	private void Reject(ITcpChannel channel)
	{
		ULS.SendTraceTag(2401560u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Rejecting message", new object[0]));
		channel.WriteAndFlush(reject, 0, 1);
	}

	private void Close(ITcpChannel channel)
	{
		try
		{
			if (channel != null)
			{
				channel.Close();
			}
			if (target.IsSeeding())
			{
				ULS.SendTraceTag(2401561u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Waiting up to {0} for continue message", new object[1] { abortSeedTimeout }));
				delayedInvoker.InvokeDelayed(0, abortSeedTimeout);
			}
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(2401562u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE("Got error while closing channel. Ignoring", (Exception)ex));
		}
	}

	private void RejectAndClose(ITcpChannel channel)
	{
		try
		{
			if (channel != null)
			{
				Reject(channel);
				channel.Close();
			}
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(2401563u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE("Got error while rejecting and closing channel. Ignoring", (Exception)ex));
		}
		finally
		{
			if (target.IsSeeding())
			{
				delayedInvoker.AbortInvoke();
				target.AbortSeeding();
			}
		}
	}

	public void Dispose()
	{
		if (!disposed)
		{
			delayedInvoker.Dispose();
			delayedInvoker = null;
			disposed = true;
		}
	}
}
