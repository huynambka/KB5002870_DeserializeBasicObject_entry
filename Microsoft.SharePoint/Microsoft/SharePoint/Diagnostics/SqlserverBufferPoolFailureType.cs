using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AA2 RID: 10914
	internal enum SqlserverBufferPoolFailureType
	{
		// Token: 0x04011346 RID: 70470
		OOM,
		// Token: 0x04011347 RID: 70471
		Map,
		// Token: 0x04011348 RID: 70472
		ReserveAdjust,
		// Token: 0x04011349 RID: 70473
		LazywriterNoBuffers
	}
}
