using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Internal.SitePages
{
	// Token: 0x02001EED RID: 7917
	internal sealed class SitePageContent
	{
		// Token: 0x17005F08 RID: 24328
		// (get) Token: 0x06013A28 RID: 80424 RVA: 0x0079DA04 File Offset: 0x0079BC04
		// (set) Token: 0x06013A29 RID: 80425 RVA: 0x0079DA0C File Offset: 0x0079BC0C
		public string CanvasContent1 { get; set; }

		// Token: 0x17005F09 RID: 24329
		// (get) Token: 0x06013A2A RID: 80426 RVA: 0x0079DA15 File Offset: 0x0079BC15
		// (set) Token: 0x06013A2B RID: 80427 RVA: 0x0079DA1D File Offset: 0x0079BC1D
		public string LayoutWebpartsContent { get; set; }

		// Token: 0x17005F0A RID: 24330
		// (get) Token: 0x06013A2C RID: 80428 RVA: 0x0079DA26 File Offset: 0x0079BC26
		// (set) Token: 0x06013A2D RID: 80429 RVA: 0x0079DA2E File Offset: 0x0079BC2E
		public Dictionary<string, string> AlternativeUrlMap { get; set; }
	}
}
