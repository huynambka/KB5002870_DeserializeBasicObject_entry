namespace Microsoft.SharePoint.Utilities;

internal static class SPChunkingUtililty
{
	internal static int GetChunkIndex(int index, int bitShift)
	{
		return index >> bitShift;
	}

	internal static int GetOffsetInChunk(int index, int chunkLength)
	{
		return index & (chunkLength - 1);
	}
}
