using System;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal sealed class WriteAlignedBlockCopy : IBlockCopy
{
	private class StreamSizeCache
	{
		private readonly IPositionalStream stream;

		private long? size;

		internal long Size
		{
			get
			{
				if (!size.HasValue)
				{
					size = stream.Size;
				}
				return size.Value;
			}
		}

		internal StreamSizeCache(IPositionalStream stream)
		{
			this.stream = stream;
		}
	}

	public DataChunk ReadNextChunkToWrite(IStream input, IStream outputStream, byte[] buffer, long size)
	{
		IPositionalStream positionalStream = Verify.NotNullAndOfType<IPositionalStream>((object)outputStream);
		DataChunk alignedChunk = AlignedBlockReadWriteUtils.GetAlignedChunk(positionalStream, size, buffer);
		long alignedPosition = AlignedBlockReadWriteUtils.AlignDown(positionalStream.Position, positionalStream);
		StreamSizeCache streamSize = new StreamSizeCache(positionalStream);
		ReadUnalignedStart(positionalStream, alignedChunk, alignedPosition, streamSize);
		ReadUnalignedEnd(positionalStream, alignedChunk, alignedPosition, streamSize);
		if (ReadInput(input, alignedChunk) != 0)
		{
			return alignedChunk;
		}
		return null;
	}

	public void Write(IStream outputStream, DataChunk chunk)
	{
		IPositionalStream positionalStream = Verify.NotNullAndOfType<IPositionalStream>((object)outputStream);
		long num = AlignedBlockReadWriteUtils.AlignDown(positionalStream.Position, positionalStream);
		long size = positionalStream.Size;
		bool flag = WritesMoreDataThanWanted(chunk) && WritesBeyondWantedEndOfFile(num, chunk, size);
		positionalStream.Write(num, chunk);
		positionalStream.Position = num + chunk.WantedPosition + chunk.WantedLength;
		if (flag)
		{
			positionalStream.Size = Math.Max(positionalStream.Position, size);
		}
	}

	private static bool WritesBeyondWantedEndOfFile(long alignedPosition, DataChunk chunk, long streamSize)
	{
		return alignedPosition + chunk.AlignedLength > streamSize;
	}

	private static bool WritesMoreDataThanWanted(DataChunk chunk)
	{
		return chunk.AlignedPosition + chunk.AlignedLength > chunk.WantedPosition + chunk.WantedLength;
	}

	private static void ReadUnalignedStart(IPositionalStream stream, DataChunk chunk, long alignedPosition, StreamSizeCache streamSize)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (chunk.WantedPosition != 0 && alignedPosition < streamSize.Size)
		{
			DataChunk chunk2 = new DataChunk(chunk.Buffer, 0, stream.RequiredAlignmentSize);
			int num = stream.Read(alignedPosition, chunk2);
			if (num != stream.RequiredAlignmentSize && alignedPosition + num != streamSize.Size)
			{
				throw new SeedIoException("Failed to read first block about to be written. Attempted to read {0} at position {1} but read {2} bytes. File size is {3}.", new object[4] { stream.RequiredAlignmentSize, alignedPosition, num, streamSize.Size });
			}
		}
	}

	private static void ReadUnalignedEnd(IPositionalStream stream, DataChunk chunk, long alignedPosition, StreamSizeCache streamSize)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (!DataAtEndWanted(chunk) && !DataAtEndReadTogetherWithStartData(chunk, stream) && !WritingToEndOfFile(alignedPosition, chunk, streamSize))
		{
			DataChunk dataChunk = new DataChunk(chunk.Buffer, (int)AlignedBlockReadWriteUtils.AlignDown(chunk.WantedPosition + chunk.WantedLength, stream), stream.RequiredAlignmentSize);
			int num = stream.Read(alignedPosition + dataChunk.AlignedPosition, dataChunk);
			if (num != stream.RequiredAlignmentSize && alignedPosition + dataChunk.AlignedPosition + num != streamSize.Size)
			{
				throw new SeedIoException("Failed to read last block about to be written. Attempted to read {0} at position {1} but read {2} bytes. File size is {3}.", new object[4]
				{
					stream.RequiredAlignmentSize,
					alignedPosition + dataChunk.AlignedPosition,
					num,
					streamSize.Size
				});
			}
		}
	}

	private static int ReadInput(IStream stream, DataChunk chunk)
	{
		DataChunk dataChunk = new DataChunk(chunk.Buffer, chunk.WantedPosition, chunk.WantedLength);
		while (dataChunk.WantedLength > 0)
		{
			int num = stream.Read(dataChunk);
			if (num == 0)
			{
				return 0;
			}
			dataChunk.WantedPosition += num;
			dataChunk.AlignedPosition += num;
			dataChunk.WantedLength -= num;
			dataChunk.AlignedLength -= num;
		}
		return chunk.WantedLength;
	}

	private static bool DataAtEndWanted(DataChunk chunk)
	{
		return chunk.WantedLength + chunk.WantedPosition == chunk.AlignedPosition + chunk.AlignedLength;
	}

	private static bool DataAtEndReadTogetherWithStartData(DataChunk chunk, IStream stream)
	{
		if (chunk.WantedPosition != 0)
		{
			return chunk.AlignedLength == stream.RequiredAlignmentSize;
		}
		return false;
	}

	private static bool WritingToEndOfFile(long alignedPosition, DataChunk chunk, StreamSizeCache streamSize)
	{
		return streamSize.Size <= alignedPosition + chunk.WantedPosition + chunk.WantedLength;
	}
}
