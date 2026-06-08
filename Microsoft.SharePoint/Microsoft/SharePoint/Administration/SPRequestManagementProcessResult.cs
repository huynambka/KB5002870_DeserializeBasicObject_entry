using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AFE RID: 2814
	internal class SPRequestManagementProcessResult
	{
		// Token: 0x1700233F RID: 9023
		// (get) Token: 0x06007903 RID: 30979 RVA: 0x0037FBB8 File Offset: 0x0037DDB8
		// (set) Token: 0x06007904 RID: 30980 RVA: 0x0037FBC0 File Offset: 0x0037DDC0
		public bool IsThrottled { get; set; }

		// Token: 0x17002340 RID: 9024
		// (get) Token: 0x06007905 RID: 30981 RVA: 0x0037FBC9 File Offset: 0x0037DDC9
		// (set) Token: 0x06007906 RID: 30982 RVA: 0x0037FBD1 File Offset: 0x0037DDD1
		public bool IsFailedRequest { get; set; }

		// Token: 0x17002341 RID: 9025
		// (get) Token: 0x06007907 RID: 30983 RVA: 0x0037FBDA File Offset: 0x0037DDDA
		// (set) Token: 0x06007908 RID: 30984 RVA: 0x0037FBE2 File Offset: 0x0037DDE2
		public SPRoutingMachineInfo RouteTarget { get; set; }

		// Token: 0x17002342 RID: 9026
		// (get) Token: 0x06007909 RID: 30985 RVA: 0x0037FBEB File Offset: 0x0037DDEB
		// (set) Token: 0x0600790A RID: 30986 RVA: 0x0037FBF3 File Offset: 0x0037DDF3
		public long? UploadDuration { get; set; }

		// Token: 0x17002343 RID: 9027
		// (get) Token: 0x0600790B RID: 30987 RVA: 0x0037FBFC File Offset: 0x0037DDFC
		// (set) Token: 0x0600790C RID: 30988 RVA: 0x0037FC04 File Offset: 0x0037DE04
		public long? ResponseDuration { get; set; }

		// Token: 0x17002344 RID: 9028
		// (get) Token: 0x0600790D RID: 30989 RVA: 0x0037FC0D File Offset: 0x0037DE0D
		// (set) Token: 0x0600790E RID: 30990 RVA: 0x0037FC15 File Offset: 0x0037DE15
		public long? DownloadDuration { get; set; }
	}
}
