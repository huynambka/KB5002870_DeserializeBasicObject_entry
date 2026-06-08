using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B61 RID: 7009
	internal sealed class SPOAuthPerformanceCounter
	{
		// Token: 0x060116DD RID: 71389 RVA: 0x006C81F9 File Offset: 0x006C63F9
		public SPOAuthPerformanceCounter(PCIDBase pcid)
		{
			this.PCID = pcid;
		}

		// Token: 0x1700552D RID: 21805
		// (get) Token: 0x060116DE RID: 71390 RVA: 0x006C8208 File Offset: 0x006C6408
		// (set) Token: 0x060116DF RID: 71391 RVA: 0x006C8210 File Offset: 0x006C6410
		private PCIDBase PCID { get; set; }

		// Token: 0x060116E0 RID: 71392 RVA: 0x006C8219 File Offset: 0x006C6419
		public void Increment(long value)
		{
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(this.PCID, value);
		}

		// Token: 0x060116E1 RID: 71393 RVA: 0x006C822C File Offset: 0x006C642C
		public void Increment()
		{
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(this.PCID, 1L);
		}
	}
}
