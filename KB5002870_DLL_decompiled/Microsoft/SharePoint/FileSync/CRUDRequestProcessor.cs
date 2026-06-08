namespace Microsoft.SharePoint.FileSync;

internal class CRUDRequestProcessor : SyncRequestProcessorBase
{
	public override RequestType RequestType => RequestType.ChangeBatch;

	protected override SyncResponseContext ProcessSyncRequest()
	{
		Killswitch.WriteAccess.Test();
		ISyncResponseBuilder<SyncRecordCollection> syncResponseBuilder = new CRUDResponseBuilder();
		SyncApiTelemetry apiTelemetry = base.RequestContext.ApiTelemetry;
		apiTelemetry.AddCrudRequest(base.RequestValidator.SyncChanges);
		SyncRecordCollection syncRecordCollection = base.DataRetriever.ExecuteChangeBatch(base.RequestValidator.SyncChanges, base.RequestContext);
		if (syncRecordCollection == null)
		{
			throw new ClientSyncInternalServerErrorException("CRUD response data is null");
		}
		apiTelemetry.AddCrudResponse(syncRecordCollection);
		return syncResponseBuilder.BuildResponse(syncRecordCollection);
	}

	protected override ISyncRequestValidator GetRequestValidator()
	{
		return new CRUDRequestValidator();
	}
}
