using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class SPFileSyncRequestProcessor : SyncRequestProcessorBase
{
	public override RequestType RequestType => RequestType.SPFileSync;

	protected override SyncContext GetSyncDataRetriever()
	{
		return null;
	}

	protected override SyncResponseContext ProcessSyncRequest()
	{
		SyncResponseBuilder syncResponseBuilder = new SyncResponseBuilder(HttpStatusCode.OK);
		return syncResponseBuilder.BuildResponse(null);
	}
}
