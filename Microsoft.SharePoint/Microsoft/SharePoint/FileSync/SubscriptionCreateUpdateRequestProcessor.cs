using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033FB RID: 13307
	internal class SubscriptionCreateUpdateRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x1700A050 RID: 41040
		// (get) Token: 0x0601F159 RID: 127321 RVA: 0x00AB2E8E File Offset: 0x00AB108E
		public override RequestType RequestType
		{
			get
			{
				return RequestType.SubscriptionPost;
			}
		}

		// Token: 0x0601F15A RID: 127322 RVA: 0x00AB2E94 File Offset: 0x00AB1094
		protected override SyncResponseContext ProcessSyncRequest()
		{
			ISyncResponseBuilder<SyncSubscriptionResult> syncResponseBuilder = new SubscriptionResponseBuilder();
			SyncSubscriptionResult syncSubscriptionResult = base.DataRetriever.CreateSubscription(base.RequestValidator.SubscriptionCreateInfo);
			if (syncSubscriptionResult == null)
			{
				throw new ClientSyncInternalServerErrorException("Subscription post response data is null");
			}
			return syncResponseBuilder.BuildResponse(syncSubscriptionResult);
		}

		// Token: 0x0601F15B RID: 127323 RVA: 0x00AB2ED3 File Offset: 0x00AB10D3
		protected override ISyncRequestValidator GetRequestValidator()
		{
			return new SubscriptionRequestValidator();
		}
	}
}
