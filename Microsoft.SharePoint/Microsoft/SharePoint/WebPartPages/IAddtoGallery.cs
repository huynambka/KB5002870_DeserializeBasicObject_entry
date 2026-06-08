using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E85 RID: 11909
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public interface IAddtoGallery
	{
		// Token: 0x17009568 RID: 38248
		// (get) Token: 0x0601CCEC RID: 117996
		string GalleryOptions { get; }
	}
}
