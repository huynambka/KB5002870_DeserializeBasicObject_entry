using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033FA RID: 13306
	internal class CRUDRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x1700A04F RID: 41039
		// (get) Token: 0x0601F155 RID: 127317 RVA: 0x00AB2E08 File Offset: 0x00AB1008
		public override RequestType RequestType
		{
			get
			{
				return RequestType.ChangeBatch;
			}
		}

		// Token: 0x0601F156 RID: 127318 RVA: 0x00AB2E0C File Offset: 0x00AB100C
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

		// Token: 0x0601F157 RID: 127319 RVA: 0x00AB2E7F File Offset: 0x00AB107F
		protected override ISyncRequestValidator GetRequestValidator()
		{
			return new CRUDRequestValidator();
		}
	}
}
