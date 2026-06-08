using System;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200252C RID: 9516
	internal enum SPVirusReportStatus
	{
		// Token: 0x0400F172 RID: 61810
		Clean,
		// Token: 0x0400F173 RID: 61811
		DownloadCleaned,
		// Token: 0x0400F174 RID: 61812
		DownloadInfected,
		// Token: 0x0400F175 RID: 61813
		UploadCleaned,
		// Token: 0x0400F176 RID: 61814
		UploadInfected,
		// Token: 0x0400F177 RID: 61815
		UploadCleanedM,
		// Token: 0x0400F178 RID: 61816
		UploadInfectedM,
		// Token: 0x0400F179 RID: 61817
		DownloadDeleted,
		// Token: 0x0400F17A RID: 61818
		Timeout,
		// Token: 0x0400F17B RID: 61819
		DownloadBlocked
	}
}
