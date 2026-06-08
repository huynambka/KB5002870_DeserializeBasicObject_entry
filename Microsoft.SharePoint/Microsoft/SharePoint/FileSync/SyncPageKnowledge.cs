using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003477 RID: 13431
	internal sealed class SyncPageKnowledge : PagingKnowledgeBase
	{
		// Token: 0x0601F587 RID: 128391 RVA: 0x00AC3FDF File Offset: 0x00AC21DF
		public SyncPageKnowledge()
			: this(null, null, 200)
		{
			base.IsFirstPage = true;
		}

		// Token: 0x0601F588 RID: 128392 RVA: 0x00AC3FF5 File Offset: 0x00AC21F5
		public SyncPageKnowledge(int maxItemCount)
			: this(null, null, maxItemCount)
		{
		}

		// Token: 0x0601F589 RID: 128393 RVA: 0x00AC4000 File Offset: 0x00AC2200
		public SyncPageKnowledge(SPChangeToken changeToken, int maxItemCount)
			: this(changeToken, null, maxItemCount)
		{
		}

		// Token: 0x1700A1AD RID: 41389
		// (get) Token: 0x0601F58A RID: 128394 RVA: 0x00AC400B File Offset: 0x00AC220B
		// (set) Token: 0x0601F58B RID: 128395 RVA: 0x00AC4013 File Offset: 0x00AC2213
		internal SPChangeToken ChangeTokenBeforeRead { get; private set; }

		// Token: 0x0601F58C RID: 128396 RVA: 0x00AC401C File Offset: 0x00AC221C
		public SyncPageKnowledge(SPChangeToken changeToken, string pageToken, int maxItemCount)
		{
			base.IsFirstPage = false;
			base.ChangeToken = changeToken;
			base.PageKnowledge = pageToken;
			base.MaxItemCount = maxItemCount;
			ULS.SendTraceTag(4215843U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncPageKnowledge Input: PageToken - PageKnowledgeType:[{0}] ChangeToken:[{1}] PageKnowledge:[{2}] MaxItemCount:[{3}]", new object[] { this.PageKnowledgeType, base.ChangeToken, base.PageKnowledge, base.MaxItemCount });
		}

		// Token: 0x1700A1AE RID: 41390
		// (get) Token: 0x0601F58D RID: 128397 RVA: 0x00AC4097 File Offset: 0x00AC2297
		public override PagingKnowledgeType PageKnowledgeType
		{
			get
			{
				return PagingKnowledgeType.SyncPaging;
			}
		}

		// Token: 0x0601F58E RID: 128398 RVA: 0x00AC409C File Offset: 0x00AC229C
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

		// Token: 0x0601F58F RID: 128399 RVA: 0x00AC40DC File Offset: 0x00AC22DC
		public override void ExtractPageKnowledgeFromResults(SPListItemCollection listItemCollection)
		{
			string text = null;
			if (listItemCollection.ListItemCollectionPosition != null)
			{
				text = listItemCollection.ListItemCollectionPosition.PagingInfo;
			}
			if (base.ChangeToken == null)
			{
				base.ChangeToken = this.ChangeTokenBeforeRead;
			}
			base.PageKnowledge = text;
			base.NumItemsReturned = listItemCollection.Count;
		}

		// Token: 0x0601F590 RID: 128400 RVA: 0x00AC412C File Offset: 0x00AC232C
		public override void InitializePageKnowledge(SPList list)
		{
			if (list == null)
			{
				throw new SyncArgumentNullException("list");
			}
			this.ChangeTokenBeforeRead = list.CurrentChangeToken;
		}
	}
}
