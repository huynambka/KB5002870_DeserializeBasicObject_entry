using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", RequiredRight = ResourceRight.None, ServerTypeId = "7A8BC09D-44BC-44B7-99CC-5BEBAC900D12", ClientLibraryTargets = ClientLibraryTargets.RESTful, RESTfulQueryResultMethodName = "GetResults", CollectionChildItemType = typeof(ListItem), Internal = true)]
internal sealed class SiteAnalyticsItemEntitySet : IEnumerable<ListItem>, IEnumerable
{
	private List<ListItem> m_items;

	private string m_skipToken;

	public SiteAnalyticsItemEntitySet(List<ListItem> items)
	{
		m_items = items;
	}

	public SiteAnalyticsItemEntitySet(List<ListItem> items, string skipToken)
	{
		m_items = items;
		m_skipToken = skipToken;
	}

	public IEnumerator<ListItem> GetEnumerator()
	{
		if (m_items != null)
		{
			return m_items.GetEnumerator();
		}
		return Enumerable.Empty<ListItem>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal RESTfulQueryResult<ListItem> GetResults(RESTfulQuery query)
	{
		RESTfulQueryResult<ListItem> rESTfulQueryResult = new RESTfulQueryResult<ListItem>(m_items);
		if (!string.IsNullOrEmpty(m_skipToken))
		{
			rESTfulQueryResult.NextPageSkipToken = m_skipToken;
		}
		return rESTfulQueryResult;
	}
}
