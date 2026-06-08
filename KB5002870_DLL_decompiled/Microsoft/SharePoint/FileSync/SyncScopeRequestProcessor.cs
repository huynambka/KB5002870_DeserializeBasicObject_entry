using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class SyncScopeRequestProcessor : SyncRequestProcessorBase
{
	public override RequestType RequestType => RequestType.SyncScope;

	protected override ISyncRequestValidator GetRequestValidator()
	{
		return new SyncScopeRequestValidator();
	}

	protected override SyncResponseContext ProcessSyncRequest()
	{
		SyncResponseBuilder syncResponseBuilder = new SyncResponseBuilder(HttpStatusCode.OK);
		return syncResponseBuilder.BuildResponse(null);
	}
}
