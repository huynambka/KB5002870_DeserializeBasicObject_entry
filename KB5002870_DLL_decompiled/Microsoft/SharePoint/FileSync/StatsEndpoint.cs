using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync;

internal class StatsEndpoint : Endpoint
{
	public override EndpointType EndpointType => EndpointType.Stats;

	protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
	{
		ISyncRequestProcessor syncRequestProcessor = null;
		HTTPVerbType httpMethod = requestContext.HttpMethod;
		if (httpMethod == HTTPVerbType.POST)
		{
			return new StatsRequestProcessor();
		}
		LogNotSupportedHttpMethod();
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("Allow", "POST");
		NameValueCollection responseHeaders = nameValueCollection;
		return GetNotAllowedRequestProcessor(responseHeaders);
	}
}
