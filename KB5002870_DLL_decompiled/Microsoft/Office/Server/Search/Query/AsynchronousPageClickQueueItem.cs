using System;

namespace Microsoft.Office.Server.Search.Query;

internal class AsynchronousPageClickQueueItem
{
	private ISearchQueryServiceApplication _SearchProxy;

	private QueryLogPageClick _ClickInfo;

	private QueryLogImmediacyInfo _Immediacy;

	public QueryLogPageClick ClickInfo => _ClickInfo;

	public QueryLogImmediacyInfo Immediacy => _Immediacy;

	public ISearchQueryServiceApplication SearchProxy => _SearchProxy;

	public AsynchronousPageClickQueueItem(ISearchQueryServiceApplication searchProxy, QueryLogPageClick clickInfo, QueryLogImmediacyInfo immediacy)
	{
		if (searchProxy == null)
		{
			throw new ArgumentNullException("searchProxy");
		}
		if (clickInfo == null)
		{
			throw new ArgumentNullException("clickInfo");
		}
		_SearchProxy = searchProxy;
		_ClickInfo = clickInfo;
		_Immediacy = immediacy;
	}
}
