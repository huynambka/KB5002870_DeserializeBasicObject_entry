using System;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal sealed class ReadAlignedBlockCopy : IBlockCopy
{
	public DataChunk ReadNextChunkToWrite(IStream inputStream, IStream output, byte[] buffer, long size)
	{
		IPositionalStream positionalStream = Verify.NotNullAndOfType<IPositionalStream>((object)inputStream);
		DataChunk alignedChunk = AlignedBlockReadWriteUtils.GetAlignedChunk(positionalStream, size, buffer);
		VerifyStreamHasWantedData(alignedChunk, positionalStream, output);
		long num = AlignedBlockReadWriteUtils.AlignDown(positionalStream.Position, positionalStream);
		int num2 = positionalStream.Read(num, alignedChunk);
		if (num2 == 0)
		{
			return null;
		}
		VerifyReadCompleteBlocks(num2, num, positionalStream);
		DataChunk dataChunk = CalculateWriteChunk(alignedChunk, num2, size);
		positionalStream.Position = num + alignedChunk.WantedPosition + dataChunk.WantedLength;
		return dataChunk;
	}

	private static void VerifyStreamHasWantedData(DataChunk chunk, IPositionalStream input, IStream output)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		long size = input.Size;
		long position = input.Position;
		if (size - position < chunk.WantedLength)
		{
			throw new SeedIoException("Want to read {0} bytes of data from stream {1} of size {2} at position {3} having only {4} bytes available. Output stream {5} expected input stream to be larger.", new object[6]
			{
				chunk.WantedLength,
				input,
				size,
				position,
				size - position,
				output
			});
		}
	}

	public void Write(IStream output, DataChunk chunk)
	{
		output.Write(chunk);
	}

	private static DataChunk CalculateWriteChunk(DataChunk chunk, int bytesRead, long size)
	{
		return new DataChunk(chunk.Buffer, chunk.WantedPosition, (int)Math.Min(size, bytesRead - chunk.WantedPosition));
	}

	private static void VerifyReadCompleteBlocks(int read, long alignedPosition, IPositionalStream stream)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		long size;
		if (read % stream.RequiredAlignmentSize != 0 && alignedPosition + read < (size = stream.Size))
		{
			throw new SeedIoException("Read {0} bytes from position {1} in stream {2} of size {3}. This does not fit with the streams required alignment of {4} bytes, as it was not read at EOF.", new object[5] { read, alignedPosition, stream, size, stream.RequiredAlignmentSize });
		}
	}
}
