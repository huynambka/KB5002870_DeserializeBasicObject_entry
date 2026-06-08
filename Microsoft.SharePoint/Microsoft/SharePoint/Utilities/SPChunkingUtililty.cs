using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020026F7 RID: 9975
	internal static class SPChunkingUtililty
	{
		// Token: 0x0601803E RID: 98366 RVA: 0x0091611A File Offset: 0x0091431A
		internal static int GetChunkIndex(int index, int bitShift)
		{
			return index >> bitShift;
		}

		// Token: 0x0601803F RID: 98367 RVA: 0x00916122 File Offset: 0x00914322
		internal static int GetOffsetInChunk(int index, int chunkLength)
		{
			return index & (chunkLength - 1);
		}
	}
}
