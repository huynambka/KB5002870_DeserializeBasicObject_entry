using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017B8 RID: 6072
	internal class DeploymentLookupList
	{
		// Token: 0x0600FC84 RID: 64644 RVA: 0x00636C14 File Offset: 0x00634E14
		internal DeploymentLookupList(Guid listId, string rootFolderUrl, bool includedInPackage)
		{
			this.ListId = listId;
			this.RootFolderUrl = rootFolderUrl;
			this.IncludedInPackage = includedInPackage;
		}

		// Token: 0x17004D92 RID: 19858
		// (get) Token: 0x0600FC85 RID: 64645 RVA: 0x00636C31 File Offset: 0x00634E31
		// (set) Token: 0x0600FC86 RID: 64646 RVA: 0x00636C39 File Offset: 0x00634E39
		internal Guid ListId
		{
			get
			{
				return this.m_listId;
			}
			set
			{
				this.m_listId = value;
			}
		}

		// Token: 0x17004D93 RID: 19859
		// (get) Token: 0x0600FC87 RID: 64647 RVA: 0x00636C42 File Offset: 0x00634E42
		// (set) Token: 0x0600FC88 RID: 64648 RVA: 0x00636C4A File Offset: 0x00634E4A
		internal string RootFolderUrl
		{
			get
			{
				return this.m_rootFolderUrl;
			}
			set
			{
				this.m_rootFolderUrl = value;
			}
		}

		// Token: 0x17004D94 RID: 19860
		// (get) Token: 0x0600FC89 RID: 64649 RVA: 0x00636C53 File Offset: 0x00634E53
		// (set) Token: 0x0600FC8A RID: 64650 RVA: 0x00636C5B File Offset: 0x00634E5B
		internal bool IncludedInPackage
		{
			get
			{
				return this.m_includedInPackage;
			}
			set
			{
				this.m_includedInPackage = value;
			}
		}

		// Token: 0x17004D95 RID: 19861
		// (get) Token: 0x0600FC8B RID: 64651 RVA: 0x00636C64 File Offset: 0x00634E64
		internal Dictionary<int, DeploymentLookupItem> Items
		{
			get
			{
				if (this.m_items == null)
				{
					this.m_items = new Dictionary<int, DeploymentLookupItem>();
				}
				return this.m_items;
			}
		}

		// Token: 0x04009BA4 RID: 39844
		private Guid m_listId;

		// Token: 0x04009BA5 RID: 39845
		private string m_rootFolderUrl;

		// Token: 0x04009BA6 RID: 39846
		private bool m_includedInPackage;

		// Token: 0x04009BA7 RID: 39847
		private Dictionary<int, DeploymentLookupItem> m_items;
	}
}
