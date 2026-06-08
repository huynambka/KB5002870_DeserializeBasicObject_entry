namespace Microsoft.SharePoint.FileSync;

internal class SubscriptionCreateUpdateRequestProcessor : SyncRequestProcessorBase
{
	public override RequestType RequestType => RequestType.SubscriptionPost;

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

	protected override ISyncRequestValidator GetRequestValidator()
	{
		return new SubscriptionRequestValidator();
	}
}
