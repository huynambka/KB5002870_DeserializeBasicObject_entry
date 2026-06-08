using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync;

internal class FileManifestEndpoint : Endpoint
{
	public override EndpointType EndpointType => EndpointType.FileManifest;

	protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
	{
		ISyncRequestProcessor syncRequestProcessor = null;
		HTTPVerbType httpMethod = requestContext.HttpMethod;
		if (httpMethod == HTTPVerbType.GET)
		{
			return new FileManifestRequestProcessor();
		}
		LogNotSupportedHttpMethod();
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("Allow", "GET");
		NameValueCollection responseHeaders = nameValueCollection;
		return GetNotAllowedRequestProcessor(responseHeaders);
	}
}
