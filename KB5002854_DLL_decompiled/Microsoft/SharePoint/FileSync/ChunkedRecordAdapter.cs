using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class ChunkedRecordAdapter
{
	private SPList m_list;

	private ChunkedQueryOptions m_query;

	public uint MaxItemCount { get; set; }

	public int MaxOverflowPages { get; set; }

	public ChunkedRecordAdapter(SPList list, ChunkedQueryOptions query)
	{
		m_list = list;
		m_query = query;
		MaxItemCount = list.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
		MaxOverflowPages = 2;
	}

	public IEnumerable<SPListItem> GetItems(IChunkableQuery items)
	{
		return GetChunks(items).SelectMany((SPListItemCollection itemCollection) => itemCollection.Cast<SPListItem>()).ToList();
	}

	public SPListItemCollection GetAllItems(IChunkableQuery chunkableQuery, int maxQueries = 1)
	{
		SPListItemCollection sPListItemCollection = null;
		SPListItemCollectionPosition sPListItemCollectionPosition = null;
		int num = 0;
		SPQuery sPQuery = m_query.GetSPQuery(chunkableQuery.Query, chunkableQuery.QueryOpt, chunkableQuery.Folder);
		sPQuery.RowLimit = Math.Min(sPQuery.RowLimit, MaxItemCount);
		do
		{
			sPQuery.ListItemCollectionPosition = sPListItemCollectionPosition ?? sPQuery.ListItemCollectionPosition;
			sPListItemCollection = m_list.GetItems(sPQuery);
		}
		while (++num < maxQueries && sPListItemCollection.Count == 0 && (sPListItemCollectionPosition = sPListItemCollection.ListItemCollectionPosition) != null);
		m_query.OnAfterQueryExecuted(sPListItemCollection);
		return sPListItemCollection;
	}

	private IEnumerable<SPListItemCollection> GetChunks(IChunkableQuery items)
	{
		using (new SPMonitoredScope("Execute Chunked Query"))
		{
			ULS.SendTraceTag(4293780u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "ChunkedQuery: MaxItemCount= {0}, MaxOverflowPages={1}", MaxItemCount, MaxOverflowPages);
			if (!m_query.CanUseInternalPaging)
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
						if (nOverflowPagesConsumed++ >= MaxOverflowPages)
						{
							throw new SyncUnableToProcessQueryResultsException(3006, "ChunkedQuery: MaxOverflowPages Limit exceeded");
						}
						ULS.SendTraceTag(4293783u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "ChunkedQuery: Executing list query (Chunk #{0}, page #{1})", chunkIndex, nOverflowPagesConsumed);
						SPQuery query = m_query.GetSPQuery(camlQuery, items.QueryOpt, items.Folder);
						query.RowLimit = MaxItemCount;
						if (query.ListItemCollectionPosition != null)
						{
							ULS.SendTraceTag(4507457u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "ChunkedQuery: Cannot apply page position '{0}' because caller already included position information in the query options '{1}'.  Call GetAllItems instead.", listItemCollectionPosition, query.ListItemCollectionPosition);
							throw new SyncInvalidOperationException("Paging already set, cannot apply internal paging");
						}
						query.ListItemCollectionPosition = listItemCollectionPosition;
						itemCollection = m_list.GetItems(query);
						int nItemsReturned = itemCollection.Count;
						ULS.SendTraceTag(4293784u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "ChunkedQuery: List query returned {0} items (Chunk #{1}, page #{2})", nItemsReturned, chunkIndex, nOverflowPagesConsumed);
						yield return itemCollection;
						listItemCollectionPosition = itemCollection.ListItemCollectionPosition;
					}
				}
				while (itemCollection.ListItemCollectionPosition != null);
			}
		}
	}
}
