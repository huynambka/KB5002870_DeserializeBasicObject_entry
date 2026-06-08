namespace Microsoft.SharePoint.FileSync;

internal class ResourceRequestProcessor : SyncRequestProcessorBase
{
	public override RequestType RequestType => RequestType.ItemResource;

	protected override SyncResponseContext ProcessSyncRequest()
	{
		throw new ClientSyncNotImplementedException();
	}

	protected override ISyncRequestValidator GetRequestValidator()
	{
		throw new ClientSyncNotImplementedException();
	}
}
