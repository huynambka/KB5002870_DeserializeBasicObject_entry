using System;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal class AsynchronousPageImpressionQueueItem
{
	private SearchServiceApplication _SearchApp;

	private QueryLogPageImpression _PageImpression;

	private PageImpressionInfo _PageImpressionInfo;

	public QueryLogPageImpression PageImpression => _PageImpression;

	public PageImpressionInfo PageImpressionInfo => _PageImpressionInfo;

	public SearchServiceApplication SearchApp => _SearchApp;

	public AsynchronousPageImpressionQueueItem(SearchServiceApplication searchApp, QueryLogPageImpression pageImpression, PageImpressionInfo info)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApp");
		}
		if (pageImpression == null)
		{
			throw new ArgumentNullException("pageImpression");
		}
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		_SearchApp = searchApp;
		_PageImpression = pageImpression;
		_PageImpressionInfo = info;
	}
}
