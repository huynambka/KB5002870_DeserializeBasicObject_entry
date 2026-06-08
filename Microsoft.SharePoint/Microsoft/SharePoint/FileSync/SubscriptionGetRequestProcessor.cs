using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033FD RID: 13309
	internal class SubscriptionGetRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x1700A052 RID: 41042
		// (get) Token: 0x0601F161 RID: 127329 RVA: 0x00AB2F5D File Offset: 0x00AB115D
		public override RequestType RequestType
		{
			get
			{
				return RequestType.SubscriptionGet;
			}
		}

		// Token: 0x0601F162 RID: 127330 RVA: 0x00AB2F64 File Offset: 0x00AB1164
		protected override SyncResponseContext ProcessSyncRequest()
		{
			ISyncResponseBuilder<SyncSubscriptionResult> syncResponseBuilder = new SubscriptionGetResponseBuilder();
			string uriParameter = SyncUtils.GetUriParameter(UriParameterType.SubscriptionId, base.RequestContext.UriParameters);
			SyncSubscriptionResult subscription = base.DataRetriever.GetSubscription(uriParameter);
			if (subscription == null)
			{
				throw new ClientSyncInternalServerErrorException("Subscription get response data is null");
			}
			return syncResponseBuilder.BuildResponse(subscription);
		}

		// Token: 0x0601F163 RID: 127331 RVA: 0x00AB2FAB File Offset: 0x00AB11AB
		protected override ISyncRequestValidator GetRequestValidator()
		{
			return new SubscriptionGetRequestValidator();
		}
	}
}
