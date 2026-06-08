using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000931 RID: 2353
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPListItemLastModifiedDateQuery
	{
		// Token: 0x060061C4 RID: 25028 RVA: 0x002E2300 File Offset: 0x002E0500
		public SPListItemLastModifiedDateQuery()
		{
			this.m_rglm = new ArrayList();
		}

		// Token: 0x17001B94 RID: 7060
		// (get) Token: 0x060061C5 RID: 25029 RVA: 0x002E231E File Offset: 0x002E051E
		public int CountLimit
		{
			get
			{
				return 1000;
			}
		}

		// Token: 0x17001B95 RID: 7061
		// (get) Token: 0x060061C6 RID: 25030 RVA: 0x002E2325 File Offset: 0x002E0525
		internal ArrayList LastModifiedArray
		{
			get
			{
				return this.m_rglm;
			}
		}

		// Token: 0x17001B96 RID: 7062
		// (get) Token: 0x060061C7 RID: 25031 RVA: 0x002E232D File Offset: 0x002E052D
		// (set) Token: 0x060061C8 RID: 25032 RVA: 0x002E2335 File Offset: 0x002E0535
		public Guid SubscriptionId
		{
			get
			{
				return this.m_subscriptionId;
			}
			set
			{
				this.m_subscriptionId = value;
			}
		}

		// Token: 0x060061C9 RID: 25033 RVA: 0x002E2340 File Offset: 0x002E0540
		public void Add(Uri fullListRootFolderUrl)
		{
			if (this.m_rglm.Count >= this.CountLimit)
			{
				throw new NotSupportedException();
			}
			if (!fullListRootFolderUrl.IsAbsoluteUri)
			{
				throw new ArgumentException(WebPartPageResource.GetString("AbsoluteUriRequired"), "fullListRootFolderUrl");
			}
			SPListItemLastModifiedDate splistItemLastModifiedDate = new SPListItemLastModifiedDate(fullListRootFolderUrl);
			this.m_rglm.Add(splistItemLastModifiedDate);
		}

		// Token: 0x060061CA RID: 25034 RVA: 0x002E2397 File Offset: 0x002E0597
		public void Clear()
		{
			this.m_rglm.Clear();
		}

		// Token: 0x04003A64 RID: 14948
		private ArrayList m_rglm;

		// Token: 0x04003A65 RID: 14949
		private Guid m_subscriptionId = Guid.Empty;
	}
}
