using System.Collections.Specialized;
using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class ItemsResourceEndpoint : Endpoint
{
	public override EndpointType EndpointType => EndpointType.ItemResource;

	protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
	{
		ISyncRequestProcessor syncRequestProcessor = null;
		switch (requestContext.HttpMethod)
		{
		case HTTPVerbType.GET:
			return new RequestProcessor(HttpStatusCode.NotImplemented);
		case HTTPVerbType.BITS_POST:
			return new BitsUploadRequestProcessor(isNewFile: true);
		default:
		{
			LogNotSupportedHttpMethod();
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection.Add("Allow", "POST");
			nameValueCollection.Add("Allow", "BITS_POST");
			NameValueCollection responseHeaders = nameValueCollection;
			return GetNotAllowedRequestProcessor(responseHeaders);
		}
		}
	}
}
