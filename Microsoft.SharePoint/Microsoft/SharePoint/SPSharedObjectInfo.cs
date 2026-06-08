using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint
{
	// Token: 0x02001EE3 RID: 7907
	internal class SPSharedObjectInfo
	{
		// Token: 0x17005EF9 RID: 24313
		// (get) Token: 0x060139C4 RID: 80324 RVA: 0x0079905B File Offset: 0x0079725B
		internal SPSecurableObject SecurableObject
		{
			get
			{
				return this.securableObject;
			}
		}

		// Token: 0x17005EFA RID: 24314
		// (get) Token: 0x060139C5 RID: 80325 RVA: 0x00799063 File Offset: 0x00797263
		internal SPSharedObjectType ObjectType
		{
			get
			{
				return this.objectType;
			}
		}

		// Token: 0x17005EFB RID: 24315
		// (get) Token: 0x060139C6 RID: 80326 RVA: 0x0079906B File Offset: 0x0079726B
		internal SPSite Site
		{
			get
			{
				return this.site;
			}
		}

		// Token: 0x17005EFC RID: 24316
		// (get) Token: 0x060139C7 RID: 80327 RVA: 0x00799074 File Offset: 0x00797274
		internal SPCollaborationTypes SiteCollaborationType
		{
			get
			{
				if (this.siteCollaborationType == null)
				{
					if (this.site != null)
					{
						this.siteCollaborationType = new SPCollaborationTypes?(SPSharingSettingsManager.GetSiteEffectiveCollaborationType(this.site));
						ULS.SendTraceTag(22848333U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharedObjectInfo.SiteCollaborationType: site {0} effective collaboration type is: {1}.", new object[]
						{
							this.site.Url,
							this.siteCollaborationType
						});
					}
					else
					{
						this.siteCollaborationType = new SPCollaborationTypes?(SPCollaborationTypes.None);
						ULS.SendTraceTag(22848334U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharedObjectInfo.SiteCollaborationType: site is null, return SPCollaborationTypes.None as site collaboration type.");
					}
				}
				return this.siteCollaborationType.Value;
			}
		}

		// Token: 0x060139C8 RID: 80328 RVA: 0x00799118 File Offset: 0x00797318
		public SPSharedObjectInfo(SPSecurableObject secObject)
		{
			if (secObject == null)
			{
				ULS.SendTraceTag(20480641U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharedObjectInfo: securable object is null.");
				throw new ArgumentNullException("secObject");
			}
			this.securableObject = secObject;
			if (secObject is SPListItem)
			{
				SPListItem splistItem = secObject as SPListItem;
				this.objectType = SPSharedObjectType.Item;
				this.site = splistItem.Web.Site;
				return;
			}
			if (secObject is SPList)
			{
				SPList splist = secObject as SPList;
				this.objectType = SPSharedObjectType.List;
				this.site = splist.ParentWeb.Site;
				return;
			}
			if (secObject is SPWeb)
			{
				SPWeb spweb = secObject as SPWeb;
				this.objectType = SPSharedObjectType.Web;
				this.site = spweb.Site;
			}
		}

		// Token: 0x0400CC89 RID: 52361
		private SPSecurableObject securableObject;

		// Token: 0x0400CC8A RID: 52362
		private SPSharedObjectType objectType;

		// Token: 0x0400CC8B RID: 52363
		private SPSite site;

		// Token: 0x0400CC8C RID: 52364
		private SPCollaborationTypes? siteCollaborationType = null;
	}
}
