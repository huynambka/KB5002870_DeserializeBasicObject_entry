using System;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033E0 RID: 13280
	internal class PolicyEndpoint : Endpoint
	{
		// Token: 0x1700A00A RID: 40970
		// (get) Token: 0x0601F09F RID: 127135 RVA: 0x00AB01F1 File Offset: 0x00AAE3F1
		public override EndpointType EndpointType
		{
			get
			{
				return EndpointType.Policy;
			}
		}

		// Token: 0x0601F0A0 RID: 127136 RVA: 0x00AB01F4 File Offset: 0x00AAE3F4
		protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
		{
			HTTPVerbType httpMethod = requestContext.HttpMethod;
			ISyncRequestProcessor syncRequestProcessor;
			if (httpMethod == HTTPVerbType.GET)
			{
				syncRequestProcessor = new PolicyRequestProcessor();
			}
			else
			{
				base.LogNotSupportedHttpMethod();
				NameValueCollection nameValueCollection = new NameValueCollection { { "*/*", "GET" } };
				syncRequestProcessor = base.GetNotAllowedRequestProcessor(nameValueCollection);
			}
			return syncRequestProcessor;
		}
	}
}
