using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D23 RID: 11555
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IListWebPart
	{
		// Token: 0x170091E2 RID: 37346
		// (get) Token: 0x0601BFD0 RID: 114640
		// (set) Token: 0x0601BFD1 RID: 114641
		int ViewId { get; set; }

		// Token: 0x170091E3 RID: 37347
		// (get) Token: 0x0601BFD2 RID: 114642
		// (set) Token: 0x0601BFD3 RID: 114643
		SPViewFlags ViewFlags { get; set; }

		// Token: 0x170091E4 RID: 37348
		// (get) Token: 0x0601BFD4 RID: 114644
		// (set) Token: 0x0601BFD5 RID: 114645
		PAGETYPE PageType { get; set; }

		// Token: 0x170091E5 RID: 37349
		// (get) Token: 0x0601BFD6 RID: 114646
		// (set) Token: 0x0601BFD7 RID: 114647
		Guid ListId { get; set; }
	}
}
