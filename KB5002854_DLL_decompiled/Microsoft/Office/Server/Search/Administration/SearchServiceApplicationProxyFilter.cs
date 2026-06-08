using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal class SearchServiceApplicationProxyFilter
{
	public static ISearchServiceApplication GetProxy(SPServiceContext serviceContext, string serviceFilter)
	{
		if (serviceContext == (SPServiceContext)null)
		{
			throw new ArgumentNullException("SPServiceContext");
		}
		if (string.IsNullOrEmpty(serviceFilter) || string.Compare(serviceFilter, "(default)", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return (ISearchServiceApplication)serviceContext.GetDefaultProxy(typeof(SearchServiceApplicationProxy));
		}
		IEnumerable<SPServiceApplicationProxy> proxies = serviceContext.GetProxies(typeof(SearchServiceApplicationProxy));
		if (string.Compare(serviceFilter, "(!(default))", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return (ISearchServiceApplication)(proxies.ElementAtOrDefault(1) ?? serviceContext.GetDefaultProxy(typeof(SearchServiceApplicationProxy)));
		}
		return (ISearchServiceApplication)serviceContext.GetDefaultProxy(typeof(SearchServiceApplicationProxy));
	}
}
