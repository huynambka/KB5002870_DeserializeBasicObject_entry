namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal interface IBlockCopy
{
	DataChunk ReadNextChunkToWrite(IStream input, IStream output, byte[] buffer, long size);

	void Write(IStream output, DataChunk chunk);
}
