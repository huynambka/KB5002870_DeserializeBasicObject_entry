using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023CE RID: 9166
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class WebPartRibbonTab
	{
		// Token: 0x17006BF0 RID: 27632
		// (get) Token: 0x06016864 RID: 92260 RVA: 0x0089EFC4 File Offset: 0x0089D1C4
		// (set) Token: 0x06016865 RID: 92261 RVA: 0x0089EFCC File Offset: 0x0089D1CC
		public string Id { get; set; }

		// Token: 0x17006BF1 RID: 27633
		// (get) Token: 0x06016866 RID: 92262 RVA: 0x0089EFD5 File Offset: 0x0089D1D5
		// (set) Token: 0x06016867 RID: 92263 RVA: 0x0089EFDD File Offset: 0x0089D1DD
		public string VisibilityContext { get; set; }
	}
}
