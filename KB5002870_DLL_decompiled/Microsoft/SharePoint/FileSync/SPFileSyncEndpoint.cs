namespace Microsoft.SharePoint.FileSync;

internal class SPFileSyncEndpoint : Endpoint
{
	private const string VerifyUriTemplatesValue = "UriTemplates";

	public override EndpointType EndpointType => EndpointType.SPFileSync;

	protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
	{
		return new SPFileSyncRequestProcessor();
	}
}
