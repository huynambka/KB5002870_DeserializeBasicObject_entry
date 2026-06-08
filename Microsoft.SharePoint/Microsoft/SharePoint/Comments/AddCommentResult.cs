using System;
using Microsoft.SharePoint.Activities;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x02001159 RID: 4441
	internal class AddCommentResult
	{
		// Token: 0x1700355F RID: 13663
		// (get) Token: 0x0600B1DD RID: 45533 RVA: 0x0047B882 File Offset: 0x00479A82
		// (set) Token: 0x0600B1DE RID: 45534 RVA: 0x0047B88A File Offset: 0x00479A8A
		internal SPComment Comment { get; set; }

		// Token: 0x17003560 RID: 13664
		// (get) Token: 0x0600B1DF RID: 45535 RVA: 0x0047B893 File Offset: 0x00479A93
		// (set) Token: 0x0600B1E0 RID: 45536 RVA: 0x0047B89B File Offset: 0x00479A9B
		internal ActivityCreationAttributes ActivityAttributes { get; set; }
	}
}
