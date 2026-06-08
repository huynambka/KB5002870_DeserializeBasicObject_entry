using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync;

internal class ItemsEndpoint : Endpoint
{
	public override EndpointType EndpointType => EndpointType.Items;

	protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
	{
		ISyncRequestProcessor syncRequestProcessor = null;
		switch (requestContext.HttpMethod)
		{
		case HTTPVerbType.GET:
			return GetRequestProcessor(requestContext);
		case HTTPVerbType.BITS_POST:
			return new BitsUploadRequestProcessor();
		default:
		{
			LogNotSupportedHttpMethod();
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection.Add("Allow", "GET");
			nameValueCollection.Add("Allow", "BITS_POST");
			NameValueCollection responseHeaders = nameValueCollection;
			return GetNotAllowedRequestProcessor(responseHeaders);
		}
		}
	}

	private ISyncRequestProcessor GetRequestProcessor(SyncRequestContext requestContext)
	{
		if (SyncUtils.ContainsHeaderValue(requestContext.Headers, HeaderType.Accept, "Application/Web3s+xml"))
		{
			bool isFoldersOnly = Endpoint.IsFoldersOnly(requestContext.QueryStrings);
			return new ItemsRequestProcessor(isFoldersOnly);
		}
		return new ResourceRequestProcessor();
	}
}
