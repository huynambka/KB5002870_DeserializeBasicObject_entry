using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003490 RID: 13456
	internal class QuotaStateRange
	{
		// Token: 0x0601F653 RID: 128595 RVA: 0x00ACA421 File Offset: 0x00AC8621
		public QuotaStateRange(long endRange, double nearingPercentage)
		{
			this.EndRangeInBytes = endRange;
			this.QuotaNearingPercentage = nearingPercentage;
		}

		// Token: 0x1700A1E9 RID: 41449
		// (get) Token: 0x0601F654 RID: 128596 RVA: 0x00ACA437 File Offset: 0x00AC8637
		// (set) Token: 0x0601F655 RID: 128597 RVA: 0x00ACA43F File Offset: 0x00AC863F
		public long EndRangeInBytes { get; private set; }

		// Token: 0x1700A1EA RID: 41450
		// (get) Token: 0x0601F656 RID: 128598 RVA: 0x00ACA448 File Offset: 0x00AC8648
		// (set) Token: 0x0601F657 RID: 128599 RVA: 0x00ACA450 File Offset: 0x00AC8650
		public double QuotaNearingPercentage { get; private set; }
	}
}
