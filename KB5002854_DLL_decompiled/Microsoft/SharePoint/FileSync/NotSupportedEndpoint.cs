using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class NotSupportedEndpoint : Endpoint
{
	public override EndpointType EndpointType => EndpointType.NotSupported;

	protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
	{
		return new RequestProcessor(HttpStatusCode.NotFound);
	}
}
