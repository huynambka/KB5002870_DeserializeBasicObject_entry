using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027DE RID: 10206
	internal enum SqlserverPageError
	{
		// Token: 0x0400FE62 RID: 65122
		BADCHECKSUM = 2,
		// Token: 0x0400FE63 RID: 65123
		DEALLOCATED = 7,
		// Token: 0x0400FE64 RID: 65124
		FORMATTED = 6,
		// Token: 0x0400FE65 RID: 65125
		ILLEGALHIGH = 8,
		// Token: 0x0400FE66 RID: 65126
		ILLEGALLOW = 0,
		// Token: 0x0400FE67 RID: 65127
		IOERROR,
		// Token: 0x0400FE68 RID: 65128
		REPAIRED = 5,
		// Token: 0x0400FE69 RID: 65129
		RESTORED = 4,
		// Token: 0x0400FE6A RID: 65130
		TORNPAGE = 3
	}
}
