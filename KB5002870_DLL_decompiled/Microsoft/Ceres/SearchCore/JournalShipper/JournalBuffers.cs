using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.IOBuffer.Buffer;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.IndexSystem;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal sealed class JournalBuffers
{
	public const int NumberOfBuffers = 4;

	private readonly LogContext log;

	private int numberOfCreatedBuffers;

	private readonly int generationBufferSize;

	private readonly Queue<GenerationId> generationsInStreamBuffers = new Queue<GenerationId>(4);

	private readonly Dictionary<GenerationId, BufferBookkeeper> journalGenerationBuffers = new Dictionary<GenerationId, BufferBookkeeper>();

	private GenerationId lastGenerationNotInMemory = GenerationId.Genesis;

	public JournalBuffers(IIndexSystemComponent component, int generationBufferSize)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		log = LoggingUtils.GetLogger(GetType(), component.IndexSystem, component.IndexCell);
		this.generationBufferSize = generationBufferSize;
	}

	private void RemoveGenerationFromStreamBuffers(GenerationId generationId)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (generationsInStreamBuffers.Contains(generationId))
		{
			List<GenerationId> list = generationsInStreamBuffers.Where((GenerationId g) => g != generationId).ToList();
			generationsInStreamBuffers.Clear();
			list.ForEach(generationsInStreamBuffers.Enqueue);
		}
	}

	public bool TryGetBuffer(GenerationId generationId, out BufferBookkeeper bufferBookkeeper)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return journalGenerationBuffers.TryGetValue(generationId, out bufferBookkeeper);
	}

	public GenerationId GetNextGenerationInBuffers(GenerationId nextGeneration)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (generationsInStreamBuffers.Count > 0 && (nextGeneration >= generationsInStreamBuffers.Min() || (lastGenerationNotInMemory != GenerationId.Genesis && nextGeneration > lastGenerationNotInMemory)))
		{
			foreach (GenerationId generationsInStreamBuffer in generationsInStreamBuffers)
			{
				if (nextGeneration <= generationsInStreamBuffer)
				{
					if (!journalGenerationBuffers[generationsInStreamBuffer].IsRolledBack)
					{
						nextGeneration = generationsInStreamBuffer;
						break;
					}
					ULS.SendTraceTag(5866137u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Not shipping {0} it has been rolled back.", new object[1] { generationsInStreamBuffer }));
				}
			}
		}
		return nextGeneration;
	}

	public void FreeBuffer(GenerationId generationId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		journalGenerationBuffers.Remove(generationId);
	}

	public void PublishBuffer(GenerationId generationId, BufferBookkeeper buffer)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		journalGenerationBuffers[generationId] = buffer;
	}

	private void Unsubscribe(GenerationId generationId, BufferBookkeeper buffer, int receiverId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (buffer.Unsubscribe(receiverId) && (!buffer.IsStreaming || generationId < lastGenerationNotInMemory))
		{
			ULS.SendTraceTag(5866138u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Buffer {0} for generation {1} will no longer be available.", new object[2] { buffer.CurrentDataBuffer, generationId }));
			buffer.TryFreeingBufferBookkeeper();
			FreeBuffer(generationId);
		}
	}

	public BufferBookkeeper GetBufferForNewGeneration(GenerationId generationId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		BufferBookkeeper bufferBookkeeper2;
		if (generationsInStreamBuffers.Contains(generationId))
		{
			BufferBookkeeper bufferBookkeeper = journalGenerationBuffers[generationId];
			if (bufferBookkeeper.TryFreeingBufferBookkeeper())
			{
				bufferBookkeeper2 = bufferBookkeeper;
			}
			else
			{
				bufferBookkeeper.DemoteFromStreamingBuffer();
				bufferBookkeeper2 = MakeNewShippingBuffer(isStreaming: true);
			}
		}
		else if (numberOfCreatedBuffers < 4)
		{
			bufferBookkeeper2 = MakeNewShippingBuffer(isStreaming: true);
			numberOfCreatedBuffers++;
		}
		else
		{
			bufferBookkeeper2 = ReuseOldBuffer(generationId);
		}
		PublishGenerationBuffer(generationId, bufferBookkeeper2);
		return bufferBookkeeper2;
	}

	private BufferBookkeeper ReuseOldBuffer(GenerationId generationId)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		BufferBookkeeper bufferBookkeeper = GetOldBuffer();
		if (bufferBookkeeper != null && bufferBookkeeper.TryFreeingBufferBookkeeper())
		{
			RemoveOldBuffer();
		}
		else
		{
			ULS.SendTraceTag(5866139u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Could not free generation buffer when starting generation {0}. We have slow receivers, demoting buffer and recreating.", new object[1] { generationId }));
			bufferBookkeeper?.DemoteFromStreamingBuffer();
			RemoveOldBuffer();
			bufferBookkeeper = MakeNewShippingBuffer(isStreaming: true);
		}
		return bufferBookkeeper;
	}

	private BufferBookkeeper GetOldBuffer()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		GenerationId key = generationsInStreamBuffers.Peek();
		if (!journalGenerationBuffers.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void RemoveOldBuffer()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		GenerationId val = (lastGenerationNotInMemory = generationsInStreamBuffers.Dequeue());
		journalGenerationBuffers.Remove(val);
		ULS.SendTraceTag(5866140u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Buffer for generation {0} removed from buffermanager.", new object[1] { val }));
	}

	private void PublishGenerationBuffer(GenerationId generationId, BufferBookkeeper buffer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		RemoveGenerationFromStreamBuffers(generationId);
		generationsInStreamBuffers.Enqueue(generationId);
		journalGenerationBuffers[generationId] = buffer;
	}

	public BufferBookkeeper RequestNextGeneration(int receiverId, GenerationId receiverLastGeneration, GenerationId requestGeneration, ReadBufferWrapper bufferWrapper, out bool readFromJournal)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		UnsubscribeFromCurrentBuffer(receiverId, receiverLastGeneration);
		return GetBufferForGeneration(requestGeneration, bufferWrapper, out readFromJournal);
	}

	private void UnsubscribeFromCurrentBuffer(int receiverId, GenerationId receiversLastGeneration)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (TryGetBuffer(receiversLastGeneration, out var bufferBookkeeper))
		{
			Unsubscribe(receiversLastGeneration, bufferBookkeeper, receiverId);
		}
	}

	private BufferBookkeeper GetBufferForGeneration(GenerationId generation, ReadBufferWrapper bufferWrapper, out bool readFromJournal)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (TryGetBuffer(generation, out var bufferBookkeeper))
		{
			ULS.SendTraceTag(5866141u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Reading generation {0} from memory.", new object[1] { generation }));
			bufferWrapper.DisposeHandle();
			readFromJournal = false;
			return bufferBookkeeper;
		}
		ULS.SendTraceTag(5866142u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Reading generation {0} from disk.", new object[1] { generation }));
		readFromJournal = true;
		return bufferWrapper.PrivateBuffer ? new BufferBookkeeper(bufferWrapper.Buffer, isStreaming: false) : MakeNewPrivateShippingBuffer(bufferWrapper);
	}

	private BufferBookkeeper MakeNewPrivateShippingBuffer(ReadBufferWrapper bufferWrapper)
	{
		BufferBookkeeper bufferBookkeeper = MakeNewShippingBuffer(isStreaming: false);
		bufferWrapper.InitFromBuffer(bufferBookkeeper.CurrentDataBuffer, isPrivate: true);
		return bufferBookkeeper;
	}

	private BufferBookkeeper MakeNewShippingBuffer(bool isStreaming)
	{
		return new BufferBookkeeper(DataBuffer.Allocate(generationBufferSize), isStreaming);
	}

	public void CleanUp()
	{
		journalGenerationBuffers.Clear();
		generationsInStreamBuffers.Clear();
	}

	public void RemoveReceiver(int receiverId)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(5866143u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Lost receiver {0} of the journal stream.", new object[1] { receiverId }));
		foreach (KeyValuePair<GenerationId, BufferBookkeeper> item in journalGenerationBuffers.ToList())
		{
			Unsubscribe(item.Key, item.Value, receiverId);
		}
	}
}
