namespace Microsoft.SharePoint.FileSync;

internal class StatsRequestProcessor : SyncRequestProcessorBase
{
	public override RequestType RequestType => RequestType.Stats;

	protected override SyncResponseContext ProcessSyncRequest()
	{
		ISyncResponseBuilder<string> syncResponseBuilder = new StatsResponseBuilder();
		return syncResponseBuilder.BuildResponse(null);
	}

	protected override ISyncRequestValidator GetRequestValidator()
	{
		return new StatsRequestValidator();
	}
}
