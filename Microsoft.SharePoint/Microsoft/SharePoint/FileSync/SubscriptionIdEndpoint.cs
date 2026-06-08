using System;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033E4 RID: 13284
	internal class SubscriptionIdEndpoint : Endpoint
	{
		// Token: 0x1700A00E RID: 40974
		// (get) Token: 0x0601F0AD RID: 127149 RVA: 0x00AB0410 File Offset: 0x00AAE610
		public override EndpointType EndpointType
		{
			get
			{
				return EndpointType.SubscriptionId;
			}
		}

		// Token: 0x0601F0AE RID: 127150 RVA: 0x00AB0414 File Offset: 0x00AAE614
		protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
		{
			switch (requestContext.HttpMethod)
			{
			case HTTPVerbType.GET:
				return new SubscriptionGetRequestProcessor();
			case HTTPVerbType.DELETE:
				return new SubscriptionDeleteRequestProcessor();
			case HTTPVerbType.PUT:
				return new SubscriptionCreateUpdateRequestProcessor();
			}
			base.LogNotSupportedHttpMethod();
			NameValueCollection nameValueCollection = new NameValueCollection { { "Allow", "DELETE" } };
			return base.GetNotAllowedRequestProcessor(nameValueCollection);
		}
	}
}
