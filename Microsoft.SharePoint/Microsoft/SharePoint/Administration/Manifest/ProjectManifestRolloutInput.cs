using System;

namespace Microsoft.SharePoint.Administration.Manifest
{
	// Token: 0x02000AEC RID: 2796
	public class ProjectManifestRolloutInput
	{
		// Token: 0x1700230C RID: 8972
		// (get) Token: 0x0600785D RID: 30813 RVA: 0x0037CC57 File Offset: 0x0037AE57
		// (set) Token: 0x0600785E RID: 30814 RVA: 0x0037CC5F File Offset: 0x0037AE5F
		public Guid ManifestId { get; set; }

		// Token: 0x1700230D RID: 8973
		// (get) Token: 0x0600785F RID: 30815 RVA: 0x0037CC68 File Offset: 0x0037AE68
		// (set) Token: 0x06007860 RID: 30816 RVA: 0x0037CC70 File Offset: 0x0037AE70
		public string ManifestName { get; set; }

		// Token: 0x1700230E RID: 8974
		// (get) Token: 0x06007861 RID: 30817 RVA: 0x0037CC79 File Offset: 0x0037AE79
		// (set) Token: 0x06007862 RID: 30818 RVA: 0x0037CC81 File Offset: 0x0037AE81
		public string BuildNumber { get; set; }

		// Token: 0x1700230F RID: 8975
		// (get) Token: 0x06007863 RID: 30819 RVA: 0x0037CC8A File Offset: 0x0037AE8A
		// (set) Token: 0x06007864 RID: 30820 RVA: 0x0037CC92 File Offset: 0x0037AE92
		public string Project { get; set; }

		// Token: 0x17002310 RID: 8976
		// (get) Token: 0x06007865 RID: 30821 RVA: 0x0037CC9B File Offset: 0x0037AE9B
		// (set) Token: 0x06007866 RID: 30822 RVA: 0x0037CCA3 File Offset: 0x0037AEA3
		public int FarmId { get; set; }

		// Token: 0x17002311 RID: 8977
		// (get) Token: 0x06007867 RID: 30823 RVA: 0x0037CCAC File Offset: 0x0037AEAC
		// (set) Token: 0x06007868 RID: 30824 RVA: 0x0037CCB4 File Offset: 0x0037AEB4
		public string FarmLabel { get; set; }

		// Token: 0x17002312 RID: 8978
		// (get) Token: 0x06007869 RID: 30825 RVA: 0x0037CCBD File Offset: 0x0037AEBD
		// (set) Token: 0x0600786A RID: 30826 RVA: 0x0037CCC5 File Offset: 0x0037AEC5
		public DateTime RolloutDate { get; set; }
	}
}
