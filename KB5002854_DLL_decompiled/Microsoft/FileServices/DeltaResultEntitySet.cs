using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(RequiredRight = ResourceRight.None, ServerTypeId = "F571977C-2E1B-454A-A018-844AF905D55C", ClientLibraryTargets = ClientLibraryTargets.RESTful, RESTfulQueryResultMethodName = "GetDeltaResult", CollectionChildItemType = typeof(FileSystemItem), Internal = true)]
internal sealed class DeltaResultEntitySet : IEnumerable<FileSystemItem>, IEnumerable
{
	private List<FileSystemItem> m_deltaResults;

	[ClientCallableInstanceAnnotation("delta", "token", "Returned with a delta feed to provide the sync token for subsequent delta requests.", "delta")]
	public string Token { get; set; }

	internal bool IsDeltaLink { get; set; }

	internal Uri Link { get; set; }

	internal DeltaResultEntitySet()
	{
	}

	internal DeltaResultEntitySet(List<FileSystemItem> deltaResults, string token, bool isDeltaLink, string link)
	{
		m_deltaResults = deltaResults;
		Token = token;
		IsDeltaLink = isDeltaLink;
		Link = new Uri(link);
	}

	public IEnumerator<FileSystemItem> GetEnumerator()
	{
		return Enumerable.Empty<FileSystemItem>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal RESTfulQueryResult<FileSystemItem> GetDeltaResult(RESTfulQuery query)
	{
		FileServiceHelper.EnqueueForDisposalOnRequestEnd(m_deltaResults, "GetDeltaResult");
		RESTfulQueryResult<FileSystemItem> rESTfulQueryResult = new RESTfulQueryResult<FileSystemItem>(m_deltaResults);
		if (IsDeltaLink)
		{
			rESTfulQueryResult.DeltaLink = Link;
		}
		else
		{
			rESTfulQueryResult.NextLink = Link;
		}
		return rESTfulQueryResult;
	}
}
