using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001503 RID: 5379
	internal class SPListItemEntityCollectionQuery
	{
		// Token: 0x0600DB85 RID: 56197 RVA: 0x005652F8 File Offset: 0x005634F8
		public SPListItemEntityCollectionQuery(SPList list, RESTfulQuery restQuery, int? itemId)
		{
			this.m_camlQueryBuilder = new SPListItemEntityCollectionCamlQueryBuilder(list, restQuery, itemId, false);
			SPQuery camlQuery = this.m_camlQueryBuilder.CamlQuery;
			this.m_items = list.GetItems(camlQuery);
			this.m_items.EntitySetQuery = this;
		}

		// Token: 0x170043B1 RID: 17329
		// (get) Token: 0x0600DB86 RID: 56198 RVA: 0x0056533F File Offset: 0x0056353F
		internal SPListItemEntityCollectionCamlQueryBuilder CamlQueryBuilder
		{
			get
			{
				return this.m_camlQueryBuilder;
			}
		}

		// Token: 0x170043B2 RID: 17330
		// (get) Token: 0x0600DB87 RID: 56199 RVA: 0x00565347 File Offset: 0x00563547
		internal SPListItemCollection Items
		{
			get
			{
				return this.m_items;
			}
		}

		// Token: 0x04008AA7 RID: 35495
		private SPListItemCollection m_items;

		// Token: 0x04008AA8 RID: 35496
		private SPListItemEntityCollectionCamlQueryBuilder m_camlQueryBuilder;
	}
}
