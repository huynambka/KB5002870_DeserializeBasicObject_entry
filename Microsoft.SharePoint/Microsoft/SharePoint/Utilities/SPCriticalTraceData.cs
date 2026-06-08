using System;
using System.Diagnostics;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020F6 RID: 8438
	internal sealed class SPCriticalTraceData
	{
		// Token: 0x1700633D RID: 25405
		// (get) Token: 0x06014B4C RID: 84812 RVA: 0x007FF20F File Offset: 0x007FD40F
		// (set) Token: 0x06014B4D RID: 84813 RVA: 0x007FF217 File Offset: 0x007FD417
		public uint TagID { get; set; }

		// Token: 0x1700633E RID: 25406
		// (get) Token: 0x06014B4E RID: 84814 RVA: 0x007FF220 File Offset: 0x007FD420
		// (set) Token: 0x06014B4F RID: 84815 RVA: 0x007FF228 File Offset: 0x007FD428
		public string Category { get; set; }

		// Token: 0x1700633F RID: 25407
		// (get) Token: 0x06014B50 RID: 84816 RVA: 0x007FF231 File Offset: 0x007FD431
		// (set) Token: 0x06014B51 RID: 84817 RVA: 0x007FF239 File Offset: 0x007FD439
		public ULSTraceLevel Level { get; set; }

		// Token: 0x17006340 RID: 25408
		// (get) Token: 0x06014B52 RID: 84818 RVA: 0x007FF242 File Offset: 0x007FD442
		// (set) Token: 0x06014B53 RID: 84819 RVA: 0x007FF24A File Offset: 0x007FD44A
		public string Message { get; set; }

		// Token: 0x17006341 RID: 25409
		// (get) Token: 0x06014B54 RID: 84820 RVA: 0x007FF253 File Offset: 0x007FD453
		// (set) Token: 0x06014B55 RID: 84821 RVA: 0x007FF25B File Offset: 0x007FD45B
		public StackTrace StackTrace { get; set; }
	}
}
