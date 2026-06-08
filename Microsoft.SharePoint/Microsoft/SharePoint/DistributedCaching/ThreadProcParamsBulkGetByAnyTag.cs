using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A19 RID: 6681
	internal sealed class ThreadProcParamsBulkGetByAnyTag
	{
		// Token: 0x17005317 RID: 21271
		// (get) Token: 0x06010CBF RID: 68799 RVA: 0x0067FD9A File Offset: 0x0067DF9A
		// (set) Token: 0x06010CC0 RID: 68800 RVA: 0x0067FDA2 File Offset: 0x0067DFA2
		internal IEnumerable<string> Tags { get; set; }

		// Token: 0x17005318 RID: 21272
		// (get) Token: 0x06010CC1 RID: 68801 RVA: 0x0067FDAB File Offset: 0x0067DFAB
		// (set) Token: 0x06010CC2 RID: 68802 RVA: 0x0067FDB3 File Offset: 0x0067DFB3
		internal string Region { get; set; }

		// Token: 0x17005319 RID: 21273
		// (get) Token: 0x06010CC3 RID: 68803 RVA: 0x0067FDBC File Offset: 0x0067DFBC
		// (set) Token: 0x06010CC4 RID: 68804 RVA: 0x0067FDC4 File Offset: 0x0067DFC4
		internal string Identifier { get; set; }

		// Token: 0x1700531A RID: 21274
		// (get) Token: 0x06010CC5 RID: 68805 RVA: 0x0067FDCD File Offset: 0x0067DFCD
		// (set) Token: 0x06010CC6 RID: 68806 RVA: 0x0067FDD5 File Offset: 0x0067DFD5
		internal string AugmentedRegion { get; set; }

		// Token: 0x1700531B RID: 21275
		// (get) Token: 0x06010CC7 RID: 68807 RVA: 0x0067FDDE File Offset: 0x0067DFDE
		// (set) Token: 0x06010CC8 RID: 68808 RVA: 0x0067FDE6 File Offset: 0x0067DFE6
		internal ManualResetEvent Event { get; set; }

		// Token: 0x1700531C RID: 21276
		// (get) Token: 0x06010CC9 RID: 68809 RVA: 0x0067FDEF File Offset: 0x0067DFEF
		// (set) Token: 0x06010CCA RID: 68810 RVA: 0x0067FDF7 File Offset: 0x0067DFF7
		internal string Usage { get; set; }

		// Token: 0x1700531D RID: 21277
		// (get) Token: 0x06010CCB RID: 68811 RVA: 0x0067FE00 File Offset: 0x0067E000
		// (set) Token: 0x06010CCC RID: 68812 RVA: 0x0067FE08 File Offset: 0x0067E008
		internal int NumberOfObjectsRequestedPerTag { get; set; }

		// Token: 0x1700531E RID: 21278
		// (get) Token: 0x06010CCD RID: 68813 RVA: 0x0067FE11 File Offset: 0x0067E011
		// (set) Token: 0x06010CCE RID: 68814 RVA: 0x0067FE19 File Offset: 0x0067E019
		internal SPDiagnosticsState DiagnosticsState { get; set; }

		// Token: 0x06010CCF RID: 68815 RVA: 0x0067FE22 File Offset: 0x0067E022
		internal ThreadProcParamsBulkGetByAnyTag()
		{
		}
	}
}
