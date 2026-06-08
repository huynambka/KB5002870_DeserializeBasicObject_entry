using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync;

internal class PolicyEndpoint : Endpoint
{
	public override EndpointType EndpointType => EndpointType.Policy;

	protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
	{
		ISyncRequestProcessor syncRequestProcessor = null;
		HTTPVerbType httpMethod = requestContext.HttpMethod;
		if (httpMethod == HTTPVerbType.GET)
		{
			return new PolicyRequestProcessor();
		}
		LogNotSupportedHttpMethod();
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("*/*", "GET");
		NameValueCollection responseHeaders = nameValueCollection;
		return GetNotAllowedRequestProcessor(responseHeaders);
	}
}
