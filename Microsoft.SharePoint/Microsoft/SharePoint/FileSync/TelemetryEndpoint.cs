using System;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033E5 RID: 13285
	internal class TelemetryEndpoint : Endpoint
	{
		// Token: 0x1700A00F RID: 40975
		// (get) Token: 0x0601F0B0 RID: 127152 RVA: 0x00AB048F File Offset: 0x00AAE68F
		public override EndpointType EndpointType
		{
			get
			{
				return EndpointType.Telemetry;
			}
		}

		// Token: 0x0601F0B1 RID: 127153 RVA: 0x00AB0494 File Offset: 0x00AAE694
		protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
		{
			HTTPVerbType httpMethod = requestContext.HttpMethod;
			ISyncRequestProcessor syncRequestProcessor;
			if (httpMethod == HTTPVerbType.POST)
			{
				syncRequestProcessor = new TelemetryRequestProcessor();
			}
			else
			{
				base.LogNotSupportedHttpMethod();
				NameValueCollection nameValueCollection = new NameValueCollection { { "Allow", "POST" } };
				syncRequestProcessor = base.GetNotAllowedRequestProcessor(nameValueCollection);
			}
			return syncRequestProcessor;
		}
	}
}
