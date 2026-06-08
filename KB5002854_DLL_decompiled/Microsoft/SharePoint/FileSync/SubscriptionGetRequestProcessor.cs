namespace Microsoft.SharePoint.FileSync;

internal class SubscriptionGetRequestProcessor : SyncRequestProcessorBase
{
	public override RequestType RequestType => RequestType.SubscriptionGet;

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

	protected override ISyncRequestValidator GetRequestValidator()
	{
		return new SubscriptionGetRequestValidator();
	}
}
