using System;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal static class AlignedBlockReadWriteUtils
{
	internal static DataChunk GetAlignedChunk(IPositionalStream stream, long size, byte[] buffer)
	{
		int bufferSize = GetBufferSize(stream, buffer);
		long position = stream.Position;
		long num = AlignDown(position, stream);
		int num2 = (int)Math.Min(bufferSize, AlignUp(size, stream));
		int wantedLength = (int)Math.Min(num2 - (position - num), size);
		return new DataChunk(buffer, 0, num2, (int)(position - num), wantedLength);
	}

	internal static int GetBufferSize(IStream stream, byte[] buffer)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)AlignDown(buffer.Length, stream);
		if (num == 0)
		{
			throw new SeedIoException("Too small buffer size {0}. Need at least a buffer of size {1}.", new object[2] { buffer.Length, stream.RequiredAlignmentSize });
		}
		return num;
	}

	internal static long AlignDown(long index, IStream stream)
	{
		return index - index % stream.RequiredAlignmentSize;
	}

	internal static long AlignUp(long index, IStream stream)
	{
		return AlignDown(index + stream.RequiredAlignmentSize - 1, stream);
	}
}
