using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.SharePoint
{
	// Token: 0x0200168F RID: 5775
	internal class SPStorageMetricsResult
	{
		// Token: 0x170047C9 RID: 18377
		// (get) Token: 0x0600EAC4 RID: 60100 RVA: 0x005BDE0E File Offset: 0x005BC00E
		internal string RootUrl
		{
			get
			{
				return this.m_rootUrl;
			}
		}

		// Token: 0x170047CA RID: 18378
		// (get) Token: 0x0600EAC5 RID: 60101 RVA: 0x005BDE16 File Offset: 0x005BC016
		internal DataTable Items
		{
			get
			{
				return this.m_items;
			}
		}

		// Token: 0x170047CB RID: 18379
		// (get) Token: 0x0600EAC6 RID: 60102 RVA: 0x005BDE1E File Offset: 0x005BC01E
		internal Dictionary<string, string> DisplayNames
		{
			get
			{
				return this.m_displayNames;
			}
		}

		// Token: 0x170047CC RID: 18380
		// (get) Token: 0x0600EAC7 RID: 60103 RVA: 0x005BDE26 File Offset: 0x005BC026
		internal SPStorageMetricsItem Parent
		{
			get
			{
				return this.m_parent;
			}
		}

		// Token: 0x170047CD RID: 18381
		// (get) Token: 0x0600EAC8 RID: 60104 RVA: 0x005BDE2E File Offset: 0x005BC02E
		internal SPStorageMetricsItemCollection Children
		{
			get
			{
				return this.m_children;
			}
		}

		// Token: 0x0600EAC9 RID: 60105 RVA: 0x005BDE38 File Offset: 0x005BC038
		internal SPStorageMetricsResult(string rootUrl, DataTable items, Dictionary<string, string> displayNames)
		{
			this.m_rootUrl = rootUrl;
			this.m_items = items;
			this.m_displayNames = displayNames;
			if (items.Rows.Count > 0)
			{
				this.m_parent = new SPStorageMetricsItem(0, this);
				this.m_children = new SPStorageMetricsItemCollection(items.Rows.Count - 1);
				for (int i = 1; i < items.Rows.Count; i++)
				{
					this.m_children.Add(new SPStorageMetricsItem(i, this));
				}
			}
		}

		// Token: 0x0400938C RID: 37772
		protected string m_rootUrl;

		// Token: 0x0400938D RID: 37773
		protected DataTable m_items;

		// Token: 0x0400938E RID: 37774
		protected Dictionary<string, string> m_displayNames;

		// Token: 0x0400938F RID: 37775
		protected SPStorageMetricsItem m_parent;

		// Token: 0x04009390 RID: 37776
		protected SPStorageMetricsItemCollection m_children;
	}
}
