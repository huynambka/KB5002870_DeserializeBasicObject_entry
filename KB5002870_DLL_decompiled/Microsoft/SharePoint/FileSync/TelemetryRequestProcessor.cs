namespace Microsoft.SharePoint.FileSync;

internal class TelemetryRequestProcessor : SyncRequestProcessorBase
{
	public override RequestType RequestType => RequestType.Telemetry;

	protected override SyncResponseContext ProcessSyncRequest()
	{
		ISyncResponseBuilder<string> syncResponseBuilder = new TelemetryResponseBuilder();
		return syncResponseBuilder.BuildResponse(null);
	}

	protected override ISyncRequestValidator GetRequestValidator()
	{
		return new TelemetryRequestValidator();
	}
}
