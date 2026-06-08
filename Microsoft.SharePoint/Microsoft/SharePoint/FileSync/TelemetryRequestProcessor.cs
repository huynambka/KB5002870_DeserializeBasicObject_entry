using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033FF RID: 13311
	internal class TelemetryRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x1700A056 RID: 41046
		// (get) Token: 0x0601F16F RID: 127343 RVA: 0x00AB33D2 File Offset: 0x00AB15D2
		public override RequestType RequestType
		{
			get
			{
				return RequestType.Telemetry;
			}
		}

		// Token: 0x0601F170 RID: 127344 RVA: 0x00AB33D8 File Offset: 0x00AB15D8
		protected override SyncResponseContext ProcessSyncRequest()
		{
			ISyncResponseBuilder<string> syncResponseBuilder = new TelemetryResponseBuilder();
			return syncResponseBuilder.BuildResponse(null);
		}

		// Token: 0x0601F171 RID: 127345 RVA: 0x00AB33F2 File Offset: 0x00AB15F2
		protected override ISyncRequestValidator GetRequestValidator()
		{
			return new TelemetryRequestValidator();
		}
	}
}
