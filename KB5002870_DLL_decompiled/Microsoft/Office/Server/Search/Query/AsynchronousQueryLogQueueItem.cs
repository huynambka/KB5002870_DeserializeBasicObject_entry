using System;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal class AsynchronousQueryLogQueueItem
{
	private SearchServiceApplicationProxy _SearchProxy;

	private QueryInfo _QueryInfo;

	public QueryInfo QueryInfo => _QueryInfo;

	public SearchServiceApplicationProxy SearchProxy => _SearchProxy;

	public AsynchronousQueryLogQueueItem(SearchServiceApplicationProxy searchProxy, QueryInfo info)
	{
		if ((SPPersistedObject)(object)searchProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchProxy");
		}
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		_SearchProxy = searchProxy;
		_QueryInfo = info;
	}
}
