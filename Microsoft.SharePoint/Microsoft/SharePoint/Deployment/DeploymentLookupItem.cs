using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017B7 RID: 6071
	internal class DeploymentLookupItem
	{
		// Token: 0x0600FC78 RID: 64632 RVA: 0x00636B9A File Offset: 0x00634D9A
		internal DeploymentLookupItem(int itemId)
		{
			this.ItemId = itemId;
		}

		// Token: 0x0600FC79 RID: 64633 RVA: 0x00636BA9 File Offset: 0x00634DA9
		internal DeploymentLookupItem(int itemId, Guid listId)
		{
			this.ItemId = itemId;
			this.ListId = listId;
		}

		// Token: 0x17004D8D RID: 19853
		// (get) Token: 0x0600FC7A RID: 64634 RVA: 0x00636BBF File Offset: 0x00634DBF
		// (set) Token: 0x0600FC7B RID: 64635 RVA: 0x00636BC7 File Offset: 0x00634DC7
		internal int ItemId
		{
			get
			{
				return this.m_itemId;
			}
			set
			{
				this.m_itemId = value;
			}
		}

		// Token: 0x17004D8E RID: 19854
		// (get) Token: 0x0600FC7C RID: 64636 RVA: 0x00636BD0 File Offset: 0x00634DD0
		// (set) Token: 0x0600FC7D RID: 64637 RVA: 0x00636BD8 File Offset: 0x00634DD8
		internal string Url
		{
			get
			{
				return this.m_url;
			}
			set
			{
				this.m_url = value;
			}
		}

		// Token: 0x17004D8F RID: 19855
		// (get) Token: 0x0600FC7E RID: 64638 RVA: 0x00636BE1 File Offset: 0x00634DE1
		// (set) Token: 0x0600FC7F RID: 64639 RVA: 0x00636BE9 File Offset: 0x00634DE9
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

		// Token: 0x17004D90 RID: 19856
		// (get) Token: 0x0600FC80 RID: 64640 RVA: 0x00636BF2 File Offset: 0x00634DF2
		// (set) Token: 0x0600FC81 RID: 64641 RVA: 0x00636BFA File Offset: 0x00634DFA
		internal Guid DocId
		{
			get
			{
				return this.m_docId;
			}
			set
			{
				this.m_docId = value;
			}
		}

		// Token: 0x17004D91 RID: 19857
		// (get) Token: 0x0600FC82 RID: 64642 RVA: 0x00636C03 File Offset: 0x00634E03
		// (set) Token: 0x0600FC83 RID: 64643 RVA: 0x00636C0B File Offset: 0x00634E0B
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

		// Token: 0x04009B9F RID: 39839
		private int m_itemId;

		// Token: 0x04009BA0 RID: 39840
		private Guid m_docId;

		// Token: 0x04009BA1 RID: 39841
		private string m_url;

		// Token: 0x04009BA2 RID: 39842
		private bool m_includedInPackage;

		// Token: 0x04009BA3 RID: 39843
		private Guid m_listId;
	}
}
