using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023CF RID: 9167
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class WebPartRibbonContextualGroup
	{
		// Token: 0x17006BF2 RID: 27634
		// (get) Token: 0x06016869 RID: 92265 RVA: 0x0089EFEE File Offset: 0x0089D1EE
		// (set) Token: 0x0601686A RID: 92266 RVA: 0x0089EFF6 File Offset: 0x0089D1F6
		public string Id { get; set; }

		// Token: 0x17006BF3 RID: 27635
		// (get) Token: 0x0601686B RID: 92267 RVA: 0x0089EFFF File Offset: 0x0089D1FF
		// (set) Token: 0x0601686C RID: 92268 RVA: 0x0089F007 File Offset: 0x0089D207
		public string VisibilityContext { get; set; }

		// Token: 0x17006BF4 RID: 27636
		// (get) Token: 0x0601686D RID: 92269 RVA: 0x0089F010 File Offset: 0x0089D210
		// (set) Token: 0x0601686E RID: 92270 RVA: 0x0089F018 File Offset: 0x0089D218
		public string Command { get; set; }
	}
}
