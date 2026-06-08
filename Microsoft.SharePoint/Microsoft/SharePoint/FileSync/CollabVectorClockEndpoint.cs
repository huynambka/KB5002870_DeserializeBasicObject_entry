using System;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033E9 RID: 13289
	internal class CollabVectorClockEndpoint : Endpoint
	{
		// Token: 0x1700A013 RID: 40979
		// (get) Token: 0x0601F0BC RID: 127164 RVA: 0x00AB060D File Offset: 0x00AAE80D
		public override EndpointType EndpointType
		{
			get
			{
				return EndpointType.CollabVectorClock;
			}
		}

		// Token: 0x0601F0BD RID: 127165 RVA: 0x00AB0614 File Offset: 0x00AAE814
		protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
		{
			HTTPVerbType httpMethod = requestContext.HttpMethod;
			ISyncRequestProcessor syncRequestProcessor;
			if (httpMethod == HTTPVerbType.GET)
			{
				syncRequestProcessor = new CollabVectorClockRequestProcessor();
			}
			else
			{
				base.LogNotSupportedHttpMethod();
				NameValueCollection nameValueCollection = new NameValueCollection { { "Allow", "GET" } };
				syncRequestProcessor = base.GetNotAllowedRequestProcessor(nameValueCollection);
			}
			return syncRequestProcessor;
		}
	}
}
