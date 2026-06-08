using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Common.IOBuffer.Buffer;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services.Journal;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal class BufferBookkeeper
{
	private sealed class BufferBookkeeperMutex
	{
	}

	private readonly LogContext log = new LogContext(typeof(BufferBookkeeper));

	private readonly BufferBookkeeperMutex bufferBookkeeperMutex = new BufferBookkeeperMutex();

	private readonly DataBuffer originalBuffer;

	private readonly Dictionary<int, ReadBufferWrapper> readBufferWrappers = new Dictionary<int, ReadBufferWrapper>();

	private volatile bool isStreaming;

	private bool isRolledBack;

	public DataBuffer CurrentDataBuffer { get; private set; }

	public bool IsStreaming
	{
		get
		{
			lock (bufferBookkeeperMutex)
			{
				return isStreaming;
			}
		}
	}

	public bool IsRolledBack
	{
		get
		{
			lock (bufferBookkeeperMutex)
			{
				return isRolledBack;
			}
		}
	}

	public BufferBookkeeper(DataBuffer dataBuffer, bool isStreaming)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		originalBuffer = dataBuffer;
		CurrentDataBuffer = dataBuffer;
		this.isStreaming = isStreaming;
	}

	public void Subscribe(int receiverId, ReadBufferWrapper bufferWrapper)
	{
		lock (bufferBookkeeperMutex)
		{
			bufferWrapper.InitFromBuffer(CurrentDataBuffer);
			readBufferWrappers[receiverId] = bufferWrapper;
			bufferWrapper.UpdateBuffer(CurrentDataBuffer, error: false, transient: true, null);
		}
	}

	public bool Unsubscribe(int receiverId)
	{
		lock (bufferBookkeeperMutex)
		{
			if (readBufferWrappers.TryGetValue(receiverId, out var value))
			{
				bool isPrivate = !isStreaming && readBufferWrappers.Count == 1;
				value.InitFromBuffer(CurrentDataBuffer, isPrivate);
				readBufferWrappers.Remove(receiverId);
				return true;
			}
			ULS.SendTraceTag(2401037u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Tried to remove a streamer that did not exist: {0}", new object[1] { receiverId }));
			return false;
		}
	}

	internal void AddJournalEntry(ushort id, IJournalEntry journalEntry, IJournalRefSerializer serializer)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		lock (bufferBookkeeperMutex)
		{
			bool flag = false;
			int low = CurrentDataBuffer.Low;
			while (!flag)
			{
				try
				{
					CurrentDataBuffer.Low = low;
					CurrentDataBuffer.PutUInt16(id);
					journalEntry.Write(CurrentDataBuffer, serializer);
					flag = true;
				}
				catch (ArgumentOutOfRangeException ex)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Journal entry might be too large. WriteBufferSize=" + CurrentDataBuffer.Size + ", entry.Type=" + ((object)journalEntry).GetType().FullName + "bufferPos=" + CurrentDataBuffer.Low, new object[1] { ex });
					DataBuffer val = UnsafeExpandBuffer();
					if (val == null)
					{
						ULS.SendTraceTag(3448911u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Could not grow journal buffer any further: %s.", new object[1] { text }));
						throw new JournalFullException(text);
					}
					ULS.SendTraceTag(3448912u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Resized journal shipper buffer to: %d, due to: %s", new object[2] { val.Size, text }));
				}
			}
		}
		UpdateBufferWrappers(CurrentDataBuffer);
	}

	private DataBuffer UnsafeExpandBuffer()
	{
		int num = Math.Max(104857600, originalBuffer.Size);
		if (CurrentDataBuffer.Size == num)
		{
			return null;
		}
		DataBuffer val = DataBuffer.Allocate(Math.Min(CurrentDataBuffer.Size * 2, num));
		val.PutDataBuffer(CurrentDataBuffer, 0, CurrentDataBuffer.Low);
		CurrentDataBuffer = val;
		return val;
	}

	public void EndGeneration()
	{
		lock (bufferBookkeeperMutex)
		{
			foreach (ReadBufferWrapper value in readBufferWrappers.Values)
			{
				value.EndGeneration();
			}
		}
	}

	public void RollbackGeneration()
	{
		EndGeneration();
		lock (bufferBookkeeperMutex)
		{
			isRolledBack = true;
		}
	}

	private bool CanBeFreed()
	{
		bool result = readBufferWrappers.Values.Aggregate(seed: true, (bool current, ReadBufferWrapper readBufferWrapper) => current && readBufferWrapper.DoneSending);
		if (readBufferWrappers.Count != 0)
		{
			return result;
		}
		return true;
	}

	public void ClearBuffer()
	{
		CurrentDataBuffer.Clear();
		originalBuffer.Clear();
		CurrentDataBuffer = originalBuffer;
	}

	public void OverrideBuffer(DataBuffer overrideBuffer)
	{
		if (overrideBuffer != null)
		{
			CurrentDataBuffer = overrideBuffer;
		}
	}

	public bool TryFreeingBufferBookkeeper()
	{
		lock (bufferBookkeeperMutex)
		{
			if (CanBeFreed())
			{
				isRolledBack = false;
				readBufferWrappers.Clear();
				ClearBuffer();
				return true;
			}
		}
		return false;
	}

	public void DemoteFromStreamingBuffer()
	{
		isStreaming = false;
	}

	private void UpdateBufferWrappers(DataBuffer buffer)
	{
		lock (bufferBookkeeperMutex)
		{
			foreach (ReadBufferWrapper value in readBufferWrappers.Values)
			{
				value.UpdateBuffer(CurrentDataBuffer, error: false, transient: true, null);
			}
			WorkerMonitor.PulseAll((object)bufferBookkeeperMutex);
		}
	}

	public void UpdateBookkeeper()
	{
		UpdateBufferWrappers(CurrentDataBuffer);
	}
}
