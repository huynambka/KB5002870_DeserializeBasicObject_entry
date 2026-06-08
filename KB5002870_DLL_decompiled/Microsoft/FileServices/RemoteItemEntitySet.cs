using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(RequiredRight = ResourceRight.None, ServerTypeId = "A981A297-1BB1-4E13-8800-43C78F1B2D71", ClientLibraryTargets = ClientLibraryTargets.RESTful, RESTfulQueryResultMethodName = "GetRemoteItemResult", CollectionChildItemType = typeof(FileSystemItem), Internal = true)]
internal sealed class RemoteItemEntitySet : IEnumerable<FileSystemItem>, IEnumerable
{
	private List<FileSystemItem> m_remoteItems;

	private readonly ITemplateGenerator m_entitySetTemplateGenerator;

	private readonly IRequestQueryInfo m_requestQueryInfo;

	internal List<FileSystemItem> RemoteItems
	{
		get
		{
			return m_remoteItems;
		}
		set
		{
			m_remoteItems = value;
		}
	}

	internal Uri Link { get; set; }

	[ClientCallableInstanceAnnotation("oneDrive", "templates", "Template key values pairs that are global to the all the entities in the current set.", "oneDrive")]
	public IDictionary<string, string> TemplateValues
	{
		get
		{
			if (EntitySetTemplateGenerator == null)
			{
				return null;
			}
			return EntitySetTemplateGenerator.GetTemplateValues(includePinnedTemplateValues: true);
		}
	}

	internal ITemplateGenerator EntitySetTemplateGenerator => m_entitySetTemplateGenerator;

	internal IRequestQueryInfo RequestQueryInfo => m_requestQueryInfo;

	internal RemoteItemEntitySet()
	{
		m_entitySetTemplateGenerator = TemplateGenerator.GetTemplateGenerator(RESTfulOperationContext.Current.RequestProcessor as IRestRequestProcessor);
		if (m_entitySetTemplateGenerator != null)
		{
			HttpContext.Current.Response.Headers.Add("Preference-Applied", "ms-response-templates");
		}
		if (RESTfulOperationContext.Current != null)
		{
			m_requestQueryInfo = Microsoft.FileServices.RequestQueryInfo.GetQueryRequests(RESTfulOperationContext.Current.Query);
		}
	}

	internal RemoteItemEntitySet(List<FileSystemItem> remoteItems, string link)
		: this()
	{
		m_remoteItems = remoteItems;
		if (link != null)
		{
			Link = new Uri(link);
		}
	}

	public IEnumerator<FileSystemItem> GetEnumerator()
	{
		if (m_remoteItems != null)
		{
			return m_remoteItems.GetEnumerator();
		}
		return Enumerable.Empty<FileSystemItem>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal RESTfulQueryResult<FileSystemItem> GetRemoteItemResult(RESTfulQuery query)
	{
		if (query.Expand != null && !query.Expand.IsEmpty)
		{
			RestSelectExpandQuery value = null;
			if (query.Expand.Properties.TryGetValue("thumbnails", out value))
			{
				HttpContext.Current.Request.ServerVariables["BlockThumbnailDimensionResolution"] = "true";
			}
		}
		FileServiceHelper.EnqueueForDisposalOnRequestEnd(m_remoteItems, "GetRemoteItemResult");
		RESTfulQueryResult<FileSystemItem> rESTfulQueryResult = new RESTfulQueryResult<FileSystemItem>(m_remoteItems);
		if (Link != null)
		{
			rESTfulQueryResult.NextLink = Link;
		}
		return rESTfulQueryResult;
	}
}
