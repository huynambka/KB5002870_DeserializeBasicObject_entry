using System;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal sealed class ReadAndWriteAlignedBlockCopy : IBlockCopy
{
	private sealed class MemoryWriter : IStream, IDisposable
	{
		internal static readonly MemoryWriter Instance = new MemoryWriter();

		public int PreferredChunkSize => 1;

		public int RequiredAlignmentSize => 1;

		public void Dispose()
		{
		}

		public void Write(DataChunk chunk)
		{
			throw new NotImplementedException();
		}

		public int Read(DataChunk chunk)
		{
			throw new NotImplementedException();
		}
	}

	private sealed class MemoryReader : IStream, IDisposable
	{
		internal readonly DataChunk chunk;

		public int PreferredChunkSize => 1;

		public int RequiredAlignmentSize => 1;

		internal MemoryReader(DataChunk chunk)
		{
			this.chunk = new DataChunk(chunk.Buffer, chunk.WantedPosition, chunk.WantedLength);
		}

		public void Dispose()
		{
		}

		public void Write(DataChunk dc)
		{
			throw new NotImplementedException();
		}

		public int Read(DataChunk dc)
		{
			Buffer.BlockCopy(chunk.Buffer, chunk.WantedPosition, dc.Buffer, dc.WantedPosition, dc.WantedLength);
			return dc.WantedLength;
		}
	}

	private readonly IBlockCopy readAligned = new ReadAlignedBlockCopy();

	private readonly IBlockCopy writeAligned = new WriteAlignedBlockCopy();

	public DataChunk ReadNextChunkToWrite(IStream input, IStream output, byte[] buffer, long size)
	{
		return readAligned.ReadNextChunkToWrite(input, MemoryWriter.Instance, buffer, size);
	}

	public void Write(IStream output, DataChunk chunk)
	{
		MemoryReader memoryReader = new MemoryReader(chunk);
		byte[] buffer = new byte[chunk.Buffer.Length];
		while (memoryReader.chunk.WantedLength > 0)
		{
			DataChunk dataChunk = writeAligned.ReadNextChunkToWrite(memoryReader, output, buffer, memoryReader.chunk.WantedLength);
			writeAligned.Write(output, dataChunk);
			memoryReader.chunk.WantedPosition += dataChunk.WantedLength;
			memoryReader.chunk.WantedLength -= dataChunk.WantedLength;
		}
	}
}
