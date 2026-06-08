using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync;

internal class SubscriptionIdEndpoint : Endpoint
{
	public override EndpointType EndpointType => EndpointType.SubscriptionId;

	protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
	{
		ISyncRequestProcessor syncRequestProcessor = null;
		switch (requestContext.HttpMethod)
		{
		case HTTPVerbType.GET:
			return new SubscriptionGetRequestProcessor();
		case HTTPVerbType.PUT:
			return new SubscriptionCreateUpdateRequestProcessor();
		case HTTPVerbType.DELETE:
			return new SubscriptionDeleteRequestProcessor();
		default:
		{
			LogNotSupportedHttpMethod();
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection.Add("Allow", "DELETE");
			NameValueCollection responseHeaders = nameValueCollection;
			return GetNotAllowedRequestProcessor(responseHeaders);
		}
		}
	}
}
