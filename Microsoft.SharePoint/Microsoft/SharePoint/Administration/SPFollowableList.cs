using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008EB RID: 2283
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPFollowableList
	{
		// Token: 0x06005E53 RID: 24147 RVA: 0x002D01CC File Offset: 0x002CE3CC
		internal SPFollowableList(Guid siteSubscriptionId, Guid siteId, Guid webId, Guid listId, DateTime dtLastItemModifiedDate, DateTime dtLastItemDeletedDate, Uri uriListRootFolderUrl)
		{
			this.m_subscriptionId = siteSubscriptionId;
			this.m_siteId = siteId;
			this.m_webId = webId;
			this.m_listId = listId;
			this.m_dtLastItemModifiedDate = dtLastItemModifiedDate;
			this.m_dtLastItemDeletedDate = dtLastItemDeletedDate;
			this.m_uriListRootFolderUrl = uriListRootFolderUrl;
		}

		// Token: 0x17001A67 RID: 6759
		// (get) Token: 0x06005E54 RID: 24148 RVA: 0x002D0209 File Offset: 0x002CE409
		public Guid SiteSubscriptionId
		{
			get
			{
				return this.m_subscriptionId;
			}
		}

		// Token: 0x17001A68 RID: 6760
		// (get) Token: 0x06005E55 RID: 24149 RVA: 0x002D0211 File Offset: 0x002CE411
		public Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
		}

		// Token: 0x17001A69 RID: 6761
		// (get) Token: 0x06005E56 RID: 24150 RVA: 0x002D0219 File Offset: 0x002CE419
		public Guid WebId
		{
			get
			{
				return this.m_webId;
			}
		}

		// Token: 0x17001A6A RID: 6762
		// (get) Token: 0x06005E57 RID: 24151 RVA: 0x002D0221 File Offset: 0x002CE421
		public Guid ListId
		{
			get
			{
				return this.m_listId;
			}
		}

		// Token: 0x17001A6B RID: 6763
		// (get) Token: 0x06005E58 RID: 24152 RVA: 0x002D0229 File Offset: 0x002CE429
		public DateTime LastItemModifiedDate
		{
			get
			{
				return this.m_dtLastItemModifiedDate;
			}
		}

		// Token: 0x17001A6C RID: 6764
		// (get) Token: 0x06005E59 RID: 24153 RVA: 0x002D0231 File Offset: 0x002CE431
		public DateTime LastItemDeletedDate
		{
			get
			{
				return this.m_dtLastItemDeletedDate;
			}
		}

		// Token: 0x17001A6D RID: 6765
		// (get) Token: 0x06005E5A RID: 24154 RVA: 0x002D0239 File Offset: 0x002CE439
		public Uri ListRootFolderUrl
		{
			get
			{
				return this.m_uriListRootFolderUrl;
			}
		}

		// Token: 0x040038E4 RID: 14564
		private Guid m_subscriptionId;

		// Token: 0x040038E5 RID: 14565
		private Guid m_siteId;

		// Token: 0x040038E6 RID: 14566
		private Guid m_webId;

		// Token: 0x040038E7 RID: 14567
		private Guid m_listId;

		// Token: 0x040038E8 RID: 14568
		private DateTime m_dtLastItemModifiedDate;

		// Token: 0x040038E9 RID: 14569
		private DateTime m_dtLastItemDeletedDate;

		// Token: 0x040038EA RID: 14570
		private Uri m_uriListRootFolderUrl;
	}
}
