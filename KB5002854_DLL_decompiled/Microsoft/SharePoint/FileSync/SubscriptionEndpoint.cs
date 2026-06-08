using System.Collections.Specialized;
using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class SubscriptionEndpoint : Endpoint
{
	public override EndpointType EndpointType => EndpointType.Subscription;

	protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
	{
		ISyncRequestProcessor syncRequestProcessor = null;
		switch (requestContext.HttpMethod)
		{
		case HTTPVerbType.GET:
			return new RequestProcessor(HttpStatusCode.NotImplemented);
		case HTTPVerbType.POST:
			return new SubscriptionCreateUpdateRequestProcessor();
		default:
		{
			LogNotSupportedHttpMethod();
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection.Add("Allow", "POST");
			NameValueCollection responseHeaders = nameValueCollection;
			return GetNotAllowedRequestProcessor(responseHeaders);
		}
		}
	}
}
