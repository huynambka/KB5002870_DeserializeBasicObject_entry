using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(RequiredRight = ResourceRight.None, ServerTypeId = "0557A09E-A420-4367-AB04-F4E2F6BA52A6", ClientLibraryTargets = ClientLibraryTargets.RESTful, RESTfulQueryResultMethodName = "GetSearchResult", CollectionChildItemType = typeof(FileSystemItem), Internal = true)]
internal sealed class SearchResultEntitySet : IEnumerable<FileSystemItem>, IEnumerable
{
	private List<FileSystemItem> m_searchResults;

	private string m_skipToken;

	internal SearchResultEntitySet(List<FileSystemItem> searchResults, string skipToken)
	{
		m_searchResults = searchResults;
		m_skipToken = skipToken;
	}

	public IEnumerator<FileSystemItem> GetEnumerator()
	{
		if (m_searchResults != null)
		{
			return m_searchResults.GetEnumerator();
		}
		return Enumerable.Empty<FileSystemItem>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal RESTfulQueryResult<FileSystemItem> GetSearchResult(RESTfulQuery query)
	{
		if (query.Expand != null && !query.Expand.IsEmpty)
		{
			RestSelectExpandQuery value = null;
			RestSelectExpandQuery value2 = null;
			if (query.Expand.Properties.Count == 1 && query.Expand.Properties.TryGetValue("thumbnails", out value))
			{
				HttpContext.Current.Request.ServerVariables["BlockThumbnailDimensionResolution"] = "true";
			}
			else if (query.Expand.Properties.Count != 1 || !query.Expand.Properties.TryGetValue("analytics", out value2))
			{
				throw new NotSupportedException();
			}
		}
		FileServiceHelper.EnqueueForDisposalOnRequestEnd(m_searchResults, "GetSearchResult");
		RESTfulQueryResult<FileSystemItem> rESTfulQueryResult = new RESTfulQueryResult<FileSystemItem>(m_searchResults);
		rESTfulQueryResult.NextPageSkipToken = m_skipToken;
		return rESTfulQueryResult;
	}
}
