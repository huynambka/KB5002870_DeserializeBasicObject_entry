using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", RequiredRight = ResourceRight.None, ServerTypeId = "A6649954-B434-4DD0-B619-0E5CEE29E761", ClientLibraryTargets = ClientLibraryTargets.RESTful, RESTfulQueryResultMethodName = "GetResults", CollectionChildItemType = typeof(FileSystemItem), Internal = true)]
internal sealed class AnalyticsItemEntitySet : IEnumerable<FileSystemItem>, IEnumerable
{
	private List<FileSystemItem> m_items;

	private string m_skipToken;

	public AnalyticsItemEntitySet()
	{
	}

	public AnalyticsItemEntitySet(List<FileSystemItem> items, string skipToken)
	{
		m_items = items;
		m_skipToken = skipToken;
	}

	public IEnumerator<FileSystemItem> GetEnumerator()
	{
		if (m_items != null)
		{
			return m_items.GetEnumerator();
		}
		return Enumerable.Empty<FileSystemItem>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal RESTfulQueryResult<FileSystemItem> GetResults(RESTfulQuery query)
	{
		FileServiceHelper.EnqueueForDisposalOnRequestEnd(m_items, "GetResults");
		RESTfulQueryResult<FileSystemItem> rESTfulQueryResult = new RESTfulQueryResult<FileSystemItem>(m_items);
		if (!string.IsNullOrEmpty(m_skipToken))
		{
			rESTfulQueryResult.NextPageSkipToken = m_skipToken;
		}
		return rESTfulQueryResult;
	}
}
