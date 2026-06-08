using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync;

internal class TelemetryEndpoint : Endpoint
{
	public override EndpointType EndpointType => EndpointType.Telemetry;

	protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
	{
		ISyncRequestProcessor syncRequestProcessor = null;
		HTTPVerbType httpMethod = requestContext.HttpMethod;
		if (httpMethod == HTTPVerbType.POST)
		{
			return new TelemetryRequestProcessor();
		}
		LogNotSupportedHttpMethod();
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("Allow", "POST");
		NameValueCollection responseHeaders = nameValueCollection;
		return GetNotAllowedRequestProcessor(responseHeaders);
	}
}
