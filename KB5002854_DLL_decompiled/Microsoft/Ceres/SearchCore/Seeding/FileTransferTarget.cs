using System;
using System.Globalization;
using System.IO;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Seeding.Io;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.FileTransfer;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Seeding;

public sealed class FileTransferTarget : ISeedTarget
{
	private sealed class FileTransferTargetMutex
	{
	}

	private readonly LogContext log;

	private readonly FileTransferTargetMutex messageMutex = new FileTransferTargetMutex();

	private readonly IFileTransferSender fileTransferSender;

	private readonly ClusterMemberInfo target;

	private readonly ISeedIo seedIo;

	private ITcpChannel channel;

	private ISeedHeader thisHeader;

	private bool isSeeding;

	private bool aborted;

	private IRetryStrategy retry;

	private readonly SeedType seedType;

	private readonly bool isRepartitioning;

	public FileTransferTarget(IFileTransferSender fileTransferSender, ClusterMemberInfo target, ISeedIo seedIo)
	{
		log = LoggingUtils.GetLogger(GetType(), target.IndexSystem, (string)null);
		this.fileTransferSender = fileTransferSender;
		this.target = target;
		this.seedIo = seedIo;
		isSeeding = false;
		retry = new LimitedRetryWithDelay(10, TimeSpan.FromMinutes(1.0));
		seedType = SeedType.Normal;
	}

	public FileTransferTarget(IFileTransferSender fileTransferSender, ClusterMemberInfo target, ISeedIo seedIo, bool isLiveSeeding = false, bool isRepartitioning = false)
		: this(fileTransferSender, target, seedIo)
	{
		seedType = (isLiveSeeding ? SeedType.Live : SeedType.Normal);
		this.isRepartitioning = isRepartitioning;
	}

	public void Dispose()
	{
	}

	public bool InitiateSeeding(ISeedHeader header)
	{
		thisHeader = header;
		header.UpdateHeaderVersion(target.FileTransferProtocol);
		if (!OpenConnection())
		{
			return false;
		}
		try
		{
			return SendInitiate(header);
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(2401436u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.FormatE("Exception when sending initiate message", (Exception)ex));
			isSeeding = false;
			if (channel != null)
			{
				channel.Close();
			}
			return false;
		}
	}

