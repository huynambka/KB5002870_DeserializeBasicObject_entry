using System;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E8E RID: 11918
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class WebPartGallerySource
	{
		// Token: 0x1700958A RID: 38282
		// (get) Token: 0x0601CD40 RID: 118080
		public abstract string Id { get; }

		// Token: 0x1700958B RID: 38283
		// (get) Token: 0x0601CD41 RID: 118081
		public abstract bool InvalidateAfterAdd { get; }

		// Token: 0x0601CD42 RID: 118082
		public abstract void AddItemToPage(WebPartZoneBase zone, int zoneIndex, WebPartGalleryItem item, string wpid);

		// Token: 0x0601CD43 RID: 118083
		public abstract WebPartGalleryItem[] GetItems();
	}
}
