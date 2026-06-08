using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003433 RID: 13363
	internal class ChunkedRecordAdapter
	{
		// Token: 0x1700A0A2 RID: 41122
		// (get) Token: 0x0601F2C8 RID: 127688 RVA: 0x00AB8904 File Offset: 0x00AB6B04
		// (set) Token: 0x0601F2C9 RID: 127689 RVA: 0x00AB890C File Offset: 0x00AB6B0C
		public uint MaxItemCount { get; set; }

		// Token: 0x1700A0A3 RID: 41123
		// (get) Token: 0x0601F2CA RID: 127690 RVA: 0x00AB8915 File Offset: 0x00AB6B15
		// (set) Token: 0x0601F2CB RID: 127691 RVA: 0x00AB891D File Offset: 0x00AB6B1D
		public int MaxOverflowPages { get; set; }

		// Token: 0x0601F2CC RID: 127692 RVA: 0x00AB8926 File Offset: 0x00AB6B26
		public ChunkedRecordAdapter(SPList list, ChunkedQueryOptions query)
		{
			this.m_list = list;
			this.m_query = query;
			this.MaxItemCount = list.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
			this.MaxOverflowPages = 2;
		}

		// Token: 0x0601F2CD RID: 127693 RVA: 0x00AB8966 File Offset: 0x00AB6B66
		public IEnumerable<SPListItem> GetItems(IChunkableQuery items)
		{
			return this.GetChunks(items).SelectMany<SPListItemCollection, SPListItem>((SPListItemCollection itemCollection) => itemCollection.Cast<SPListItem>()).ToList<SPListItem>();
		}

		// Token: 0x0601F2CE RID: 127694 RVA: 0x00AB8998 File Offset: 0x00AB6B98
		public SPListItemCollection GetAllItems(IChunkableQuery chunkableQuery, int maxQueries = 1)
		{
			SPListItemCollectionPosition splistItemCollectionPosition = null;
			int num = 0;
			SPQuery spquery = this.m_query.GetSPQuery(chunkableQuery.Query, chunkableQuery.QueryOpt, chunkableQuery.Folder);
			spquery.RowLimit = Math.Min(spquery.RowLimit, this.MaxItemCount);
			SPListItemCollection items;
			do
			{
				spquery.ListItemCollectionPosition = splistItemCollectionPosition ?? spquery.ListItemCollectionPosition;
				items = this.m_list.GetItems(spquery);
			}
			while (++num < maxQueries && items.Count == 0 && (splistItemCollectionPosition = items.ListItemCollectionPosition) != null);
			this.m_query.OnAfterQueryExecuted(items);
			return items;
		}

		// Token: 0x0601F2CF RID: 127695 RVA: 0x00AB8EEC File Offset: 0x00AB70EC
		private IEnumerable<SPListItemCollection> GetChunks(IChunkableQuery items)
		{
			using (new SPMonitoredScope("Execute Chunked Query"))
			{
				ULS.SendTraceTag(4293780U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "ChunkedQuery: MaxItemCount= {0}, MaxOverflowPages={1}", new object[] { this.MaxItemCount, this.MaxOverflowPages });
				if (!this.m_query.CanUseInternalPaging)
				{
					throw new SyncServerException("ChunkedRecordAdapter.GetChunks: ChunkedQuery cannot interoperate with paging");
				}
				SPListItemCollectionPosition listItemCollectionPosition = null;
				int chunkIndex = 0;
				foreach (string camlQuery in items.ChunkedQuery)
				{
					chunkIndex++;
					int nOverflowPagesConsumed = 0;
					SPListItemCollection itemCollection;
					do
					{
						using (new SPMonitoredScope("Execute Query Chunk #" + chunkIndex))
						{
							int num;
							nOverflowPagesConsumed = (num = nOverflowPagesConsumed) + 1;
							if (num >= this.MaxOverflowPages)
							{
								throw new SyncUnableToProcessQueryResultsException(3006, "ChunkedQuery: MaxOverflowPages Limit exceeded");
							}
							ULS.SendTraceTag(4293783U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "ChunkedQuery: Executing list query (Chunk #{0}, page #{1})", new object[] { chunkIndex, nOverflowPagesConsumed });
							SPQuery query = this.m_query.GetSPQuery(camlQuery, items.QueryOpt, items.Folder);
							query.RowLimit = this.MaxItemCount;
							if (query.ListItemCollectionPosition != null)
							{
								ULS.SendTraceTag(4507457U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "ChunkedQuery: Cannot apply page position '{0}' because caller already included position information in the query options '{1}'.  Call GetAllItems instead.", new object[] { listItemCollectionPosition, query.ListItemCollectionPosition });
								throw new SyncInvalidOperationException("Paging already set, cannot apply internal paging");
							}
							query.ListItemCollectionPosition = listItemCollectionPosition;
							itemCollection = this.m_list.GetItems(query);
							int nItemsReturned = itemCollection.Count;
							ULS.SendTraceTag(4293784U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "ChunkedQuery: List query returned {0} items (Chunk #{1}, page #{2})", new object[] { nItemsReturned, chunkIndex, nOverflowPagesConsumed });
							yield return itemCollection;
							listItemCollectionPosition = itemCollection.ListItemCollectionPosition;
						}
					}
					while (itemCollection.ListItemCollectionPosition != null);
				}
			}
			yield break;
		}

		// Token: 0x04019A7B RID: 105083
		private SPList m_list;

		// Token: 0x04019A7C RID: 105084
		private ChunkedQueryOptions m_query;
	}
}
