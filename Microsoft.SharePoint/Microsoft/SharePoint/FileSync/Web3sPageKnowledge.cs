using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003476 RID: 13430
	internal class Web3sPageKnowledge : PagingKnowledgeBase
	{
		// Token: 0x1700A1AA RID: 41386
		// (get) Token: 0x0601F57D RID: 128381 RVA: 0x00AC3E4F File Offset: 0x00AC204F
		// (set) Token: 0x0601F57E RID: 128382 RVA: 0x00AC3E57 File Offset: 0x00AC2057
		private bool MoreData { get; set; }

		// Token: 0x0601F57F RID: 128383 RVA: 0x00AC3E60 File Offset: 0x00AC2060
		public Web3sPageKnowledge()
			: this(0, 200)
		{
			base.IsFirstPage = true;
		}

		// Token: 0x0601F580 RID: 128384 RVA: 0x00AC3E75 File Offset: 0x00AC2075
		public Web3sPageKnowledge(int take)
			: this(0, take)
		{
		}

		// Token: 0x0601F581 RID: 128385 RVA: 0x00AC3E80 File Offset: 0x00AC2080
		public Web3sPageKnowledge(int skip, int take)
		{
			if (skip < 0 || take <= 0)
			{
				ULS.SendTraceTag(4485343U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Invalid PageToken: [skip:{0}] [take:{1}]", new object[] { skip, take });
				throw new SyncBadRequestException("Invalid PageToken");
			}
			if (skip > 0)
			{
				base.IsFirstPage = false;
				base.PageKnowledge = string.Format(CultureInfo.InvariantCulture, "Paged=TRUE&p_SortBehavior=0&p_ID={0}", new object[] { skip });
			}
			base.ChangeToken = null;
			base.MaxItemCount = take;
			ULS.SendTraceTag(4215841U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Web3sPageKnowledge Input: PageToken - skip:[{0}] take:[{1}] MaxItemCount:[{2}]", new object[] { skip, take, base.MaxItemCount });
		}

		// Token: 0x1700A1AB RID: 41387
		// (get) Token: 0x0601F582 RID: 128386 RVA: 0x00AC3F53 File Offset: 0x00AC2153
		public override PagingKnowledgeType PageKnowledgeType
		{
			get
			{
				return PagingKnowledgeType.Web3sPaging;
			}
		}

		// Token: 0x0601F583 RID: 128387 RVA: 0x00AC3F56 File Offset: 0x00AC2156
		protected override int ClampMaxItemCount(int value)
		{
			return base.ClampMaxItemCount(value, 0, 1000, 200);
		}

		// Token: 0x1700A1AC RID: 41388
		// (get) Token: 0x0601F584 RID: 128388 RVA: 0x00AC3F6A File Offset: 0x00AC216A
		public override bool HasMoreData
		{
			get
			{
				return this.MoreData;
			}
		}

		// Token: 0x0601F585 RID: 128389 RVA: 0x00AC3F74 File Offset: 0x00AC2174
		public override void AddPageKnowledgeToQuery(SPQuery query)
		{
			SPListItemCollectionPosition splistItemCollectionPosition = null;
			if (!string.IsNullOrEmpty(base.PageKnowledge))
			{
				splistItemCollectionPosition = new SPListItemCollectionPosition(base.PageKnowledge);
			}
			query.ListItemCollectionPosition = splistItemCollectionPosition;
			query.RowLimit = Convert.ToUInt32(base.MaxItemCount);
		}

		// Token: 0x0601F586 RID: 128390 RVA: 0x00AC3FB4 File Offset: 0x00AC21B4
		public override void ExtractPageKnowledgeFromResults(SPListItemCollection listItemCollection)
		{
			if (listItemCollection.ListItemCollectionPosition != null)
			{
				this.MoreData = true;
			}
			base.ChangeToken = null;
			base.PageKnowledge = null;
			base.NumItemsReturned = listItemCollection.Count;
		}
	}
}
