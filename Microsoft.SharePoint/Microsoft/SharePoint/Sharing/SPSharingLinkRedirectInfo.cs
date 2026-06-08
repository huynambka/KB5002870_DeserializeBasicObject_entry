using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EC8 RID: 7880
	internal class SPSharingLinkRedirectInfo
	{
		// Token: 0x06013808 RID: 79880 RVA: 0x0078B613 File Offset: 0x00789813
		internal SPSharingLinkRedirectInfo()
		{
		}

		// Token: 0x17005E82 RID: 24194
		// (get) Token: 0x06013809 RID: 79881 RVA: 0x0078B61B File Offset: 0x0078981B
		// (set) Token: 0x0601380A RID: 79882 RVA: 0x0078B623 File Offset: 0x00789823
		internal SPSharingLinkRedirectTarget Target { get; set; }

		// Token: 0x17005E83 RID: 24195
		// (get) Token: 0x0601380B RID: 79883 RVA: 0x0078B62C File Offset: 0x0078982C
		// (set) Token: 0x0601380C RID: 79884 RVA: 0x0078B634 File Offset: 0x00789834
		internal string UrlWithoutQueryString { get; set; }

		// Token: 0x17005E84 RID: 24196
		// (get) Token: 0x0601380D RID: 79885 RVA: 0x0078B63D File Offset: 0x0078983D
		// (set) Token: 0x0601380E RID: 79886 RVA: 0x0078B645 File Offset: 0x00789845
		internal string QueryString { get; set; }

		// Token: 0x17005E85 RID: 24197
		// (get) Token: 0x0601380F RID: 79887 RVA: 0x0078B64E File Offset: 0x0078984E
		// (set) Token: 0x06013810 RID: 79888 RVA: 0x0078B656 File Offset: 0x00789856
		internal SPRedirectFlags RedirectFlags { get; set; }
	}
}
