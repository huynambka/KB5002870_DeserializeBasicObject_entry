namespace Microsoft.SharePoint.FileSync;

internal class SyncScopeEndpoint : Endpoint
{
	public override EndpointType EndpointType => EndpointType.Sync;

	protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
	{
		return new SyncScopeRequestProcessor();
	}
}
