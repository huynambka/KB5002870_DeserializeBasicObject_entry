namespace Microsoft.SharePoint.FileSync;

internal class PolicyRequestProcessor : SyncRequestProcessorBase
{
	public override RequestType RequestType => RequestType.Policy;

	protected override SyncResponseContext ProcessSyncRequest()
	{
		ISyncResponseBuilder<SyncPolicy> syncResponseBuilder = new PolicyResponseBuilder();
		SyncPolicy policy = base.DataRetriever.GetPolicy();
		if (policy == null)
		{
			throw new ClientSyncInternalServerErrorException("policy data is null");
		}
		policy.UserAgentType = base.RequestContext.UserAgentType;
		policy.UserAgentVersion = base.RequestContext.UserAgentVersion;
		return syncResponseBuilder.BuildResponse(policy);
	}

	protected override ISyncRequestValidator GetRequestValidator()
	{
		return new PolicyRequestValidator();
	}
}
