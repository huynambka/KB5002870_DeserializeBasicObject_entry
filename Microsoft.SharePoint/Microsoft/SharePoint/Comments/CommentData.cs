using System;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x0200115B RID: 4443
	internal class CommentData
	{
		// Token: 0x17003564 RID: 13668
		// (get) Token: 0x0600B1E9 RID: 45545 RVA: 0x0047B8E7 File Offset: 0x00479AE7
		// (set) Token: 0x0600B1EA RID: 45546 RVA: 0x0047B8EF File Offset: 0x00479AEF
		internal string Text { get; set; }

		// Token: 0x17003565 RID: 13669
		// (get) Token: 0x0600B1EB RID: 45547 RVA: 0x0047B8F8 File Offset: 0x00479AF8
		// (set) Token: 0x0600B1EC RID: 45548 RVA: 0x0047B900 File Offset: 0x00479B00
		internal SPUser User { get; set; }

		// Token: 0x17003566 RID: 13670
		// (get) Token: 0x0600B1ED RID: 45549 RVA: 0x0047B909 File Offset: 0x00479B09
		// (set) Token: 0x0600B1EE RID: 45550 RVA: 0x0047B911 File Offset: 0x00479B11
		internal SPComment ParentComment { get; set; }
	}
}
