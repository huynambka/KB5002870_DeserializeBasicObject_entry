using System;
using System.Collections.Specialized;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033E3 RID: 13283
	internal class SubscriptionEndpoint : Endpoint
	{
		// Token: 0x1700A00D RID: 40973
		// (get) Token: 0x0601F0AA RID: 127146 RVA: 0x00AB03A0 File Offset: 0x00AAE5A0
		public override EndpointType EndpointType
		{
			get
			{
				return EndpointType.Subscription;
			}
		}

		// Token: 0x0601F0AB RID: 127147 RVA: 0x00AB03A4 File Offset: 0x00AAE5A4
		protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
		{
			ISyncRequestProcessor syncRequestProcessor;
			switch (requestContext.HttpMethod)
			{
			case HTTPVerbType.GET:
				syncRequestProcessor = new RequestProcessor(HttpStatusCode.NotImplemented);
				break;
			case HTTPVerbType.POST:
				syncRequestProcessor = new SubscriptionCreateUpdateRequestProcessor();
				break;
			default:
			{
				base.LogNotSupportedHttpMethod();
				NameValueCollection nameValueCollection = new NameValueCollection { { "Allow", "POST" } };
				syncRequestProcessor = base.GetNotAllowedRequestProcessor(nameValueCollection);
				break;
			}
			}
			return syncRequestProcessor;
		}
	}
}
