using System.Collections.Generic;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync;

internal class RootFolderEndpoint : Endpoint
{
	public override EndpointType EndpointType => EndpointType.RootFolder;

	protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
	{
		ISyncRequestProcessor syncRequestProcessor = null;
		switch (requestContext.HttpMethod)
		{
		case HTTPVerbType.GET:
			return GetRequestProcessor(requestContext.QueryStrings);
		case HTTPVerbType.POST:
			return new CRUDRequestProcessor();
		default:
		{
			LogNotSupportedHttpMethod();
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection.Add("Allow", "GET");
			nameValueCollection.Add("Allow", "POST");
			NameValueCollection responseHeaders = nameValueCollection;
			return GetNotAllowedRequestProcessor(responseHeaders);
		}
		}
	}

	private ISyncRequestProcessor GetRequestProcessor(Dictionary<QueryStringType, string> queryStrings)
	{
		ISyncRequestProcessor syncRequestProcessor = null;
		bool flag = Endpoint.IsFoldersOnly(queryStrings);
		syncRequestProcessor = Endpoint.GetSyncEnumerationRequestProcessor(queryStrings, flag);
		if (syncRequestProcessor == null)
		{
			syncRequestProcessor = new RootFolderInfoRequestProcessor(flag);
		}
		return syncRequestProcessor;
	}
}
