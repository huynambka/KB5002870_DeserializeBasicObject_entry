using System;
using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A18 RID: 6680
	internal sealed class ThreadProcParamsBulkGet
	{
		// Token: 0x17005312 RID: 21266
		// (get) Token: 0x06010CB4 RID: 68788 RVA: 0x0067FD3D File Offset: 0x0067DF3D
		// (set) Token: 0x06010CB5 RID: 68789 RVA: 0x0067FD45 File Offset: 0x0067DF45
		internal string key { get; set; }

		// Token: 0x17005313 RID: 21267
		// (get) Token: 0x06010CB6 RID: 68790 RVA: 0x0067FD4E File Offset: 0x0067DF4E
		// (set) Token: 0x06010CB7 RID: 68791 RVA: 0x0067FD56 File Offset: 0x0067DF56
		internal string Augmentedkey { get; set; }

		// Token: 0x17005314 RID: 21268
		// (get) Token: 0x06010CB8 RID: 68792 RVA: 0x0067FD5F File Offset: 0x0067DF5F
		// (set) Token: 0x06010CB9 RID: 68793 RVA: 0x0067FD67 File Offset: 0x0067DF67
		internal ManualResetEvent Event { get; set; }

		// Token: 0x17005315 RID: 21269
		// (get) Token: 0x06010CBA RID: 68794 RVA: 0x0067FD70 File Offset: 0x0067DF70
		// (set) Token: 0x06010CBB RID: 68795 RVA: 0x0067FD78 File Offset: 0x0067DF78
		internal string Usage { get; set; }

		// Token: 0x17005316 RID: 21270
		// (get) Token: 0x06010CBC RID: 68796 RVA: 0x0067FD81 File Offset: 0x0067DF81
		// (set) Token: 0x06010CBD RID: 68797 RVA: 0x0067FD89 File Offset: 0x0067DF89
		internal SPDiagnosticsState DiagnosticsState { get; set; }

		// Token: 0x06010CBE RID: 68798 RVA: 0x0067FD92 File Offset: 0x0067DF92
		internal ThreadProcParamsBulkGet()
		{
		}
	}
}
