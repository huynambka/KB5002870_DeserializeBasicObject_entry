using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200165E RID: 5726
	internal sealed class SPSiteUpgradeParameters
	{
		// Token: 0x170046FE RID: 18174
		// (get) Token: 0x0600E88E RID: 59534 RVA: 0x005B1C21 File Offset: 0x005AFE21
		// (set) Token: 0x0600E88F RID: 59535 RVA: 0x005B1C29 File Offset: 0x005AFE29
		public SPSiteUpgradeType UpgradeType { get; set; }

		// Token: 0x170046FF RID: 18175
		// (get) Token: 0x0600E890 RID: 59536 RVA: 0x005B1C32 File Offset: 0x005AFE32
		// (set) Token: 0x0600E891 RID: 59537 RVA: 0x005B1C3A File Offset: 0x005AFE3A
		public bool QueueOnly { get; set; }

		// Token: 0x17004700 RID: 18176
		// (get) Token: 0x0600E892 RID: 59538 RVA: 0x005B1C43 File Offset: 0x005AFE43
		// (set) Token: 0x0600E893 RID: 59539 RVA: 0x005B1C4B File Offset: 0x005AFE4B
		public bool ConsoleOutput { get; set; }

		// Token: 0x17004701 RID: 18177
		// (get) Token: 0x0600E894 RID: 59540 RVA: 0x005B1C54 File Offset: 0x005AFE54
		// (set) Token: 0x0600E895 RID: 59541 RVA: 0x005B1C5C File Offset: 0x005AFE5C
		public bool ThrowIfUpgradeNotNeeded { get; set; }

		// Token: 0x17004702 RID: 18178
		// (get) Token: 0x0600E896 RID: 59542 RVA: 0x005B1C65 File Offset: 0x005AFE65
		// (set) Token: 0x0600E897 RID: 59543 RVA: 0x005B1C6D File Offset: 0x005AFE6D
		public bool SendEmail { get; set; }

		// Token: 0x17004703 RID: 18179
		// (get) Token: 0x0600E898 RID: 59544 RVA: 0x005B1C76 File Offset: 0x005AFE76
		// (set) Token: 0x0600E899 RID: 59545 RVA: 0x005B1C7E File Offset: 0x005AFE7E
		public bool CheckConcurrentSiteUpgradeSession { get; set; }

		// Token: 0x17004704 RID: 18180
		// (get) Token: 0x0600E89A RID: 59546 RVA: 0x005B1C87 File Offset: 0x005AFE87
		// (set) Token: 0x0600E89B RID: 59547 RVA: 0x005B1C8F File Offset: 0x005AFE8F
		public byte Priority { get; set; }

		// Token: 0x17004705 RID: 18181
		// (get) Token: 0x0600E89C RID: 59548 RVA: 0x005B1C98 File Offset: 0x005AFE98
		// (set) Token: 0x0600E89D RID: 59549 RVA: 0x005B1CA0 File Offset: 0x005AFEA0
		public bool SkipPreChecks { get; set; }
	}
}
