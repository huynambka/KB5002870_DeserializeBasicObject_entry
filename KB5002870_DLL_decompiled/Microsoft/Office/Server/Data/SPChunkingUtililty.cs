namespace Microsoft.Office.Server.Data;

internal static class SPChunkingUtililty
{
	internal static int GetChunkIndex(int index, int bitShift)
	{
		return index >> bitShift;
	}

	internal static int GetOffsetInChunk(int index, int chunkLength)
	{
		return index & checked(chunkLength - 1);
	}
}
