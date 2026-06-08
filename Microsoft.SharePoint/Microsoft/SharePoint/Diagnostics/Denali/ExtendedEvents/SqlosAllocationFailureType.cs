using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200272F RID: 10031
	internal enum SqlosAllocationFailureType
	{
		// Token: 0x0400F640 RID: 63040
		BUFFERALLOCATION = 4,
		// Token: 0x0400F641 RID: 63041
		LAST = 6,
		// Token: 0x0400F642 RID: 63042
		PAGEALLOCATION = 2,
		// Token: 0x0400F643 RID: 63043
		PAGERESERVATION = 5,
		// Token: 0x0400F644 RID: 63044
		RESERVEDPAGEALLOCATION = 3,
		// Token: 0x0400F645 RID: 63045
		VIRTUALCOMMIT = 1,
		// Token: 0x0400F646 RID: 63046
		VIRTUALRESERVE = 0
	}
}
