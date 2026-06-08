using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000930 RID: 2352
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPListItemLastModifiedDate
	{
		// Token: 0x060061B2 RID: 25010 RVA: 0x002E21AC File Offset: 0x002E03AC
		internal SPListItemLastModifiedDate(Uri uriListRootFolderUrl)
		{
			this.m_uriListRootFolderUrl = uriListRootFolderUrl;
		}

		// Token: 0x17001B8B RID: 7051
		// (get) Token: 0x060061B3 RID: 25011 RVA: 0x002E2215 File Offset: 0x002E0415
		// (set) Token: 0x060061B4 RID: 25012 RVA: 0x002E221D File Offset: 0x002E041D
		public Guid SubscriptionId
		{
			get
			{
				return this.m_subscriptionId;
			}
			internal set
			{
				this.m_subscriptionId = value;
			}
		}

		// Token: 0x17001B8C RID: 7052
		// (get) Token: 0x060061B5 RID: 25013 RVA: 0x002E2226 File Offset: 0x002E0426
		// (set) Token: 0x060061B6 RID: 25014 RVA: 0x002E222E File Offset: 0x002E042E
		public Guid DatabaseId
		{
			get
			{
				return this.m_dbId;
			}
			internal set
			{
				this.m_dbId = value;
			}
		}

		// Token: 0x17001B8D RID: 7053
		// (get) Token: 0x060061B7 RID: 25015 RVA: 0x002E2237 File Offset: 0x002E0437
		// (set) Token: 0x060061B8 RID: 25016 RVA: 0x002E223F File Offset: 0x002E043F
		public Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
			internal set
			{
				this.m_siteId = value;
			}
		}

		// Token: 0x17001B8E RID: 7054
		// (get) Token: 0x060061B9 RID: 25017 RVA: 0x002E2248 File Offset: 0x002E0448
		// (set) Token: 0x060061BA RID: 25018 RVA: 0x002E2250 File Offset: 0x002E0450
		public Guid WebId
		{
			get
			{
				return this.m_webId;
			}
			internal set
			{
				this.m_webId = value;
			}
		}

		// Token: 0x17001B8F RID: 7055
		// (get) Token: 0x060061BB RID: 25019 RVA: 0x002E2259 File Offset: 0x002E0459
		// (set) Token: 0x060061BC RID: 25020 RVA: 0x002E2261 File Offset: 0x002E0461
		public Guid ListId
		{
			get
			{
				return this.m_listId;
			}
			internal set
			{
				this.m_listId = value;
			}
		}

		// Token: 0x17001B90 RID: 7056
		// (get) Token: 0x060061BD RID: 25021 RVA: 0x002E226A File Offset: 0x002E046A
		public Uri ListRootFolderUrl
		{
			get
			{
				return this.m_uriListRootFolderUrl;
			}
		}

		// Token: 0x17001B91 RID: 7057
		// (get) Token: 0x060061BE RID: 25022 RVA: 0x002E2272 File Offset: 0x002E0472
		// (set) Token: 0x060061BF RID: 25023 RVA: 0x002E227A File Offset: 0x002E047A
		public DateTime? LastItemModifiedDate
		{
			get
			{
				return this.m_dtLastItemModifiedDate;
			}
			internal set
			{
				this.m_dtLastItemModifiedDate = value;
			}
		}

		// Token: 0x17001B92 RID: 7058
		// (get) Token: 0x060061C0 RID: 25024 RVA: 0x002E2283 File Offset: 0x002E0483
		// (set) Token: 0x060061C1 RID: 25025 RVA: 0x002E228B File Offset: 0x002E048B
		public DateTime? LastItemDeletedDate
		{
			get
			{
				return this.m_dtLastItemDeletedDate;
			}
			internal set
			{
				this.m_dtLastItemDeletedDate = value;
			}
		}

		// Token: 0x17001B93 RID: 7059
		// (get) Token: 0x060061C2 RID: 25026 RVA: 0x002E2294 File Offset: 0x002E0494
		public bool Exists
		{
			get
			{
				return this.m_dtLastItemModifiedDate != null;
			}
		}

		// Token: 0x060061C3 RID: 25027 RVA: 0x002E22A4 File Offset: 0x002E04A4
		internal void ClearResults()
		{
			this.m_subscriptionId = Guid.Empty;
			this.m_dbId = Guid.Empty;
			this.m_siteId = Guid.Empty;
			this.m_webId = Guid.Empty;
			this.m_listId = Guid.Empty;
			this.m_dtLastItemModifiedDate = null;
			this.m_dtLastItemDeletedDate = null;
		}

		// Token: 0x04003A5C RID: 14940
		private Guid m_subscriptionId = Guid.Empty;

		// Token: 0x04003A5D RID: 14941
		private Guid m_dbId = Guid.Empty;

		// Token: 0x04003A5E RID: 14942
		private Guid m_siteId = Guid.Empty;

		// Token: 0x04003A5F RID: 14943
		private Guid m_webId = Guid.Empty;

		// Token: 0x04003A60 RID: 14944
		private Guid m_listId = Guid.Empty;

		// Token: 0x04003A61 RID: 14945
		private Uri m_uriListRootFolderUrl;

		// Token: 0x04003A62 RID: 14946
		private DateTime? m_dtLastItemModifiedDate = null;

		// Token: 0x04003A63 RID: 14947
		private DateTime? m_dtLastItemDeletedDate = null;
	}
}
