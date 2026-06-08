using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001490 RID: 5264
	internal class SPFolderUpdateInformation
	{
		// Token: 0x1700410A RID: 16650
		// (get) Token: 0x0600D4FB RID: 54523 RVA: 0x0054611E File Offset: 0x0054431E
		// (set) Token: 0x0600D4FC RID: 54524 RVA: 0x00546126 File Offset: 0x00544326
		internal bool UseIncomingLastModifiedTime { get; set; }

		// Token: 0x1700410B RID: 16651
		// (get) Token: 0x0600D4FD RID: 54525 RVA: 0x0054612F File Offset: 0x0054432F
		// (set) Token: 0x0600D4FE RID: 54526 RVA: 0x00546137 File Offset: 0x00544337
		internal bool UseIncomingCreatedTime { get; set; }

		// Token: 0x1700410C RID: 16652
		// (get) Token: 0x0600D4FF RID: 54527 RVA: 0x00546140 File Offset: 0x00544340
		// (set) Token: 0x0600D500 RID: 54528 RVA: 0x00546148 File Offset: 0x00544348
		internal string MatchingETag { get; set; }

		// Token: 0x1700410D RID: 16653
		// (get) Token: 0x0600D501 RID: 54529 RVA: 0x00546151 File Offset: 0x00544351
		// (set) Token: 0x0600D502 RID: 54530 RVA: 0x00546159 File Offset: 0x00544359
		internal Guid OriginatorId { get; set; }

		// Token: 0x1700410E RID: 16654
		// (get) Token: 0x0600D503 RID: 54531 RVA: 0x00546162 File Offset: 0x00544362
		// (set) Token: 0x0600D504 RID: 54532 RVA: 0x0054616A File Offset: 0x0054436A
		internal bool UpdateNoVersion { get; set; }

		// Token: 0x0600D505 RID: 54533 RVA: 0x00546173 File Offset: 0x00544373
		internal SPFolderUpdateInformation()
		{
			this.UseIncomingLastModifiedTime = false;
			this.UseIncomingCreatedTime = false;
			this.MatchingETag = null;
			this.OriginatorId = Guid.Empty;
			this.UpdateNoVersion = false;
		}
	}
}
