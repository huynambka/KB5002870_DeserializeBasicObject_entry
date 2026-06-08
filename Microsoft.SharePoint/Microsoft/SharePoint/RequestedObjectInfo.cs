using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011B9 RID: 4537
	internal struct RequestedObjectInfo
	{
		// Token: 0x0600B5B8 RID: 46520 RVA: 0x0048FA77 File Offset: 0x0048DC77
		public RequestedObjectInfo(SPSecurableObject securableObject, SPList list, SPListItem listItem, SPSite site)
		{
			this.SecurableObject = securableObject;
			this.List = list;
			this.ListItem = listItem;
			this.Site = site;
			this.Web = null;
		}

		// Token: 0x0600B5B9 RID: 46521 RVA: 0x0048FA9D File Offset: 0x0048DC9D
		public RequestedObjectInfo(SPSecurableObject securableObject, SPList list, SPListItem listItem, SPSite site, SPWeb web)
		{
			this.SecurableObject = securableObject;
			this.List = list;
			this.ListItem = listItem;
			this.Site = site;
			this.Web = web;
		}

		// Token: 0x04006A8D RID: 27277
		public readonly SPSecurableObject SecurableObject;

		// Token: 0x04006A8E RID: 27278
		public readonly SPList List;

		// Token: 0x04006A8F RID: 27279
		public readonly SPListItem ListItem;

		// Token: 0x04006A90 RID: 27280
		public readonly SPSite Site;

		// Token: 0x04006A91 RID: 27281
		public readonly SPWeb Web;
	}
}
