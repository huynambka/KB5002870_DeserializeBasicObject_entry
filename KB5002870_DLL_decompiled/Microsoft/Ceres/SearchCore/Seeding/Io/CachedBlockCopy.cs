namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal sealed class CachedBlockCopy : IBlockCopy
{
	public DataChunk ReadNextChunkToWrite(IStream input, IStream output, byte[] buffer, long size)
	{
		int length = (int)((size > buffer.Length) ? buffer.Length : size);
		DataChunk dataChunk = new DataChunk(buffer, 0, length);
		int num = input.Read(dataChunk);
		int alignedLength = (dataChunk.WantedLength = num);
		dataChunk.AlignedLength = alignedLength;
		if (num != 0)
		{
			return dataChunk;
		}
		return null;
	}

	public void Write(IStream output, DataChunk chunk)
	{
		output.Write(chunk);
	}
}