	public bool WriteChunk(SeedChunkInfo chunk, IInputStream contents, Action<long> progress)
	{
		Verify.NotNull<SeedChunkInfo>(chunk);
		Verify.NotNull<IInputStream>(contents);
		if (channel == null)
		{
			ULS.SendTraceTag(2889732u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Channel is not open. Aborting seeding.", new object[0]));
			isSeeding = false;
			return false;
		}
		try
		{
			if (SendChunk(chunk, contents, progress))
			{
				return true;
			}
		}
		catch
		{
			isSeeding = false;
			throw;
		}
		return false;
	}

	public void AbortSeeding()
	{
		try
		{
			ULS.SendTraceTag(2401438u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Seeding is aborted", new object[0]));
			lock (messageMutex)
			{
				if (!aborted)
				{
					aborted = true;
					if (channel == null)
					{
						ULS.SendTraceTag(2889733u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Channel is not open. Could not send abort message.", new object[0]));
						return;
					}
					SendMessage(channel, SeedMessage.Abort);
					ReadAccept(channel);
				}
			}
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(2401439u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.FormatE("Exception when sending abort message", (Exception)ex));
		}
		finally
		{
			isSeeding = false;
			if (channel != null)
			{
				channel.Close();
			}
		}
	}

	public bool SeedingComplete(UniqueGeneration generation)
	{
		try
		{
			if (channel == null)
			{
				ULS.SendTraceTag(2889734u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Channel is not open. Aborting seeding.", new object[0]));
				return false;
			}
			bool completeSuccessful = false;
			retry.WhileFalse(() => SendComplete(generation, ref completeSuccessful), log, "Error while sending complete message");
			if (completeSuccessful)
			{
				ULS.SendTraceTag(2401440u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Seeding has completed", new object[0]));
			}
			return completeSuccessful;
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(2401441u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.FormatE("Exception while sending complete message", (Exception)ex));
			return false;
		}
		finally
		{
			isSeeding = false;
			if (channel != null)
			{
				channel.Close();
			}
		}
	}

	public bool IsRepartitioning()
	{
		return isRepartitioning;
	}

	public bool IsSeeding()
	{
		return isSeeding;
	}

	internal void SetRetryTimeout(TimeSpan timeout)
	{
		retry = new LimitedRetryWithDelay(10, timeout);
	}

	private bool Continue()
	{
		bool continueSuccessful = false;
		retry.WhileFalse(() => SendContinue(ref continueSuccessful), log, "Error while continuing seeding");
		return continueSuccessful;
	}

	private bool SendChunk(SeedChunkInfo chunk, IInputStream contents, Action<long> progress)
	{
		try
		{
			lock (messageMutex)
			{
				if (aborted)
				{
					return false;
				}
				SendMessage(channel, SeedMessage.Chunk);
				byte[] array = SerializerHelper.Serialize(chunk);
				ChannelSerializer.WriteInt64(channel, array.LongLength);
				channel.WriteAndFlush(array, 0, array.Length);
				if (!SendStream(channel, contents, chunk.Size, progress))
				{
					ULS.SendTraceTag(2401442u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Inconsistent file size from index plugin. Aborting seeding.", new object[0]));
					return false;
				}
				switch (ReadAccept(channel))
				{
				case SeedMessage.Accepted:
					return true;
				case SeedMessage.Rejected:
					isSeeding = false;
					return false;
				}
			}
		}
		catch (CopyStreamException ex)
		{
			if (ex.ThrownBySource() && ex.DiskCorruption)
			{
				ULS.SendTraceTag(4532306u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE(string.Concat("Local exception due to disk corruption when reading chunk ", chunk, " rethrowing"), (Exception)ex));
				channel.Close();
				throw Extensions.PreserveStackTrace((Exception)ex);
			}
			ULS.SendTraceTag(4532307u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE(string.Concat("Exception when sending chunk ", chunk, " will retry later"), (Exception)ex));
			channel.Close();
		}
		catch (IOException ex2)
		{
			ULS.SendTraceTag(2401443u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE(string.Concat("Exception when sending chunk ", chunk, " will retry later"), (Exception)ex2));
			channel.Close();
		}
		if (!Continue())
		{
			isSeeding = false;
		}
		return false;
	}

	private bool SendContinue(ref bool continueSuccessful)
	{
		if (aborted)
		{
			return true;
		}
		if (!OpenConnection())
		{
			ULS.SendTraceTag(2401472u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Will try to continue later", new object[0]));
			return false;
		}
		try
		{
			lock (messageMutex)
			{
				if (aborted)
				{
					return true;
				}
				SeedHeader.WriteTo(thisHeader, channel, continued: true);
				switch (ReadAccept(channel))
				{
				case SeedMessage.Accepted:
					continueSuccessful = true;
					return true;
				case SeedMessage.Rejected:
					return true;
				}
			}
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(2401473u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE("Exception when sending continue message. Will retry later", (Exception)ex));
			channel.Close();
		}
		return false;
	}

	private bool OpenConnection()
	{
		try
		{
			channel = null;
			channel = fileTransferSender.InitiateConnection((FileTransferPurpose)0, target.HostIp, target.FileTransferPort, GetRecipientId(target));
			if (channel == null)
			{
				isSeeding = false;
				return false;
			}
			return true;
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(2401474u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.FormatE("Exception when initiating connection", (Exception)ex));
			if (channel != null)
			{
				channel.Close();
			}
		}
		return false;
	}

	private string GetRecipientId(ClusterMemberInfo targetMember)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2] { seedType.Name, targetMember.FileTransferClusterId });
	}

	private bool SendInitiate(ISeedHeader header)
	{
		if (IsRepartitioning())
		{
			ULS.SendTraceTag(2401475u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Sending massage InitiateRepartitioning", new object[0]));
		}
		lock (messageMutex)
		{
			SeedHeader.WriteTo(header, channel);
			isSeeding = ReadAccept(channel) == SeedMessage.Accepted;
			return isSeeding;
		}
	}

	private bool SendComplete(UniqueGeneration generation, ref bool completeSuccessful)
	{
		try
		{
			lock (messageMutex)
			{
				if (aborted)
				{
					return true;
				}
				SendMessage(channel, SeedMessage.Complete);
				ChannelSerializer.WriteGeneration(channel, generation);
				switch (ReadAccept(channel))
				{
				case SeedMessage.Accepted:
					completeSuccessful = true;
					isSeeding = false;
					return true;
				case SeedMessage.Rejected:
					return true;
				}
			}
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(2401476u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE("Exception when sending complete message. Will retry later", (Exception)ex));
			channel.Close();
		}
		return !Continue();
	}

	private static void SendMessage(ITcpChannel channel, SeedMessage message)
	{
		channel.WriteAndFlush(new byte[1] { (byte)message }, 0, 1);
	}

	private bool SendStream(ITcpChannel outputChannel, IInputStream inputStream, long length, Action<long> progress)
	{
		//IL_0075: Expected O, but got Unknown
		IOutputStream val = seedIo.OpenTcpOutputStream(outputChannel, length);
		try
		{
			try
			{
				HashCopyResult val2 = inputStream.WithProgress(progress).CopyTo(val, false);
				if (val2.BytesRead != length)
				{
					ULS.SendTraceTag(6100546u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Failed to copy {0} bytes. Copied {1}.", new object[2] { length, val2.BytesRead }));
					return false;
				}
			}
			catch (SeedIoException ex)
			{
				SeedIoException ex2 = ex;
				ULS.SendTraceTag(6100547u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Failed to copy stream: {0}", new object[1] { ((Exception)(object)ex2).Message }));
				return false;
			}
			outputChannel.Flush();
			return true;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private SeedMessage ReadAccept(ITcpChannel tcpChannel)
	{
		byte[] array = new byte[1];
		try
		{
			tcpChannel.ReadChunk(array, 0, 1);
			SeedMessage seedMessage = (SeedMessage)array[0];
			switch (seedMessage)
			{
			case SeedMessage.Accepted:
				ULS.SendTraceTag(2401477u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Message was accepted", new object[0]));
				break;
			case SeedMessage.Rejected:
				ULS.SendTraceTag(2401478u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Message was rejected. Closing connection", new object[0]));
				channel.Close();
				break;
			default:
				ULS.SendTraceTag(2401479u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format(string.Concat("Unknown reply message (", seedMessage, "). Closing connection"), new object[0]));
				break;
			}
			return seedMessage;
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(2401480u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.FormatE("Exception when waiting for reply. Closing connection", (Exception)ex));
			channel.Close();
			return (SeedMessage)0;
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "FileTransferTarget[target={0}]", new object[1] { target });
	}
}
